using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string startString = Console.ReadLine();
            string[] arrayString = startString.Split();

            string longestWord = arrayString[0];
            foreach (string s in arrayString)
            {
                if (longestWord.Length < s.Length)
                {
                    longestWord = s;
                }
            }

            Console.WriteLine(longestWord);
            Console.ReadKey();
        }
    }
}
