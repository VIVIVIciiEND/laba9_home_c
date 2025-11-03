using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace laba9_home_c
{
    internal class Pep
    {
        public void PrintLength(string? input)
        {
            if (input != null)
            {
                Console.WriteLine(input.Length);
            }
            else
            {
                Console.WriteLine("строка отсутвует");
            }
        }
    }
}
