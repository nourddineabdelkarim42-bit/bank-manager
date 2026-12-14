using System;

namespace bankManager
{
    class Program
    {
        //check is the word contains
        static bool is_word_contains(string word, string symboles, int times)
        {
            int count = 0;
            for(int i=0; i<word.Length; i++)
            {
                for(int j=0; i<symboles.Length; i++)
                {
                    if (word[i] == symboles[j])
                    {
                        count ++;
                    }
                    if (count >= times)
                    {
                        return true;
                    }
                }
            }
            return false;
        }
        // chack is the password valid
        static bool checkPassword(string password1, string password2, ref string error_msg)
        {
            string symboles = "&()-_@^|[]{#~}";
            if (password1.Length < 8)
            {
                if (is_word_contains(password1, symboles, 2))
                {
                    if(password1 == password2)
                    {
                        return true;
                    }
                    error_msg = "password doesnt match";
                }
                else
                {
                    error_msg = "your password should contain at least 2 symboles";
                }
            }
            else
            {
                error_msg = "password too short";
            }
        }
        static void Main(string[] args)
        {
            
        }
    }
}