using Barcode.Application;
using Barcode.Application.Applications;
using Barcode.DTO;
using CsvHelper;
using System.Globalization;

namespace MainConsole
{
    internal class Program
    {
        static void Main(string[] args)
        {

            AppBase appBase = AppBuilder.getInstance(args[0]);
            appBase.Run();

            Console.WriteLine("Ending!");
            Console.ReadKey();
        }
    }
}
