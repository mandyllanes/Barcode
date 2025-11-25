using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Barcode.DTO
{
    public class BarcodeAlgoOficialDTO
    {
        public string Data { get; set; }
        public string SegmentImpar { get; set; }
        public string SegmentPar { get; set; }
        public int Control { get; set; }

    }
}
