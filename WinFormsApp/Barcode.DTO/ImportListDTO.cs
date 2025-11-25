using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Barcode.DTO
{
    public class ImportListDTO
    {
        public string Data { get; set; }
        public string Name { get; set; }
        public decimal? Price { get; set; }
        public decimal? Weight { get; set; }
    }
}
