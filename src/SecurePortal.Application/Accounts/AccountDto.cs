namespace SecurePortal.Application.Accounts;

public sealed record AccountDto(
    Guid Id,
    string OwnerId,
    decimal Balance);
