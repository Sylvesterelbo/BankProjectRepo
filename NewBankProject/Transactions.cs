class Transaction
{
    public string Type { get; }
    public double Amount { get; }
    public double BalanceAfter { get; }

    public Transaction(string type, double amount, double balanceAfter)
    {
        Type = type;
        Amount = amount;
        BalanceAfter = balanceAfter;
    }

    public override string ToString()
    {
        string sign = Type == "Indsat" ? "+" : "-";
        return $"{Type} {sign}{Amount} | Saldo {BalanceAfter}";
    }
}