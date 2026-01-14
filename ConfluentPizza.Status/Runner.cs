using Confluent.Kafka;
using ConfluentPizza.Config;
using Microsoft.Extensions.Logging;
using ConfluentPizza.Models;
using Database = ConfluentPizza.Data.Database;

namespace ConfluentPizza.Status;
internal class Runner(Database db)
{
    private readonly ILogger<Program> _logger = LoggerFactory.Create(builder => builder.AddConsole()).CreateLogger<Program>();
    public required IConsumer<Guid, StatusModel> Consumer;

    internal void GetPizzaStatus(CancellationToken cancellationToken)
    {

        while (!cancellationToken.IsCancellationRequested)
        {
            try
            {
                var consumeResult = Consumer.Consume(cancellationToken);
                if (consumeResult != null)
                {
                    _logger.LogInformation("Event Received. Topic: {topic} Key: {key} Value: {value}",
                        consumeResult.Topic, consumeResult.Message.Key, consumeResult.Message.Value);

                    var orderId = consumeResult.Message.Key;
                    var orderData = db.GetOrderById(orderId);

                    if (orderData == null)
                    {
                        _logger.LogError($"Order '{orderId}' not found");
                    }
                    else
                    {
                        PizzaStatus pizzaStatus;
                        try
                        {
                            pizzaStatus = consumeResult.Message.Value.Status;
                        }
                        catch (Exception ex)
                        {
                            pizzaStatus = PizzaStatus.SomethingWrong;
                            _logger.LogError(ex, $"Error when processing event.value() {consumeResult.Message.Value}");
                        }

                        _logger.LogInformation(
                            $"Order '{orderId}' status updated: {Utils.GetEnumDescription(pizzaStatus)} ({(int)pizzaStatus})");
                        db.UpdateOrderStatus(orderId, pizzaStatus);
                        db.UpsertStatus(orderId, pizzaStatus);

                        if (new[]
                            {
                                PizzaStatus.Stuck, PizzaStatus.Cancelled, PizzaStatus.Delivered,
                                PizzaStatus.SomethingWrong, PizzaStatus.Unknown
                            }.Contains(pizzaStatus))
                        {
                            db.DeleteStuckStatus(orderId);
                        }
                    }

                    // Manual commit
                    Consumer.Commit(consumeResult);
                }
            }
            catch (ConsumeException e)
            {
                _logger.LogError(e, "Consume error");
            }
        }
    }

    internal async Task ThreadStatusWatchdog(CancellationToken cancellationToken)
    {
        while (!cancellationToken.IsCancellationRequested)
        {
            var stuckStatus = db.CheckStatusStuck();
            foreach (var order in stuckStatus)
            {
                _logger.LogWarning($"Order '{order.OrderId}' got stuck!");
                db.UpdateOrderStatus(order.OrderId, PizzaStatus.Stuck);
                db.DeleteStuckStatus(order.OrderId);
            }

            await Task.Delay(TimeSpan.FromMinutes(StateStore.Orders.StatusWatchdogMinutes), cancellationToken);
        }
    }


}
