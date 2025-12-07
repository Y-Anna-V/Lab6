using System;
using System.Collections.Generic;
using System.Data.SqlTypes;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string startString = Console.ReadLine();
            string resultString = "";
            int cnt = 0;

            foreach (char s in startString)
            {
                if (s == '{')
                {
                    cnt++;
                }
                else if (s == '}')
                {
                        cnt--;
                }

                else 
                {
                    if (cnt == 0)
                    {
                        resultString += s;
                    }
                }
                
            }

            Console.WriteLine(resultString);

            Console.ReadKey();
        }
    }
}
