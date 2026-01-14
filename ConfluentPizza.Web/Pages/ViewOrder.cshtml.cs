using ConfluentPizza.Config;
using ConfluentPizza.Models;
using ConfluentPizza.Web.Models;
using Microsoft.AspNetCore.Mvc;

namespace ConfluentPizza.Web.Pages
{
    [IgnoreAntiforgeryToken(Order = 1001)]
    public class ViewOrderModel : AuthedBasePageModel
    {
        public void OnGet(Guid orderId)
        {
            var db = new Data.Database(string.Format(Database.ConnectionString, StateStore.Orders.DatabaseName));
            var customerId = Guid.Parse(HttpContext.Session.GetString("CustomerId") ?? Guid.Empty.ToString());
            var order = db.GetOrderById(orderId, customerId);
            if (order == null)
            {
                Error = "Order not found";
            }
            else
            {
                Order = order;
                StatusDelivered = Order.Status == PizzaStatus.Delivered ? "Delivered" : "Not delivered";
            }
        }

        [BindProperty] public OrderModel Order { get; set; } = null!;
        [BindProperty] public string Error { get; set; } = string.Empty;
        [BindProperty] public string StatusDelivered { get; set; } = string.Empty;
       
    }
}
