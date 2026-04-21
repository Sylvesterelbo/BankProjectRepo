using System.Collections.Generic;
using System.Transactions;

class BankAccount
{
    public double Saldo { get; private set; }

    private List<Transaction> transactions = new List<Transaction>();

    public void Deposit(double amount)
    {
        Saldo += amount;
        transactions.Add(new Transaction("Indsat", amount, Saldo));
    }

    public void Withdraw(double amount)
    {
        Saldo -= amount;
        transactions.Add(new Transaction("Trukket", amount, Saldo));
    }

    public List<Transaction> GetTransactions()
    {
        return transactions;
    }
}