using Barcode.Application.Processing;
using Barcode.DTO;
using Barcode.Infraestructure.Model;
using Barcode.Infraestructure.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Barcode.Application.Applications
{
    public class AppCalculate : AppBase
    {
        public AppCalculate()
        {

        }
        public override void Run()
        {
            var model = new ModelMeat();
            var processing = new ProccessingData();
            var repo = new MainRepository();
            List<ItemCompleteDTO> list = repo.GetForCalculate();
            foreach (var item in list)
            {
                var completeCode = string.Format($"{item.MarketCode}{item.ProductCode}{item.Code}");
                var arr_odd = processing.GetNumber(completeCode);
                var total1 = arr_odd.Sum() * 3;
                var arr_even = processing.GetNumber(completeCode, true);

                var total = total1 + arr_even.Sum();
                var digit = (10 - (total % 10)) % 10;

                var itemSave = model.Items.Where(x => x.Id == item.Id).FirstOrDefault();
                if (itemSave != null) {
                    itemSave.Control = (uint)digit;
                    itemSave.CodeComplete = string.Format($"{item.MarketCode}{item.ProductCode}{item.Code}{digit}");

                    model.Update(itemSave);
                    model.SaveChanges();

                    Console.WriteLine($"{item.Id} .- {item.Name} ({completeCode}) --> {digit}");
                }

                
            }
        }
    }
}
