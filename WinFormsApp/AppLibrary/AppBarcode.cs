using Barcode.DTO;
using Barcode.Infraestructure.Model;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Barcode.Application
{
    public class AppBarcode
    {
        protected ModelMeat _dbContext;
        public AppBarcode()
        {
            _dbContext = new ModelMeat();
        }
        public void ImportLista(List<ImportListDTO> list)
        {
            try
            {
                foreach (var item in list)
                {
                    string codeItem = item.Data.Substring(6, 5);
                    string codeProd = item.Data.Substring(1, 5);
                    Product prod = _dbContext.Products.Where(x => x.Code == codeProd).FirstOrDefault();
                    if (prod == null)
                    {
                        prod = new Product();
                        prod.MarketId = 1;
                        prod.Code = codeProd;
                        prod.Name = item.Name;
                        prod.Price = item.Price;
                        prod.Items = new List<Item>();
                        Item it = new Item();
                        it.Code = codeItem;
                        it.Weight = item.Weight;
                        it.Control = Convert.ToUInt32( item.Data.Substring(item.Data.Length - 1));
                        prod.Items.Add(it);

                        _dbContext.Products.Add(prod);

                        _dbContext.SaveChanges();
                    }
                    else
                    {
                        Item it = _dbContext.Items.Where(x => x.Code == codeItem && x.ProductId == prod.Id).FirstOrDefault();
                        if (it == null)
                        {
                            it = new Item();
                            it.Code = codeItem;
                            it.Weight = item.Weight;
                            it.Control = Convert.ToUInt32(item.Data.Substring(item.Data.Length - 1));
                            prod.Items.Add(it);

                            _dbContext.Products.Update(prod);

                            _dbContext.SaveChanges();
                        }
                    }

                    
                }
            }
            catch (Exception ex) 
            {
                throw ex;
            }
            
        }
    }
}
