using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace laba9_home_c
{
    internal class Thermometer
    {
        public event Action TemperatureTooHigh;
        public void Measure(int value)
        {
            if ( value > 100)
            {
                TemperatureTooHigh.Invoke();
                Console.WriteLine("горячо");
            }
        }
    }
}
