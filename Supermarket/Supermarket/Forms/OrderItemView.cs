namespace Supermarket.Forms
{
    public class OrderItemView
    {
        public int ProductId { get; set; }
        public string Name { get; set; }   // Product.Name
        public int Quantity { get; set; }
        public decimal Price { get; set; }
        public decimal Total => Quantity * Price;
    }
}