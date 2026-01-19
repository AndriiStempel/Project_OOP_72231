using System;

namespace SystemRezerwacjiMiejsc
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            ConsoleMenu menu = new ConsoleMenu();
            menu.ShowMainMenu();
        }
    }
}
