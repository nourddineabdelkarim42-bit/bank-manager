using System;
using System.IO;
using System.Net.NetworkInformation;
using System.Security.Cryptography;
using bankManager;

namespace bankManager
{
    class Program
    {
        class BankSystem
        {
            // pin geniration method
            private string generate_code(int length = 8)
            {
                const string symbols = "abcdefghijklmnopqrstuvwxyz0123456789";
                char[] source = symbols.ToCharArray();
                char[] picked = RandomNumberGenerator.GetItems(source, length);
                return new string(picked);
            }

            // creating account
            public void create_account(string ownerName, string username, string password)
            {
                string pin = generate_code();
                Account account_created = new Account(pin ,ownerName, username, password);
                return account_created;
            }
        }
        static void Main(string[] args)
        {
            
        }
    }
}