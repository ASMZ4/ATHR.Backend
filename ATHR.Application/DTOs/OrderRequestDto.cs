using System.Collections.Generic;

namespace ATHR.Application.DTOs
{
    public class OrderRequestDto
    {
        public string CustomerId { get; set; }
        public decimal TotalAmount { get; set; }
        public List<CartItemDto> CartItems { get; set; }
    }

    public class CartItemDto
    {
        public int PerfumeId { get; set; }
        public int Quantity { get; set; }
    }
}