using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Barcode.TestingAlgorithm.Console.Algorithms.DTO
{
    public class ModelDataDTO
    {
        public int nA {  get; set; }
        public int nB { get; set; }
        public int nC { get; set; }
        public int nD { get; set; }
        public int control { get; set; }
        public ModelDataDTO(int _a, int _b, int _c, int _d, int _control) 
        { 
            nA = _a; nB = _b;   
            nC = _c; nD = _d; control = _control;
        }

        public int Evaluar(int _a, int _b, int _c, int _d)
        {
            int res = (nA*_a + nB*_b + nC*_c + nD*_d) % 10;
            return res;
        }
    }
}
