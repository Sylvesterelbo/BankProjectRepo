using System;

class Program
{
    static void Main(string[] args)
    {
        Console.Write("Enter your name: ");
        string name = Console.ReadLine();

        BankAccount account = new BankAccount();

        while (true)
        {
            Console.Clear();
            Console.WriteLine($"Velkommen {name}");

            Console.WriteLine($"Saldo: {account.Saldo} KR");

            Console.WriteLine("1: Indsæt penge");
            Console.WriteLine("2: Hæv penge");
            Console.WriteLine("3: Historik");
            Console.WriteLine("4: Log-Ud");

            if (!int.TryParse(Console.ReadLine(), out int choice))
                continue;

            switch (choice)
            {
                case 1:
                    Console.Write("Beløb: ");
                    if (double.TryParse(Console.ReadLine(), out double deposit))
                        account.Deposit(deposit);
                    break;

                case 2:
                    Console.Write("Beløb: ");
                    if (double.TryParse(Console.ReadLine(), out double withdraw))
                        account.Withdraw(withdraw);
                    break;

                case 3:
                    Console.Clear();
                    foreach (var t in account.GetTransactions())
                        Console.WriteLine(t);

                    Console.ReadLine();
                    break;

                case 4:
                    return;
            }
        }
    }
}