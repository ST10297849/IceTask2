using System;

class BankAccount
{
    public string Account;
    public double Balance;
    public int AccountNumber;

    public BankAccount(string name, int accNum)
    {
        Account = name;
        AccountNumber = accNum;
        Balance = 0;
    }

    public void Deposit(double amount)
    {
        if (amount > 0)
            Balance += amount;
    }

    public void Withdraw(double amount)
    {
        if (amount > 0)
            Balance -= amount;
    }

    public void DisplayAccountInformation()
    {
        Console.WriteLine("Name" + Account);
        Console.WriteLine("Acc No" + AccountNumber);
        Console.WriteLine("Balance: R" + Balance);
    }
}

