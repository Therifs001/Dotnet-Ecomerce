using System.Collections.Generic;

namespace ecommercw.Models;

public class CartViewModel
{
    public List<CartItemVm> Items { get; set; } = new();
    public decimal Total { get; set; }

    public class CartItemVm
    {
        public Product Product { get; set; } = null!;
        public int Quantity { get; set; }
        public decimal Subtotal { get; set; }
    }
}
