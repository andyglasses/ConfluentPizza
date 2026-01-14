using Confluent.Kafka;
using ConfluentPizza.Config;
using ConfluentPizza.Models;
using ConfluentPizza.Web.Models;
using Microsoft.AspNetCore.Mvc;

namespace ConfluentPizza.Web.Pages
{
    public class MenuModel : AuthedBasePageModel
    {
        private readonly IProducer<Guid, OrderStatusModel> _producer;

        public MenuModel(IProducer<Guid, OrderStatusModel> producer)
        {
            _producer = producer;
        }

        [BindProperty] public List<string> Sauces { get; set; } = Config.Pizza.Sauce.All;
        [BindProperty] public List<string> Cheeses { get; set; } = Config.Pizza.Cheese.All;
        [BindProperty] public List<string> MainToppings { get; set; } = Config.Pizza.MainTopping.All;
        [BindProperty] public List<string> ExtraToppings { get; set; } = Config.Pizza.ExtraToppings.All;
        [BindProperty] public Order Order { get; set; } = new();



        public void OnGet()
        {
        }

        public IActionResult OnPost()
        {
            var order = new OrderModel(Guid.NewGuid(), DateTime.UtcNow,
                HttpContext.Session.GetString("Username") ?? "Unknown User",
                Guid.Parse(HttpContext.Session.GetString("CustomerId") ?? Guid.Empty.ToString()),
                PizzaStatus.OrderPlaced, Order.Sauce, Order.Cheese, Order.MainTopping, Order.SelectedExtraToppings);

            var db = new Data.Database(string.Format(Database.ConnectionString, StateStore.Orders.DatabaseName));
            db.AddOrder(order);
            db.UpsertStatus(order.OrderId, PizzaStatus.OrderPlaced);
            // set customerId, we are using this as an indicator that delivery has not been notified in time
            var message = new Message<Guid, OrderStatusModel>
            {
                Key = order.OrderId,
                Value = new OrderStatusModel(order, DateTime.UtcNow, PizzaStatus.OrderPlaced)
            };
            _producer.Produce(Kafka.Topics.PizzaOrdered, message);
            _producer.Flush(TimeSpan.FromSeconds(10));

            return RedirectToPage("ViewOrder", new { orderId = order.OrderId });
        }
    }
}
