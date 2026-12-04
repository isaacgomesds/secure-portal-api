using SecurePortal.Domain.Accounts;
using System.Collections.Concurrent;

namespace SecurePortal.Infrastructure.Persistence;

public sealed class InMemoryAccountRepository : IAccountRepository
{
    private readonly ConcurrentDictionary<AccountId, Account> _accounts = new();

    public InMemoryAccountRepository()
    {
        var primaryAccountId = AccountId.From(Guid.Parse("11111111-1111-1111-1111-111111111111"));
        var secondaryAccountId = AccountId.From(Guid.Parse("22222222-2222-2222-2222-222222222222"));

        var primaryAccount = new Account(primaryAccountId, "user-123", 1500.00m);
        var secondaryAccount = new Account(secondaryAccountId, "user-456", 3200.50m);

        _accounts.TryAdd(primaryAccount.Id, primaryAccount);
        _accounts.TryAdd(secondaryAccount.Id, secondaryAccount);
    }

    public Task<Account?> GetByIdAsync(AccountId id, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        _accounts.TryGetValue(id, out var account);
        return Task.FromResult(account);
    }
}
