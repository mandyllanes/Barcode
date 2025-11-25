using Barcode.TestingAlgorithm.Console.Algorithms.App;
using Barcode.TestingAlgorithm.Console.Algorithms.DTO;

namespace Barcode.TestingAlgorithm.Console
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<ModelDataDTO> list = new List<ModelDataDTO>();
            list.Add(new ModelDataDTO(0, 1, 3, 5, 6));
            list.Add(new ModelDataDTO(0, 1, 8, 5, 1));
            list.Add(new ModelDataDTO(0, 1, 1, 5, 8));

            var app = new AppGenerate(list);
            app.Run();
            System.Console.WriteLine("Ending!");
        }
    }
}
