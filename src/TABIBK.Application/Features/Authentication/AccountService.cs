using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;
using System;
using System.Globalization;
using System.Linq;
using System.Net.Mail;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using TABIBK.Application.Interfaces;
using TABIBK.Domain.Entities;
using TABIBK.Domain.Enums;

namespace TABIBK.Application.Features.Authentication;

public sealed class AccountService(
    IUserRepository users,
    IUserOtpRepository codes,
    IEmailService emailService,
    IDataProtectionProvider protection,
    ILogger<AccountService> logger)
{
    private const int MaximumAttempts = 5;
    private static readonly TimeSpan Lifetime = TimeSpan.FromMinutes(5);
    private static readonly TimeSpan ResendDelay = TimeSpan.FromSeconds(45);
    private static readonly PasswordHasher<User> Passwords = new();
    private readonly IDataProtector _codeProtector = protection.CreateProtector("TABIBK.AccountOtp.v1");

    public async Task<AccountResult> RegisterAsync(string? fullName, string? phoneNumber, string? password,
        string? email, CancellationToken cancellationToken)
    {
        fullName = fullName?.Trim();
        var phone = PhoneNumber.NormalizeEgyptianMobile(phoneNumber);
        if (string.IsNullOrEmpty(fullName) || fullName.Length > 100 || phone is null ||
            password is null || password.Length is < 8 or > 128)
        {
            return new(AccountError.InvalidInput);
        }

        var user = await users.GetByPhoneNumberAsync(phone, cancellationToken);
        if (user is not null && (user.IsVerified || user.IsActive || user.Role != UserRole.Patient))
        {
            return new(AccountError.PhoneInUse);
        }

        user ??= new User { Role = UserRole.Patient };
        var emailError = await SetEmailAsync(user, email, cancellationToken);
        if (emailError != AccountError.None)
        {
            return new(emailError);
        }
        if (user.Id == 0) users.Add(user);

        user.FullName = fullName;
        user.PhoneNumber = phone;
        user.NormalizedPhoneNumber = phone;
        user.PasswordHash = Passwords.HashPassword(user, password);
        user.HasHashedPassword = true;
        return await IssueAsync(user, OtpPurpose.EmailRegistration, enforceCooldown: true, cancellationToken);
    }

    public async Task<AccountResult> LoginAsync(string? phoneNumber, string? password, CancellationToken cancellationToken)
    {
        var phone = PhoneNumber.NormalizeEgyptianMobile(phoneNumber);
        if (phone is null || string.IsNullOrEmpty(password) || password.Length > 128)
        {
            return new(AccountError.InvalidCredentials);
        }

        var user = await users.GetByPhoneNumberAsync(phone, cancellationToken);
        return await AuthenticatePasswordAsync(user, password, cancellationToken);
    }

    public async Task<AccountResult> LoginWithEmailAsync(string? email, string? password, CancellationToken cancellationToken)
    {
        var address = NormalizeEmail(email);
        if (address is null || string.IsNullOrEmpty(password) || password.Length > 128)
        {
            return new(AccountError.InvalidCredentials);
        }

        var user = await users.GetByEmailAsync(address, cancellationToken);
        if (user is not { IsEmailVerified: true })
        {
            user = await users.GetLegacyByEmailAsync(address, cancellationToken);
        }

        return await AuthenticatePasswordAsync(user, password, cancellationToken);
    }

    private async Task<AccountResult> AuthenticatePasswordAsync(User? user, string password, CancellationToken cancellationToken)
    {
        if (user is null || !user.IsVerified || !user.IsActive)
        {
            return new(AccountError.InvalidCredentials);
        }

        var verified = user.HasHashedPassword
            ? Passwords.VerifyHashedPassword(user, user.PasswordHash, password)
            : LegacyPasswordMatches(user.PasswordHash, password)
                ? PasswordVerificationResult.SuccessRehashNeeded
                : PasswordVerificationResult.Failed;
        if (verified == PasswordVerificationResult.Failed)
        {
            return new(AccountError.InvalidCredentials);
        }

        if (verified == PasswordVerificationResult.SuccessRehashNeeded)
        {
            user.PasswordHash = Passwords.HashPassword(user, password);
            user.HasHashedPassword = true;
            user.UpdatedDate = DateTime.UtcNow;
            if (!await users.TrySaveChangesAsync(cancellationToken))
            {
                return new(AccountError.Conflict);
            }
        }
        return new(User: user);
    }

    public async Task<AccountResult> StartCodeLoginAsync(string? email, CancellationToken cancellationToken)
    {
        var address = NormalizeEmail(email);
        if (address is null)
        {
            return new(AccountError.InvalidInput);
        }

        var user = await users.GetByEmailAsync(address, cancellationToken);
        return user is { IsVerified: true, IsEmailVerified: true, IsActive: true, Email: not null }
            ? await IssueAsync(user, OtpPurpose.EmailLogin, enforceCooldown: true, cancellationToken)
            : new(AccountError.InvalidCredentials);
    }

    public async Task<AccountResult> StartEmailEnrollmentAsync(int userId, string? email, CancellationToken cancellationToken)
    {
        var user = await users.GetByIdAsync(userId, cancellationToken);
        if (user is not { IsActive: true, IsVerified: true, IsEmailVerified: false })
        {
            return new(AccountError.InvalidChallenge);
        }

        var error = await SetEmailAsync(user, email, cancellationToken);
        return error == AccountError.None
            ? await IssueAsync(user, OtpPurpose.EmailEnrollment, enforceCooldown: true, cancellationToken)
            : new(error);
    }

    public async Task<AccountChallenge?> GetEmailChallengeAsync(int id, CancellationToken cancellationToken)
    {
        var otp = await codes.GetAsync(id, cancellationToken);
        return IsEmailChallenge(otp) ? ToChallenge(otp!) : null;
    }

    public async Task<AccountResult> ResendEmailCodeAsync(int id, CancellationToken cancellationToken)
    {
        var otp = await codes.GetAsync(id, cancellationToken);
        if (!IsEmailChallenge(otp))
        {
            return new(AccountError.InvalidChallenge);
        }
        return await IssueAsync(otp!.User, otp.Purpose, enforceCooldown: true, cancellationToken);
    }

    public async Task<AccountResult> ChangeEmailAsync(int id, string? email, CancellationToken cancellationToken)
    {
        var otp = await codes.GetAsync(id, cancellationToken);
        if (!IsEmailChallenge(otp) || otp!.Purpose == OtpPurpose.EmailLogin)
        {
            return new(AccountError.InvalidChallenge);
        }

        var address = NormalizeEmail(email);
        if (address is null || address == otp.User.NormalizedEmail)
        {
            return new(AccountError.InvalidInput);
        }
        var error = await SetEmailAsync(otp.User, email, cancellationToken);
        return error == AccountError.None
            ? await IssueAsync(otp.User, otp.Purpose, enforceCooldown: false, cancellationToken)
            : new(error);
    }

    public async Task<AccountResult> VerifyEmailCodeAsync(int id, string? code, CancellationToken cancellationToken)
    {
        var otp = await codes.GetAsync(id, cancellationToken);
        return IsEmailChallenge(otp)
            ? await VerifyAsync(otp!, code, cancellationToken)
            : new(AccountError.InvalidChallenge);
    }

    public async Task<AccountResult> VerifyEmailRegistrationAsync(string? email, string? code, CancellationToken cancellationToken)
    {
        var address = NormalizeEmail(email);
        if (address is null)
        {
            return new(AccountError.InvalidChallenge);
        }

        var user = await users.GetByEmailAsync(address, cancellationToken);
        var latest = user is null ? null : await codes.GetLatestAsync(user.Id, OtpPurpose.EmailRegistration, cancellationToken);
        var otp = latest is null ? null : await codes.GetAsync(latest.Id, cancellationToken);
        return IsEmailChallenge(otp)
            ? await VerifyAsync(otp!, code, cancellationToken)
            : new(AccountError.InvalidChallenge);
    }

    private async Task<AccountError> SetEmailAsync(User user, string? email, CancellationToken cancellationToken)
    {
        var address = NormalizeEmail(email);
        if (address is null) return AccountError.InvalidInput;
        if (await users.GetByEmailAsync(address, cancellationToken) is { } owner && owner.Id != user.Id)
        {
            return AccountError.EmailInUse;
        }

        user.Email = email!.Trim();
        user.NormalizedEmail = address;
        return AccountError.None;
    }

    private static string? NormalizeEmail(string? email)
    {
        email = email?.Trim();
        return email is { Length: > 0 and <= 254 } && MailAddress.TryCreate(email, out var address) &&
            address.Address.Equals(email, StringComparison.Ordinal)
            ? email.ToLowerInvariant()
            : null;
    }

    private async Task<AccountResult> IssueAsync(User user, OtpPurpose purpose, bool enforceCooldown,
        CancellationToken cancellationToken)
    {
        var now = DateTime.UtcNow;
        if (user.Id != 0)
        {
            var last = await codes.GetLatestAsync(user.Id, purpose: null, cancellationToken);
            if ((enforceCooldown && last is not null && last.CreatedDate + ResendDelay > now) ||
                await codes.CountSinceAsync(user.Id, now.AddMinutes(-15), cancellationToken) >= MaximumAttempts)
            {
                return new(AccountError.TooManyRequests);
            }

            Invalidate(await codes.GetLatestAsync(user.Id, purpose, cancellationToken));
        }

        var code = RandomNumberGenerator.GetInt32(1_000_000).ToString("D6", CultureInfo.InvariantCulture);
        var otp = new UserOtp
        {
            User = user,
            Purpose = purpose,
            Code = _codeProtector.Protect(code),
            CreatedDate = now,
            ExpiresAt = now + Lifetime
        };
        user.UpdatedDate = now;
        codes.Add(otp);
        if (!await users.TrySaveChangesAsync(cancellationToken))
        {
            return new(AccountError.Conflict);
        }

        var delivered = await DeliverAsync(otp, code, cancellationToken);
        return new(delivered ? AccountError.None : AccountError.DeliveryUnavailable, ToChallenge(otp), user);
    }

    private async Task<AccountResult> VerifyAsync(UserOtp otp, string? code, CancellationToken cancellationToken)
    {
        var now = DateTime.UtcNow;
        if (otp.ExpiresAt <= now) return new(AccountError.ExpiredCode);
        if (otp.FailedAttempts >= MaximumAttempts) return new(AccountError.AttemptsExhausted);

        if (code is null || code.Length > 16) return new(AccountError.InvalidCode);
        var normalized = PhoneNumber.NormalizeDigits(code.Trim());
        if (normalized.Length != 6 || !normalized.All(char.IsAsciiDigit))
        {
            return new(AccountError.InvalidCode);
        }

        string storedCode;
        try
        {
            storedCode = _codeProtector.Unprotect(otp.Code);
        }
        catch (CryptographicException)
        {
            return new(AccountError.ExpiredCode);
        }

        otp.FailedAttempts++;
        if (!await users.TrySaveChangesAsync(cancellationToken))
        {
            return new(AccountError.Conflict);
        }
        if (!FixedTimeEquals(storedCode, normalized))
        {
            return new(otp.FailedAttempts >= MaximumAttempts ? AccountError.AttemptsExhausted : AccountError.InvalidCode);
        }

        var user = otp.User;
        Invalidate(otp);
        user.UpdatedDate = now;
        if (otp.Purpose == OtpPurpose.EmailRegistration)
        {
            user.IsActive = true;
            user.IsVerified = true;
            if (user.Patients.Count == 0)
            {
                user.Patients.Add(new Patient { FullName = user.FullName, MobileNumber = user.PhoneNumber });
            }
        }
        user.IsEmailVerified = true;
        return await users.TrySaveChangesAsync(cancellationToken) ? new(User: user) : new(AccountError.Conflict);
    }

    private async Task<bool> DeliverAsync(UserOtp otp, string code, CancellationToken cancellationToken)
    {
        try
        {
            await emailService.SendAsync(otp.User.Email!, "رمز التحقق لطبيبك",
                $"<div lang=\"ar\" dir=\"rtl\"><p>رمز التحقق لحساب طبيبك هو <strong dir=\"ltr\">{code}</strong>.</p>" +
                "<p>الرمز صالح لمدة ٥ دقائق. لا تشاركه مع أي شخص.</p></div>", cancellationToken);
            return true;
        }
        catch (Exception) when (!cancellationToken.IsCancellationRequested)
        {
            logger.LogWarning("TABIBK could not deliver an account verification email.");
            return false;
        }
    }

    private static bool IsEmailChallenge(UserOtp? otp) =>
        otp is { IsUsed: false, User.NormalizedEmail: not null, User.Email: not null } &&
        (otp.Purpose switch
        {
            OtpPurpose.EmailRegistration => !otp.User.IsVerified && !otp.User.IsActive && otp.User.Role == UserRole.Patient,
            OtpPurpose.EmailLogin => otp.User.IsVerified && otp.User.IsEmailVerified && otp.User.IsActive,
            OtpPurpose.EmailEnrollment => otp.User.IsVerified && !otp.User.IsEmailVerified && otp.User.IsActive,
            _ => false
        });

    private static AccountChallenge ToChallenge(UserOtp otp) =>
        new(otp.Id, otp.User.Email!, otp.Purpose, otp.CreatedDate + ResendDelay);

    private static void Invalidate(UserOtp? otp)
    {
        if (otp is null || otp.IsUsed) return;
        otp.IsUsed = true;
        otp.Code = string.Empty;
    }

    private static bool LegacyPasswordMatches(string stored, string input)
    {
        if (stored.Length == 60 && (stored.StartsWith("$2a$", StringComparison.Ordinal) ||
            stored.StartsWith("$2b$", StringComparison.Ordinal) || stored.StartsWith("$2y$", StringComparison.Ordinal)))
        {
            try
            {
                return BCrypt.Net.BCrypt.Verify(input, stored);
            }
            catch (BCrypt.Net.SaltParseException)
            {
                return false;
            }
        }

        return CryptographicOperations.FixedTimeEquals(
            SHA256.HashData(Encoding.UTF8.GetBytes(stored)), SHA256.HashData(Encoding.UTF8.GetBytes(input)));
    }

    private static bool FixedTimeEquals(string first, string second) =>
        CryptographicOperations.FixedTimeEquals(Encoding.UTF8.GetBytes(first), Encoding.UTF8.GetBytes(second));
}
