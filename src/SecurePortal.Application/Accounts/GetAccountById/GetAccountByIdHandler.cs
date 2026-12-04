using SecurePortal.Domain.Accounts;

namespace SecurePortal.Application.Accounts.GetAccountById;

public sealed record GetAccountByIdQuery(Guid AccountId, string RequesterId);

public sealed class GetAccountByIdHandler
{
    private readonly IAccountRepository _accountRepository;

    public GetAccountByIdHandler(IAccountRepository accountRepository)
    {
        _accountRepository = accountRepository ?? throw new ArgumentNullException(nameof(accountRepository));
    }

    public async Task<AccountDto?> HandleAsync(
            GetAccountByIdQuery query,
            CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(query);

        if (string.IsNullOrWhiteSpace(query.RequesterId))
            throw new UnauthorizedAccessException("Requester identity is missing.");

        var accountId = AccountId.From(query.AccountId);
        var account = await _accountRepository.GetByIdAsync(accountId, cancellationToken);
        
        if (account is null)
            return null;

        account.EnsureOwnedBy(query.RequesterId);

        return new AccountDto(
            account.Id.Id,
            account.OwnerId,
            account.Balance);
    }
}
