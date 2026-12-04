using SecurePortal.Domain.Accounts;

namespace SecurePortal.Tests.Unit.Domain;

public sealed class AccountTests
{
    [Fact]
    public void Constructor_WhenValidParametersAreProvided_ShouldInitializeProperties()
    {
        // Arrange
        var accountId = AccountId.New();
        var ownerId = "user-123";
        var initialBalance = 250.50m;

        // Act
        var account = new Account(accountId, ownerId, initialBalance);

        // Assert
        Assert.Equal(accountId, account.Id);
        Assert.Equal(ownerId, account.OwnerId);
        Assert.Equal(initialBalance, account.Balance);
    }

    [Fact]
    public void Constructor_WhenIdIsEmpty_ShouldThrowArgumentException()
    {
        // Act & Assert
        Assert.Throws<ArgumentException>(() =>
            new Account(default, "user-123", 100m));
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Constructor_WhenOwnerIdIsNullOrWhitespace_ShouldThrowArgumentException(string invalidOwnerId)
    {
        // Act & Assert
        Assert.Throws<ArgumentException>(() =>
            new Account(AccountId.New(), invalidOwnerId, 100m));
    }

    [Fact]
    public void Constructor_WhenInitialBalanceIsNegative_ShouldThrowArgumentException()
    {
        // Act & Assert
        Assert.Throws<ArgumentException>(() =>
            new Account(AccountId.New(), "user-123", -0.01m));
    }

    [Fact]
    public void CanBeAccessedBy_WhenRequesterIsOwner_ShouldReturnTrue()
    {
        // Arrange
        var account = new Account(AccountId.New(), "user-123", 100m);

        // Act
        var canAccess = account.CanBeAccessedBy("user-123");

        // Assert
        Assert.True(canAccess);
    }

    [Fact]
    public void EnsureOwnedBy_WhenRequesterIsDifferentUser_ShouldThrowUnauthorizedAccessException()
    {
        // Arrange
        var account = new Account(AccountId.New(), "user-123", 100m);

        // Act & Assert
        Assert.Throws<UnauthorizedAccessException>(() =>
            account.EnsureOwnedBy("attacker-999"));
    }
}
