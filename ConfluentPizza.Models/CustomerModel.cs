namespace ConfluentPizza.Models;

public record CustomerModel(Guid OrderId, DateTime Timestamp, Guid CustomerId);
