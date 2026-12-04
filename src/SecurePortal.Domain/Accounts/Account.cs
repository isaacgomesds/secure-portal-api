namespace SecurePortal.Domain.Accounts;

public sealed class Account
{
    public AccountId Id { get; }
    public string OwnerId { get; }
    public decimal Balance { get; }

    public Account(AccountId id, string ownerId, decimal initialBalance)
    {
        if (id == default)
            throw new ArgumentException("Account ID cannot be empty.", nameof(id));

        if (string.IsNullOrWhiteSpace(ownerId))
            throw new ArgumentException("Owner ID cannot be null or whitespace.", nameof(ownerId));

        if (initialBalance < 0)
            throw new ArgumentException("Initial balance cannot be negative.", nameof(initialBalance));

        Id = id;
        OwnerId = ownerId.Trim();
        Balance = initialBalance;
    }

    // Use ordinal comparison so user identifiers never mismatch due to culture or casing.
    public bool CanBeAccessedBy(string requesterUserId)
    {
        if (string.IsNullOrWhiteSpace(requesterUserId))
            return false;

        return string.Equals(OwnerId, requesterUserId.Trim(), StringComparison.Ordinal);
    }

    // Enforce resource ownership inside the domain to prevent IDOR / BOLA.
    public void EnsureOwnedBy(string requesterUserId)
    {
        if (!CanBeAccessedBy(requesterUserId))
            throw new UnauthorizedAccessException($"User '{requesterUserId}' cannot access account '{Id}'.");
    }
}
