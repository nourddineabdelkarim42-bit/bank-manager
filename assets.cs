using System;

namespace bankManager
{
    // b1: Password helpers are now inside a static class instead of floating outside a class.
    // b1: Renamed from "assets" to PasswordHelper to describe what the class does.
    public static class PasswordHelper
    {
        // b1: Fixed the inner loop bug: it now increments j and scans every symbol.
        // b1: Counts occurrences of the given symbols and returns true when 'times' is reached.
        public static bool ContainsSymbols(string word, string symbols, int times)
        {
            int count = 0;

            for (int i = 0; i < word.Length; i++)
            {
                for (int j = 0; j < symbols.Length; j++)
                {
                    if (word[i] == symbols[j])
                    {
                        count++;
                    }

                    if (count >= times)
                    {
                        return true;
                    }
                }
            }

            return false;
        }

        // b1: Fixed the inverted length rule: a valid password must be at least 8 characters.
        // b1: Kept the rules: at least 2 symbols and matching confirmation password.
        public static bool CheckPassword(string password, string confirmPassword, ref string errorMessage)
        {
            const string symbols = "&()-_@^|[]{#~}";

            // b1: Null-safe check prevents crashes for empty console input.
            if (string.IsNullOrEmpty(password) || password.Length < 8)
            {
                errorMessage = "password too short";
                return false;
            }

            if (!ContainsSymbols(password, symbols, 2))
            {
                errorMessage = "your password should contain at least 2 symbols";
                return false;
            }

            if (password != confirmPassword)
            {
                errorMessage = "password doesnt match";
                return false;
            }

            errorMessage = "";
            return true;
        }
    }
}
