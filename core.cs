using System;
using bankManager;

namespace bankManager
{
    class Program
    {
        static void Main(string[] args)
        {
            while (true)
            {
                bool access = false;

                // menu
                Console.WriteLine(@"========= welcome to bank manager =========
-type 1 to login or type 2 to create account" + "\n");

                // choice login/signin
                string choice = Console.ReadLine();

                if (choice == "1")
                {
                    
                }
                else if(choice == "2")
                {
                    string name_input, name_input, password_input, password2_input;

                    do
                    {
                        Console.Write("your name: ");
                        name_input = Console.ReadLine();

                        Console.Write("username: ");
                        username_input = Console.ReadLine();

                        Console.Write("password: ");
                        password_input = Console.ReadLine();

                        Console.Write("confirm password: ");
                        password2_input = Console.ReadLine();
                    }while(1);

                }
            }
        }
    }
}