using ConfluentPizza.Config;

namespace ConfluentPizza.Web.Models;

public class OrderHeader
{
    public string OrderId { get; set; } = string.Empty;
    public DateTime Timestamp { get; set; }
    public PizzaStatus Status { get; set; } = PizzaStatus.Else;
    public Order Order { get; set; } = new();
}
