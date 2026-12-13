using System;

namespace bankManager
{
    class Program
    {
        class Account ccccccccc
        {
            private string PIN;
            private string username;
            private string password;
            private string ownerName;
            private double balance;

            // constructor
            public Account(string PIN, string ownerName, string username, string password, double balance = 0)
            {
                this.PIN = PIN;
                this.ownerName =ownerName;
                this.balance = balance;
                this.username = username;
                this.password = password;
            }

            // deposit method
            public void Deposit(double amount)
            {
                if (amount > 0 && amount < 1000)
                {
                    balance += amount;
                }
            }

            // withdraw method
            public void withdraw(double amount)
            {
                if (balance > amount && amount > 0 && amount < 2500)
                {
                    balance -= amount;
                }
            }

            // see balance method
            public see_balance()
            {
                return balance;
            }
        }
        
    }
}