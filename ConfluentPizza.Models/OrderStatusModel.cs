using ConfluentPizza.Config;

namespace ConfluentPizza.Models;

public record OrderStatusModel(OrderModel? Order, DateTime Timestamp, PizzaStatus Status) : StatusModel(Order?.OrderId ?? Guid.Empty, Timestamp, Status);
