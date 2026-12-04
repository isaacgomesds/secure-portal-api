namespace SecurePortal.Domain.Accounts;

public readonly record struct AccountId
{
    public Guid Id { get; }

    public AccountId(Guid id)
    {
        if (id == Guid.Empty)
            throw new ArgumentException("Account ID cannot be empty.", nameof(id));

        Id = id;
    }

    public static AccountId New() => new(Guid.NewGuid());

    public static AccountId From(Guid id) => new(id);

    public override string ToString() => Id.ToString();
}
