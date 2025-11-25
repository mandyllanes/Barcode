using Barcode.Application.Processing;
using Barcode.DTO;
using Barcode.Infraestructure.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Barcode.Application.Applications
{
    public class AppTesting : AppBase
    {
        public AppTesting() { }
        public override void Run()
        {
            var processing = new ProccessingData();
            var repo = new MainRepository();
            List<ItemCompleteDTO> list = repo.GetForTesting();
            foreach (var item in list) 
            {
                var original_digit = item.CodeComplete.Substring(item.CodeComplete.Length - 1);
                var arr_odd = processing.GetNumber(item.CodeComplete);
                var total1 = arr_odd.Sum() * 3;
                var arr_even = processing.GetNumber(item.CodeComplete, true);
                arr_even = arr_even.Take(arr_even.Count() - 1).ToArray();
                var total = total1 + arr_even.Sum();
                var digit = (10 - (total % 10)) % 10;

                var result = digit.ToString() == original_digit;

                Console.WriteLine($"{item.Id} .- {item.Name} ({item.CodeComplete}) -- {(result ? "OK" : "ERROR")}");
            }
        }
    }
}
