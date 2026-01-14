using ConfluentPizza.Config;

namespace ConfluentPizza.Models;

public record OrderModel(
    Guid OrderId,
    DateTime Timestamp,
    string Username,
    Guid CustomerId,
    PizzaStatus Status,
    string Sauce,
    string Cheese,
    string Topping,
    List<string> ExtraToppings);
