namespace BankAccountES.Models;

public record BankAccount
{
    public AccountId Id { get; init; }
    public CustomerId CustomerId { get; init; }
    public required string CustomerName { get; init; }
    public decimal Balance { get; init; }
    public bool IsClosed { get; init; }
    public DateTimeOffset CreatedAt { get; init; }
    public DateTimeOffset LastModifiedAt { get; init; }
    public long Version { get; init; }
    public ImmutableList<Transaction> Transactions { get; init; } = [];
}

public record Transaction(
    decimal Amount,
    string Description,
    DateTimeOffset OccurredAt,
    TransactionType Type
);

public enum TransactionType
{
    Deposit,
    Withdrawal
}