using ConfluentPizza.Config;
using ConfluentPizza.Models;
using ConfluentPizza.Web.Models;
using Microsoft.AspNetCore.Mvc;

namespace ConfluentPizza.Web.Pages
{
    public class ViewOrdersModel : AuthedBasePageModel
    {
        public void OnGet()
        {
            var customerId = Guid.Parse(HttpContext.Session.GetString("CustomerId") ?? Guid.Empty.ToString());
            var db = new Data.Database(string.Format(Database.ConnectionString, StateStore.Orders.DatabaseName));
            Orders = db.GetOrdersByCustomerId(customerId);
        }

        [BindProperty] public List<OrderModel> Orders{ get; set; } = null!;
    }
}
