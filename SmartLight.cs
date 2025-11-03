using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace laba9_home_c
{
    internal class SmartLight
    {
        public bool IsOn { get ; set; }
        public int Brightness { get; set; }
        public event Action? OnStateChanged;
        public void Toggle()
        {
            if (IsOn == false)
            {
                IsOn = true;
                Console.WriteLine("вкл");
            }
            else
            {
                IsOn = false;
                Console.WriteLine("выкл");
            }
            OnStateChanged?.Invoke();
        }
    }
}
