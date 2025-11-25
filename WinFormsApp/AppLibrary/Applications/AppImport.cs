using Barcode.DTO;
using System;
using System.Collections.Generic;
using System.Formats.Asn1;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CsvHelper;

namespace Barcode.Application.Applications
{
    public class AppImport : AppBase
    {
        protected string filePath { get; set; }
        public AppImport() 
        {
            this.filePath = "F:\\Projects\\USA\\BarCode\\DatasFromWalmart.txt"; // Replace with the actual path
            
        }
        public override void Run()
        {
            CsvHelper.Configuration.IReaderConfiguration config = new CsvHelper.Configuration.CsvConfiguration(CultureInfo.InvariantCulture, (new ImportListDTO()).GetType());
            using (var reader = new StreamReader(filePath))
            using (var csv = new CsvReader(reader, config))
            {
                var records = csv.GetRecords<ImportListDTO>().ToList();

                AppBarcode app = new AppBarcode();
                app.ImportLista(records);
            }
        }
    }
}
