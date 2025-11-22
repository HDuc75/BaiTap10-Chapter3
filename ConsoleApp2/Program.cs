using System;

namespace NullableExample
{
    class Program
    {
        static void Main(string[] args)
        {
            int? number = null;

            if (number.HasValue)
            {
                Console.WriteLine(number.Value);
            }
            else
            {
                Console.WriteLine("Number is null");
            }
        }
    }
}


