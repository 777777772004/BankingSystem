using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;

class Transaction
{
    public decimal Amount { get; }
    public string Type { get; }
    public DateTime Date { get; }

    public Transaction(decimal amount, string type)
    {
        Amount = amount;
        Type = type;
        Date = DateTime.Now;
    }
        public void DisplayDetails()
    {
        Console.WriteLine($"[{Date:yyyy-MM-dd HH:mm:ss}] {Type} : {Amount:N2}");


    }
}

class BankAccount
{
    private static string _bankName = "National Bank";
    public static string BankName => _bankName;
    public string AccountHolder { get; }

    private decimal _balance;

    private readonly List<Transaction> _transactions = new();
    public ReadOnlyCollection<Transaction> Transactions =>_transactions.AsReadOnly();

    public BankAccount(string accountholder, decimal intialbalance=0)
    {
        AccountHolder = accountholder;
        if (intialbalance < 0)
            throw new ArgumentException("can not balance be negative");
        _balance = intialbalance;
        if (intialbalance > 0)
            _transactions.Add(new Transaction(intialbalance, "Deposit"));
    }
        public void Deposit(decimal amount)
    {
        if (amount <= 0)
        {
            Console.WriteLine("amount must pos");
            return;
        }
        if(amount > 0)
        {
            _balance += amount;
            _transactions.Add(new Transaction(amount, "Deposit"));
            Console.WriteLine($"deposit amount: {amount:N2}: Balance:{_balance:N2}");


        }
      
    }
    public void Withdraw(decimal amount)
    {
        if (amount <= 0)
        {
            Console.WriteLine("amount must pos");
            return;
        }
        if(amount > _balance)
        {
            Console.WriteLine($"Insufficient funds. Balance: {_balance:N2}");
            return;
        }
        _balance -=amount;
        _transactions.Add(new Transaction(amount, "Withdraw"));

        Console.WriteLine($" Withdraw amount:{amount:N2}: balance:{_balance:N2}");
       
    }

    public decimal GetBalance()
    {
        return _balance;

    }

    public static void ChangeName(string newName)
    {
        if (string.IsNullOrWhiteSpace(newName))
        {

            Console.WriteLine("invalid bank name");
            return;
        }
        _bankName = newName;
        Console.WriteLine($"Bank Name Changed To {_bankName}");
    }



}

class Program
{
    static void Main()
    {
        Console.Write(" Enter AccountHolder  : ");
        string name = Console.ReadLine() ;
        BankAccount Bcc = new BankAccount(name, 1000);
        bool running = true;


        while (running)
        {
            Console.WriteLine("**********************************************");
            Console.WriteLine($"Bank Name : {BankAccount.BankName} | Holder : {Bcc.AccountHolder}");
            Console.WriteLine("***********************************************");
            Console.WriteLine("1.Deposit");
            Console.WriteLine("2.Withdraw");
            Console.WriteLine("3.Check Balance");
            Console.WriteLine("4.Show Transactions");
            Console.WriteLine("5.ChangeNameBank");
            Console.WriteLine("6.Exit");

            Console.Write("chosie:");
            string choice = Console.ReadLine();



            switch (choice)
            {
                case "1":
                    Console.Write("Enter amount: ");
                    if (decimal.TryParse(Console.ReadLine(), out decimal B))
                        Bcc.Deposit(B);
                    else
                        Console.WriteLine(" invali input");
                    break;

                case "2":
                    Console.Write("Enter amount: ");
                    if (decimal.TryParse(Console.ReadLine(), out decimal C))
                        Bcc.Withdraw(C);
                    else
                        Console.WriteLine(" invali input");
                    break;

                case "3":
                    Console.WriteLine($"current Balance:{Bcc.GetBalance():N2}");
                    break;

                case "4":
                    Console.WriteLine(" ****** Transactions History *******");
                    foreach (var m in Bcc.Transactions)
                    {
                        m.DisplayDetails();
                    }
                    break;

                case "5":
                    Console.WriteLine("enter new bank name");
                    string newname = Console.ReadLine();
                    BankAccount.ChangeName(newname);
                    break;

                case "6":
                    running = false;
                    break;

                default:
                    Console.WriteLine("Invalid choice.");
                    break;
            }
        }
    }
}














                    