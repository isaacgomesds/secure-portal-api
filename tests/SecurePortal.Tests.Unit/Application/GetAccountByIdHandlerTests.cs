using SecurePortal.Application.Accounts.GetAccountById;
using SecurePortal.Domain.Accounts;

namespace SecurePortal.Tests.Unit.Application;

public sealed class GetAccountByIdHandlerTests
{
    [Fact]
    public async Task HandleAsync_WhenRequesterIsOwner_ShouldReturnAccountDto()
    {
        // Arrange
        var accountId = AccountId.New();
        var ownerId = "user-123";
        var account = new Account(accountId, ownerId, 500m);
        var repository = new FakeAccountRepository(account);
        var handler = new GetAccountByIdHandler(repository);
        var query = new GetAccountByIdQuery(accountId.Id, ownerId);

        // Act
        var result = await handler.HandleAsync(query);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(accountId.Id, result.Id);
        Assert.Equal(ownerId, result.OwnerId);
        Assert.Equal(500m, result.Balance);
    }

    [Fact]
    public async Task HandleAsync_WhenAccountDoesNotExist_ShouldReturnNull()
    {
        // Arrange
        var repository = new FakeAccountRepository(null);
        var handler = new GetAccountByIdHandler(repository);
        var query = new GetAccountByIdQuery(Guid.NewGuid(), "user-123");

        // Act
        var result = await handler.HandleAsync(query);

        // Assert
        Assert.Null(result);
    }

    [Fact]
    public async Task HandleAsync_WhenRequesterIsNotOwner_ShouldThrowUnauthorizedAccessException()
    {
        // Arrange
        var accountId = AccountId.New();
        var account = new Account(accountId, "user-123", 500m);
        var repository = new FakeAccountRepository(account);
        var handler = new GetAccountByIdHandler(repository);
        var query = new GetAccountByIdQuery(accountId.Id, "attacker-999");

        // Act & Assert
        await Assert.ThrowsAsync<UnauthorizedAccessException>(() =>
            handler.HandleAsync(query));
    }

    private sealed class FakeAccountRepository : IAccountRepository
    {
        private readonly Account? _account;

        public FakeAccountRepository(Account? account)
        {
            _account = account;
        }

        public Task<Account?> GetByIdAsync(AccountId id, CancellationToken cancellationToken = default)
        {
            if (_account is null || _account.Id != id)
                return Task.FromResult<Account?>(null);

            return Task.FromResult<Account?>(_account);
        }
    }
}
