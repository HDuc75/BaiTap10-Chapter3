using System;

namespace DemoProgram
{
    class Program
    {
        static void Main(string[] args)
        {
            int? number = null;
            number ??= 10; // Nếu number là null, gán giá trị 10 cho nó
            Console.WriteLine(number);
        }
    }
}


