namespace TABIBK.Application.Interfaces;

public interface IEmailTemplateService
{
    string GenerateOtpEmail(
        string fullName,
        string otp,
        string purpose,
        int expiryMinutes = 10);
}