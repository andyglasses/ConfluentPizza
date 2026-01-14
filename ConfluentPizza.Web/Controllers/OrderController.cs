using ConfluentPizza.Config;
using Microsoft.AspNetCore.Mvc;

namespace ConfluentPizza.Web.Controllers
{
    [Route("")]
    public class OrderController : Controller
    {
        [HttpPut("/order/{orderId}")]
        public JsonResult AjaxStatusCallback(Guid orderId)
        {
            var customerId = Guid.Parse(HttpContext.Session.GetString("CustomerId") ?? Guid.Empty.ToString());
            var db = new Data.Database(string.Format(Database.ConnectionString, StateStore.Orders.DatabaseName));
            var details = db.GetOrderById(orderId, customerId);
            if (details == null)
            {
                return new JsonResult(string.Empty);
            }

            return new JsonResult(new
            {
                status = (int)details.Status,
                str = Utils.GetEnumDescription(details.Status)
            });
        }

        [HttpPut("/logs/{orderId}")]
        public JsonResult AjaxLogsCallback(Guid orderId)
        {
            return new JsonResult(string.Empty);
        }
    }
}
