using SecurePortal.Domain.Accounts;

namespace SecurePortal.Tests.Unit.Domain;

public sealed class AccountIdTests
{
    [Fact]
    public void New_ShouldGenerateNonEmptyAccountId()
    {
        // Act
        var accountId = AccountId.New();

        // Assert
        Assert.NotEqual(Guid.Empty, accountId.Id);
    }

    [Fact]
    public void From_WhenValidGuidIsProvided_ShouldCreateAccountId()
    {
        // Arrange
        var rawId = Guid.NewGuid();

        // Act
        var accountId = AccountId.From(rawId);

        // Assert
        Assert.Equal(rawId, accountId.Id);
    }

    [Fact]
    public void From_WhenGuidIsEmpty_ShouldThrowArgumentException()
    {
        // Act & Assert
        Assert.Throws<ArgumentException>(() => AccountId.From(Guid.Empty));
    }

    [Fact]
    public void Constructor_WhenGuidIsEmpty_ShouldThrowArgumentException()
    {
        // Act & Assert
        Assert.Throws<ArgumentException>(() => new AccountId(Guid.Empty));
    }

    [Fact]
    public void Equality_WhenTwoAccountIdsHaveSameId_ShouldBeEqual()
    {
        // Arrange
        var rawId = Guid.NewGuid();
        var first = AccountId.From(rawId);
        var second = new AccountId(rawId);

        // Act & Assert
        Assert.Equal(first, second);
        Assert.True(first == second);
    }
}
