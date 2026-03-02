using System;

namespace hometask;

public class Accaunt
{
    string? name;
    decimal balance;
    public Accaunt(string Name, decimal Balance)
    {
        name = Name;
        balance = Balance;
    }
    public void TakeMoney(decimal Money)
    {
        if(Money > balance)
        {
            System.Console.WriteLine("Not enough money inn your cash!");
            return;
        }
        balance = balance - Money;
    }

    public void SetBalance(decimal Money)
    {
        balance = balance + Money;
    }
    public void GetBalance()
    {
        System.Console.WriteLine($"{name}'s balance: {balance}");
    }
}
