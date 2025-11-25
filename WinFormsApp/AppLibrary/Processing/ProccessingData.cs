using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices.Marshalling;
using System.Text;
using System.Threading.Tasks;

namespace Barcode.Application.Processing
{
    public class ProccessingData
    {
        public ProccessingData() { }
        public int[] GetNumber(string cad, bool pares = false)
        {
            List<int> result = new List<int>();
            for (int i = 0; i < cad.Length; i++)
            {
                if (pares && i % 2 == 1)
                    result.Add( Int32.Parse( cad[i].ToString()));
                if (!pares && i % 2 == 0)
                    result.Add(Int32.Parse(cad[i].ToString()));
            }

            return result.ToArray();
        }
    }
}
