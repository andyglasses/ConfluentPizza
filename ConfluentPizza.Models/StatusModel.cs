using ConfluentPizza.Config;

namespace ConfluentPizza.Models;

public record StatusModel(Guid OrderId, DateTime Timestamp, PizzaStatus Status);
