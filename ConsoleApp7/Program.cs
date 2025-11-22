#nullable enable
using System;
namespace NullableDemo
{
    class Program
    {
        static void Main(string[] args)
        {
            PrintLength("Hello, World!");
        }

        static void PrintLength(string? text)
        {
            if (text != null)
            {
                Console.WriteLine("Do dai cua chuoi la: " + text.Length);
            }
            else
            {
                Console.WriteLine("Chuoi la null");
            }
        }
    }
}


