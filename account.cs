using System;

namespace bankManager
{
    // b1: Account is now a normal top-level class instead of being nested inside another class.
    // b1: Money uses decimal (not double) because decimal is the correct type for currency.
    public class Account
    {
        // b1: Fields use camelCase naming and are private.
        private readonly string pin;
        private readonly string ownerName;
        private readonly string username;
        private readonly string password;

        private decimal balance;

        // b1: Constants replace the old magic numbers 1000 and 2500.
        public const decimal MaxDeposit = 1000m;
        public const decimal MaxWithdrawal = 2500m;

        // b1: Constructor uses PascalCase parameter style and assigns all fields.
        public Account(string pin, string ownerName, string username, string password, decimal balance = 0m)
        {
            this.pin = pin;
            this.ownerName = ownerName;
            this.username = username;
            this.password = password;
            this.balance = balance;
        }

        // b1: Read-only properties expose safe values to the rest of the program.
        public string Pin => pin;
        public string OwnerName => ownerName;
        public string Username => username;

        // b1: VerifyCredentials centralises login validation instead of exposing the password.
        public bool VerifyCredentials(string usernameToCheck, string passwordToCheck)
        {
            return username == usernameToCheck && password == passwordToCheck;
        }

        // b1: Deposit and Withdraw return bool so the caller can show success/failure feedback.
        // b1: Invalid amounts are rejected instead of failing silently.
        public bool Deposit(decimal amount)
        {
            if (amount <= 0m || amount > MaxDeposit)
            {
                return false;
            }

            balance += amount;
            return true;
        }

        public bool Withdraw(decimal amount)
        {
            // b1: balance >= amount allows withdrawing the full balance.
            if (amount <= 0m || amount > MaxWithdrawal || balance < amount)
            {
                return false;
            }

            balance -= amount;
            return true;
        }

        // b1: Renamed from see_balance to follow C# PascalCase conventions.
        public decimal GetBalance()
        {
            return balance;
        }
    }
}
