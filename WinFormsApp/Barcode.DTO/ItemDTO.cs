namespace Barcode.DTO
{
    public class ItemDTO
    {
        public string Name { get; set; }
        public string Code { get; set; }
        public int Control {  get; set; }
        public ProductDTO Product { get; set; }
    }
}
