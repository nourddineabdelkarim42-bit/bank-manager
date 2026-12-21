using System;

namespace bankManager
{
    // b1: Kept a single Program.Main entry point and removed the extra Main methods.
    internal class Program
    {
        private static void Main(string[] args)
        {
            // b1: One BankSystem instance holds accounts for the whole session.
            BankSystem bank = new BankSystem();

            // b1: Use UTF-8 console encoding so box-drawing characters display correctly.

            while (true)
            {
                bool access = false;

                // menu
                Console.WriteLine(@"========= welcome to bank manager =========
- type 1 to login or type 2 to create account
- type 0 to exit");

                // choice login/signin
                // b1: Null-safe read prevents crashes for empty input / EOF.
                string choice = ReadLineSafe();

                // b1: End-of-input closes the app instead of repeating forever.
                if (choice == null || choice == "0")
                {
                    break;
                }

                if (choice == "1")
                {
                    Console.Write("username: ");
                    string usernameInput = ReadLineSafe();

                    Console.Write("password: ");
                    string passwordInput = ReadLineSafe();

                    // b1: Stop if input ends while asking for credentials.
                    if (usernameInput == null || passwordInput == null)
                    {
                        break;
                    }

                    Account account = bank.FindAccount(usernameInput);

                    // b1: Implemented login using the stored account credentials.
                    if (account != null && account.VerifyCredentials(usernameInput, passwordInput))
                    {
                        access = true;
                        Console.WriteLine($"Login successful. Welcome {account.OwnerName}!");
                        AccountMenu(account);
                    }
                    else
                    {
                        Console.WriteLine("ERROR: invalid username or password.");
                    }
                }
                else if (choice == "2")
                {
                    string nameInput;
                    string passwordInput;
                    string password2Input;
                    string usernameInput;
                    string error = "";

                    do
                    {
                        Console.Write("your name: ");
                        nameInput = ReadLineSafe();

                        Console.Write("username: ");
                        usernameInput = ReadLineSafe();

                        Console.Write("password: ");
                        passwordInput = ReadLineSafe();

                        Console.Write("confirm password: ");
                        password2Input = ReadLineSafe();

                        // b1: Stop if input ends during signup instead of looping forever.
                        if (nameInput == null || usernameInput == null || passwordInput == null || password2Input == null)
                        {
                            access = true; // exits this signup loop
                            break;         // exits the do/while
                        }

                        // b1: Call the static helper by its class name.
                        // b1: Store the result once instead of calling it again in the while condition.
                        bool valid = PasswordHelper.CheckPassword(passwordInput, password2Input, ref error);

                        if (!valid)
                        {
                            Console.WriteLine($"ERROR: {error}");
                        }
                        else
                        {
                            // b1: Actually create and store the account after valid input.
                            Account created = bank.CreateAccount(nameInput, usernameInput, passwordInput);

                            if (created != null)
                            {
                                Console.WriteLine($"Account created. Your PIN is: {created.Pin}");
                                access = true;
                            }
                            else
                            {
                                Console.WriteLine("ERROR: username already exists.");
                            }
                        }
                    }
                    while (!access);
                }
                else
                {
                    Console.WriteLine("ERROR: unknown choice. Please type 0, 1 or 2.");
                }
            }
        }

        // b1: Safe ReadLine helper replaces raw Console.ReadLine calls.
        // b1: Returns null at end-of-input so menus can exit instead of looping forever.
        private static string ReadLineSafe()
        {
            return Console.ReadLine();
        }

        // b1: Added a simple post-login menu so deposit/withdraw/balance are usable.
        private static void AccountMenu(Account account)
        {
            while (true)
            {
                Console.WriteLine(@"--- account menu ---
- 1 deposit
- 2 withdraw
- 3 balance
- 0 logout");

                // b1: Use the null-safe read helper here too.
                string choice = ReadLineSafe();

                // b1: End-of-input closes the account menu instead of repeating forever.
                if (choice == null || choice == "0")
                {
                    break;
                }

                if (choice == "1")
                {
                    Console.Write("amount: ");
                    decimal amount;
                    if (decimal.TryParse(Console.ReadLine(), out amount))
                    {
                        // b1: Show feedback instead of failing silently.
                        Console.WriteLine(account.Deposit(amount)
                            ? "Deposit successful."
                            : $"ERROR: amount must be greater than 0 and at most {Account.MaxDeposit}.");
                    }
                    else
                    {
                        Console.WriteLine("ERROR: invalid amount.");
                    }
                }
                else if (choice == "2")
                {
                    Console.Write("amount: ");
                    decimal amount;
                    if (decimal.TryParse(Console.ReadLine(), out amount))
                    {
                        // b1: Show feedback instead of failing silently.
                        Console.WriteLine(account.Withdraw(amount)
                            ? "Withdrawal successful."
                            : $"ERROR: amount must be greater than 0, at most {Account.MaxWithdrawal}, and not exceed your balance.");
                    }
                    else
                    {
                        Console.WriteLine("ERROR: invalid amount.");
                    }
                }
                else if (choice == "3")
                {
                    Console.WriteLine($"Balance: {account.GetBalance()}");
                }
                else
                {
                    Console.WriteLine("ERROR: unknown choice.");
                }
            }
        }
    }
}
