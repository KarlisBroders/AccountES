using BankAccountES.Extensions;
using BankAccountES.Models;
using BankAccountES.Repos;

namespace BankAccountES.Handlers;

public static class BankAccountHandlers
{
    public static RouteGroupBuilder MapBankAccountApi(this RouteGroupBuilder group)
    {
        group.MapPost("/", HandleCreateAccount)
            .WithSummary("Create a new bank account")
            .WithDescription("Creates a new bank account with an optional initial deposit")
            .Produces<BankAccount>(StatusCodes.Status200OK);

        group.MapGet("/{id:guid}", HandleGetAccount)
            .WithSummary("Get account by ID")
            .WithDescription("Retrieves a bank account by its ID")
            .Produces<BankAccount>(StatusCodes.Status200OK);

        group.MapGet("/", HandleListAccounts)
            .WithSummary("List all accounts")
            .WithDescription("Retrieves all bank accounts")
            .Produces<BankAccount[]>(StatusCodes.Status200OK);

        group.MapPost("/{id:guid}/deposit", HandleDeposit)
            .WithSummary("Deposit money")
            .WithDescription("Deposits money into a bank account")
            .Produces<BankAccount>(StatusCodes.Status200OK);

        group.MapPost("/{id:guid}/withdraw", HandleWithdraw)
            .WithSummary("Withdraw money")
            .WithDescription("Withdraws money from a bank account");

        group.MapPost("/{id:guid}/close", HandleCloseAccount)
            .WithSummary("Close account")
            .WithDescription("Closes a bank account");

        return group;
    }

    static Task<IResult> HandleCreateAccount([FromBody] CreateAccount command)
    {
        var result =
            from validatedCommand in Async(ValidateCreateAccount(command))
            from account in Store.StartAndReturn<BankAccount>(validatedCommand.ToEvent())
                                 .MapToValidation(Errors.AccountNotFound)
            select account;

        return result.ToAPIResult();
    }

    static Task<IResult> HandleGetAccount(AccountId id)
    => Store.Load<BankAccount>(id)
            .MapToValidation(Errors.AccountNotFound)
            .ToAPIResult();

    static Task<IResult> HandleListAccounts()
    => Store.Query<BankAccount>()
            .Map(Valid)
            .ToAPIResult();

    static Task<IResult> HandleDeposit(AccountId id, [FromBody] DepositRequest request)
    {
        var result =
            from account in Store.Load<BankAccount>(id)
                                 .MapToValidation(Errors.AccountNotFound)
            from validatedCommand in Async(ValidateDeposit(request.ToCommand(id), account))
            from updatedAccount in Store.AppendAndReturn<BankAccount>(validatedCommand.ToEvent())
                                        .MapToValidation(Errors.AccountNotFound)
            select updatedAccount;

        return result.ToAPIResult();
    }

    static Task<IResult> HandleWithdraw(AccountId id, [FromBody] WithdrawRequest request)
    {
        var result =
            from account in Store.Load<BankAccount>(id)
                                 .MapToValidation(Errors.AccountNotFound)
            from validatedCommand in Async(ValidateWithdraw(request.ToCommand(id), account))
            from updatedAccount in Store.AppendAndReturn<BankAccount>(validatedCommand.ToEvent())
                                        .MapToValidation(Errors.AccountNotFound)
            select updatedAccount;

        return result.ToAPIResult();
    }

    static Task<IResult> HandleCloseAccount(AccountId id, [FromBody] CloseAccountRequest request)
    {
        var result =
            from account in Store.Load<BankAccount>(id)
                                 .MapToValidation(Errors.AccountNotFound)
            from validatedCommand in Async(ValidateCloseAccount(request.ToCommand(id), account))
            from updatedAccount in Store.AppendAndReturn<BankAccount>(validatedCommand.ToEvent())
                                        .MapToValidation(Errors.AccountNotFound)
            select updatedAccount;

        return result.ToAPIResult();
    }

    #region Validation Functions

    static Validation<CreateAccount> ValidateCreateAccount(CreateAccount command)
        => HarvestErrors<CreateAccount>(
            ValidateCustomerName,
            ValidateInitialBalance
        )(command);

    static Validation<DepositMoney> ValidateDeposit(DepositMoney command, BankAccount account)
        => HarvestErrors<DepositMoney, BankAccount>(
            ValidateAccountNotClosed,
            ValidateAmount
        )(command, account);

    static Validation<WithdrawMoney> ValidateWithdraw(WithdrawMoney command, BankAccount account)
        => HarvestErrors<WithdrawMoney, BankAccount>(
            ValidateAccountNotClosed,
            ValidateAmount,
            ValidateSufficientFunds
        )(command, account);

    static Validation<CloseAccount> ValidateCloseAccount(CloseAccount command, BankAccount account)
        => ValidateAccountNotClosed(command, account);


    static Validation<CreateAccount> ValidateCustomerName(CreateAccount command)
        => string.IsNullOrWhiteSpace(command.CustomerName)
            ? Invalid(Errors.InvalidCustomerName)
            : Valid(command);

    static Validation<CreateAccount> ValidateInitialBalance(CreateAccount command)
        => command.InitialBalance < 0
            ? Invalid(Errors.NegativeInitialBalance)
            : Valid(command);

    static Validation<T> ValidateAccountNotClosed<T>(T command, BankAccount account)
        => account.IsClosed
            ? Invalid(Errors.AccountAlreadyClosed)
            : Valid(command);

    static Validation<T> ValidateAmount<T>(T command, BankAccount _) where T : ICommand<IEvent>
        => command switch
        {
            DepositMoney deposit => deposit.Amount <= 0 ? Invalid(Errors.InvalidAmount) : Valid(command),
            WithdrawMoney withdraw => withdraw.Amount <= 0 ? Invalid(Errors.InvalidAmount) : Valid(command),
            _ => Valid(command)
        };

    static Validation<WithdrawMoney> ValidateSufficientFunds(WithdrawMoney command, BankAccount account)
        => account.Balance < command.Amount
            ? Invalid(Errors.InsufficientFunds)
            : Valid(command);

    #endregion

    #region Validation Helpers

    static Func<C, Validation<C>> HarvestErrors<C>(params Func<C, Validation<C>>[] validators) where C : ICommand<IEvent>
        => c => validators.Traverse(validate => validate(c))
                         .Map(_ => c);

    static Func<C, S, Validation<C>> HarvestErrors<C, S>(params Func<C, S, Validation<C>>[] validators) where C : ICommand<IEvent>
        => (c, s) => validators.Traverse(validate => validate(c, s))
                              .Map(_ => c);

    #endregion

}

// Request DTOs
public record DepositRequest(decimal Amount, string Description)
{
    public DepositMoney ToCommand(AccountId id)
        => new(id, Amount, Description);
}
public record WithdrawRequest(decimal Amount, string Description)
{
    public WithdrawMoney ToCommand(AccountId id)
        => new(id, Amount, Description);
}
public record CloseAccountRequest(string Reason)
{
    public CloseAccount ToCommand(AccountId id)
        => new(id, Reason);
}