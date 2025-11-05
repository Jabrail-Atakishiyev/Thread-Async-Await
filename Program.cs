using System;
using System.Threading;

class Program
{
    static void Main()
    {
        Thread t = new Thread(SayHello);
        t.Start();

    }

    static void SayHello()
    {
        for (int i = 0; i < 5; i++)
        {
            Console.WriteLine($"Hello {i + 1}");
            Thread.Sleep(500); // yarım saniyə gözləyir
        }
    }
}
