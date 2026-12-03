using System;
using TABIBK.Domain.Entities;
using TABIBK.Domain.Enums;

namespace TABIBK.Application.Features.Authentication;

public enum AccountError
{
    None,
    InvalidInput,
    PhoneInUse,
    EmailInUse,
    InvalidCredentials,
    InvalidChallenge,
    InvalidCode,
    ExpiredCode,
    AttemptsExhausted,
    TooManyRequests,
    DeliveryUnavailable,
    Conflict
}

public sealed record AccountChallenge(int Id, string Email, OtpPurpose Purpose, DateTime ResendAt);

public sealed record AccountResult(AccountError Error = AccountError.None, AccountChallenge? Challenge = null, User? User = null);
