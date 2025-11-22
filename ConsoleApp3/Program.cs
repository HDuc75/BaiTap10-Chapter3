using System;

namespace DemoProgram
{
    class Program
    {
        static void Main(string[] args)
        {
            int? number = null;
            int defaultValue = number ?? 0;
            Console.WriteLine(defaultValue);
        }
    }
}

