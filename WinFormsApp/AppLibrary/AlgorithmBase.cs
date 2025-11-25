using Barcode.DTO;
using Barcode.Infraestructure.Model;

namespace Barcode.Application
{
    public interface AlgorithmBase
    {
        public void Initialize(Item data);
        public ItemDTO Execute(Item data);
    }
}
