using Klimovich.Domain.Entities;

namespace Klimovich.Domain.Models
{
    public class CartItem
    {
        public Dish Item { get; set; } = default!;
        public int Qty { get; set; }
    }
}