using Barcode.Application.Processing;
using Barcode.DTO;
using Barcode.Infraestructure.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Barcode.Application.Algorithms
{
    internal class AlgorithmOficial : AlgorithmBase
    {
        protected ProccessingData Process {  get; }
        protected BarcodeAlgoOficialDTO Data { get; set; }
        public AlgorithmOficial() 
        { 
            this.Process = new ProccessingData();
        }
        public void Initialize(Item data)
        {
            this.Data = new BarcodeAlgoOficialDTO();
            string cad = string.Format("2{0}{1}", data.Product.Code, data.Code);
            this.Data.Data = cad;
            this.Data.SegmentImpar = string.Concat( Process.GetNumber(cad));
            this.Data.SegmentPar = string.Concat(Process.GetNumber(cad, true));
        }
        public ItemDTO Execute(Item data)
        {
            Initialize(data);
            return new ItemDTO();
        }
    }
}
