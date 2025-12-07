using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string startString = Console.ReadLine();
            string[] arrayString = startString.Split();

            string invertString = "";
            string checkString = "";

            foreach (string s in arrayString)
            {
                char[] arrayS = s.ToLower().ToCharArray();

                for (int i = 0; i < s.Length; i++)
                {
                    invertString = arrayS[i] + invertString;
                    checkString = checkString + arrayS[i];
                }
            }
            if (invertString == checkString)
            {
                Console.WriteLine("Строка является палиндромом");
            }
            else
            {
                Console.WriteLine("Строка не является палиндромом");
            }
            Console.ReadKey();
        }
    }
}
