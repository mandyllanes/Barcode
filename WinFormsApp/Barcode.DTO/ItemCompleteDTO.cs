using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Barcode.DTO
{
    public class ItemCompleteDTO
    {
        public int Id { get; set; }
        public string MarketCode { get; set; }
        public string ProductCode { get; set; }
        public string Name { get; set; }
        public string Code { get; set; }
        public uint? Control { get; set; }
        public string CodeComplete { get; set; }
    }
}
