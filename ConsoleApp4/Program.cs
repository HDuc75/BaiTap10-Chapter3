using System;

namespace DemoProgram
{
    class Program
    {
        static void Main(string[] args)
        {
            int? number = null;
            int value = number.GetValueOrDefault();
            Console.WriteLine(value);
        }
    }
}


