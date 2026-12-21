using System;
using System.Collections.Generic;
using System.Security.Cryptography;

namespace bankManager
{
    // b1: BankSystem is now a normal class in the bankManager namespace.
    // b1: Removed unused System.IO and System.Security.Principal imports.
    public class BankSystem
    {
        // b1: Stores created accounts so login can find them.
        private readonly List<Account> accounts = new List<Account>();

        // b1: Renamed generate_code to GenerateCode following C# naming conventions.
        private static string GenerateCode(int length = 8)
        {
            const string symbols = "abcdefghijklmnopqrstuvwxyz0123456789";
            char[] source = symbols.ToCharArray();
            char[] picked = RandomNumberGenerator.GetItems(source, length);
            return new string(picked);
        }

        // b1: Renamed create_account to CreateAccount; it still returns the created account.
        // b1: Rejects duplicate usernames so login lookup is unambiguous.
        public Account CreateAccount(string ownerName, string username, string password)
        {
            if (FindAccount(username) != null)
            {
                return null;
            }

            string pin = GenerateCode();
            Account accountCreated = new Account(pin, ownerName, username, password);
            accounts.Add(accountCreated);
            return accountCreated;
        }

        // b1: Added lookup method used by the login flow.
        public Account FindAccount(string username)
        {
            foreach (Account account in accounts)
            {
                if (account.Username == username)
                {
                    return account;
                }
            }

            return null;
        }
    }
}
