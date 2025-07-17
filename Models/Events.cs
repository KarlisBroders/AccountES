namespace BankAccountES.Models;

// Base event interfaces
public interface IEvent
{
    AccountId Id { get; }
}

public interface IAppendingEvent : IEvent { }

// Domain events
public record AccountCreated(
    AccountId Id,
    CustomerId CustomerId,
    string CustomerName,
    decimal InitialBalance,
    DateTimeOffset CreatedAt
) : IEvent;

public record MoneyDeposited(
    AccountId Id,
    decimal Amount,
    string Description,
    DateTimeOffset OccurredAt
) : IAppendingEvent;

public record MoneyWithdrawn(
    AccountId Id,
    decimal Amount,
    string Description,
    DateTimeOffset OccurredAt
) : IAppendingEvent;

public record AccountClosed(
    AccountId Id,
    string Reason,
    DateTimeOffset ClosedAt
) : IAppendingEvent;