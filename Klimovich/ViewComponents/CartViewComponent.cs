using Klimovich.Domain.Models;
using Klimovich.Extensions;
using Microsoft.AspNetCore.Mvc;

namespace Klimovich.ViewComponents
{
    public class CartViewComponent : ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            var cart = HttpContext.Session.Get<Cart>("cart") ?? new Cart();
            return View(cart);
        }
    }
}