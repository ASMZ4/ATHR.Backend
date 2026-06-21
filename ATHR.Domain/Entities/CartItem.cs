namespace ATHR.Domain.Entities
{
    public class CartItem
    {
        public int Id { get; set; }
        public int ShoppingCartId { get; set; }
        public int PerfumeId { get; set; }
        public int Quantity { get; set; }

        // Navigation Properties
        public ShoppingCart ShoppingCart { get; set; }
        public Perfume Perfume { get; set; }
    }
}