using Barcode.DTO;
using Barcode.Infraestructure.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Barcode.Infraestructure.Repositories
{
    public class MainRepository
    {
        public MainRepository() { }
        public List<ItemCompleteDTO> GetForTesting()
        {
            ModelMeat model = new ModelMeat();
            var list = from it in model.Samples
                       join pd in model.Products on it.ProductId equals pd.Id
                       join mk in model.Markets on pd.MarketId equals mk.Id
                       where mk.Id == 2
                       select new ItemCompleteDTO()
                       {
                           Id = it.Id,
                           Code = it.Code,
                           MarketCode = mk.Code,
                           ProductCode = pd.Code,
                           Name = pd.Name,
                           Control = it.Control,
                           CodeComplete = it.CodeComplete
                       };
            return list.ToList();
        }

        public List<ItemCompleteDTO> GetForCalculate()
        {
            ModelMeat model = new ModelMeat();
            var list = from it in model.Items
                       join pd in model.Products on it.ProductId equals pd.Id
                       join mk in model.Markets on pd.MarketId equals mk.Id
                       where it.Control == null
                       select new ItemCompleteDTO()
                       {
                           Id = it.Id,
                           Code = it.Code,
                           MarketCode = mk.Code,
                           ProductCode = pd.Code,
                           Name = pd.Name,
                       };
            return list.ToList();
        }
    }
}
