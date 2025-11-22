
using System;

namespace NullReferenceDemo
{
    class Program
    {
        static void Main(string[] args)
        {

            string message = null;
            Console.WriteLine(message.Length);  // Lỗi: NullReferenceException
        }
    }
}
