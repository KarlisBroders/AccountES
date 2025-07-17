namespace BankAccountES.Models;

public static class Errors
{
    public static Error InsufficientFunds
        => Error("Insufficient funds for withdrawal");

    public static Error AccountNotFound
        => Error("Account not found");

    public static Error AccountAlreadyClosed
        => Error("Account is already closed");

    public static Error InvalidAmount
        => Error("Amount must be greater than zero");

    public static Error InvalidCustomerName
        => Error("Customer name cannot be empty");

    public static Error NegativeInitialBalance
        => Error("Initial balance cannot be negative");
}