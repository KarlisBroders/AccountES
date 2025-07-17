namespace BankAccountES.Models;

public class BankAccountAggregation : SingleStreamProjection<BankAccount>
{
    public static BankAccount Create(Marten.Events.IEvent<AccountCreated> evt)
        => new()
        {
            Id = evt.Data.Id,
            CustomerId = evt.Data.CustomerId,
            CustomerName = evt.Data.CustomerName,
            Balance = evt.Data.InitialBalance,
            IsClosed = false,
            CreatedAt = evt.Timestamp,
            LastModifiedAt = evt.Timestamp,
            Version = evt.Version,
            Transactions = evt.Data.InitialBalance > 0
                         ? [new Transaction(evt.Data.InitialBalance, "Initial deposit", evt.Data.CreatedAt, TransactionType.Deposit)]
                         : []
        };

    public BankAccount? Apply(Marten.Events.IEvent<IAppendingEvent> changeEvt, BankAccount account)
    => account == null || account.Id == AccountId.Empty
        ? null
        : changeEvt.Data switch
        {
            MoneyDeposited evt => account with
            {
                Balance = account.Balance + evt.Amount,
                LastModifiedAt = changeEvt.Timestamp,
                Version = changeEvt.Version,
                Transactions = account.Transactions.Add(new Transaction(
                    evt.Amount,
                    evt.Description,
                    evt.OccurredAt,
                    TransactionType.Deposit))
            },

            MoneyWithdrawn evt => account with
            {
                Balance = account.Balance - evt.Amount,
                LastModifiedAt = changeEvt.Timestamp,
                Version = changeEvt.Version,
                Transactions = account.Transactions.Add(
                    new Transaction(
                        evt.Amount,
                        evt.Description,
                        evt.OccurredAt,
                        TransactionType.Withdrawal))
            },

            AccountClosed => account with
            {
                IsClosed = true,
                LastModifiedAt = changeEvt.Timestamp,
                Version = changeEvt.Version
            },

            _ => account
        };
}