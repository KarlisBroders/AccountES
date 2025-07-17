namespace BankAccountES.Models;

// Base command interface
public interface ICommand<out T> where T : IEvent
{
    T ToEvent();
}

// Command types
public record CreateAccount(
    string CustomerName,
    decimal InitialBalance
) : ICommand<AccountCreated>
{
    public AccountCreated ToEvent()
        => new(
            AccountId.NewGuid(),
            CustomerId.NewGuid(),
            CustomerName,
            InitialBalance,
            DateTimeOffset.UtcNow
        );
}

public record DepositMoney(
    AccountId AccountId,
    decimal Amount,
    string Description
) : ICommand<MoneyDeposited>
{
    public MoneyDeposited ToEvent()
        => new(
            AccountId,
            Amount,
            Description,
            DateTimeOffset.UtcNow
        );
}

public record WithdrawMoney(
    AccountId AccountId,
    decimal Amount,
    string Description
) : ICommand<MoneyWithdrawn>
{
    public MoneyWithdrawn ToEvent()
        => new(
            AccountId,
            Amount,
            Description,
            DateTimeOffset.UtcNow
        );
}

public record CloseAccount(
    AccountId AccountId,
    string Reason
) : ICommand<AccountClosed>
{
    public AccountClosed ToEvent()
        => new(
            AccountId,
            Reason,
            DateTimeOffset.UtcNow
        );
}