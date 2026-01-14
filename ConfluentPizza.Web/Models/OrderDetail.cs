using Microsoft.AspNetCore.Mvc;

namespace ConfluentPizza.Web.Models;

public class OrderDetail
{
    public Config.PizzaStatus Status { get; set; }
    public DateTime Timestamp { get; set; }
}
