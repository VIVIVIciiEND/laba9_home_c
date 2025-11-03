using MathLibrary;
using Newtonsoft.Json;
namespace laba9_home_c
{
    internal class Program
    {
        public delegate void Logger(string message);
        static void Main(string[] args)
        {
            //задание 1
            //MathTools r = new MathTools();
            //r.Add(4, 5);
            //r.Multiply(5,6);
            //задние 3
            //Logger r = LogToConsole;
            //r("dddddd");
            //задание 4
            //Thermometer t = new Thermometer();
            //t.TemperatureTooHigh += () => Console.WriteLine();
            //t.Measure(111);
            //задание 5
            //Pep s = new Pep();
            //s.PrintLength("ppp");
            //Pep s2 = new Pep();
            //s2.PrintLength(null);
            //задание 6
            //SmartLight l = new SmartLight();
            //l.Brightness = 100;
            //l.OnStateChanged += () =>
            //{
            //    Console.WriteLine($"лампа {(l.IsOn ? "вкл" : "вык")} яркость {l.Brightness}");
            //};
            //l.Toggle();

        }
        static void LogToConsole(string message)
        {
            Console.WriteLine(message);
        }
    }

}
