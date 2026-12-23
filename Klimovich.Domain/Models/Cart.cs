using Klimovich.Domain.Entities;

namespace Klimovich.Domain.Models
{
    public class Cart
    {
        public int Id { get; set; }
        public Dictionary<int, CartItem> CartItems { get; set; } = new();

        public virtual void AddToCart(Dish dish)
        {
            if (CartItems.ContainsKey(dish.Id))
            {
                CartItems[dish.Id].Qty++;
            }
            else
            {
                CartItems.Add(dish.Id, new CartItem { Item = dish, Qty = 1 });
            }
        }

        public virtual void RemoveItems(int id) => CartItems.Remove(id);
        public virtual void ClearAll() => CartItems.Clear();

        public int Count => CartItems.Sum(i => i.Value.Qty);
        public double TotalCalories =>
            CartItems.Sum(i => i.Value.Item.Calories * i.Value.Qty);
    }
}