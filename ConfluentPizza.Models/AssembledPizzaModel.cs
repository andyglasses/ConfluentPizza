using ConfluentPizza.Config;

namespace ConfluentPizza.Models;

public record AssembledPizzaModel(Guid OrderId, PizzaStatus Status, DateTime Timestamp, int BakingTimeInSeconds);
