using Confluent.Kafka;
using ConfluentPizza.Config;
using ConfluentPizza.Models;
using Microsoft.Extensions.Logging;

namespace ConfluentPizza.Bake;
internal class Runner
{
    private readonly ILogger<Program> _logger = LoggerFactory.Create(builder => builder.AddConsole()).CreateLogger<Program>();
    public required IProducer<Guid, StatusModel> Producer;
    public required IConsumer<Guid, AssembledPizzaModel> Consumer;

    internal async Task ReceivePizzaAssembled(CancellationToken cancellationToken)
    {
        while (!cancellationToken.IsCancellationRequested)
        {
            // Add a little delay just to allow the logs on the previous micro-service to be displayed first
            Thread.Sleep(150);

            try
            {
                var consumeResult = Consumer.Consume(cancellationToken);
                if (consumeResult != null)
                {
                    var orderId = consumeResult.Message.Key;
                    var bakingTime = consumeResult.Message.Value.BakingTimeInSeconds;

                    // Add a little delay just to allow the logs on the previous micro-service to be displayed first
                    await Task.Delay(150, cancellationToken);

                    _logger.LogInformation("Event Received. Topic: {topic} Key: {key} Value: {value}",
                        consumeResult.Topic, consumeResult.Message.Key, consumeResult.Message.Value);

                    _logger.LogInformation("Preparing order '{orderId}', baking time is {bakingTime} second(s)", orderId, bakingTime);
                    await Task.Delay(bakingTime * 1000, cancellationToken);
                    _logger.LogInformation("Order '{orderId}' is baked!", orderId);

                    // Update kafka topics
                    await PizzaBaked(orderId);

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

    private async Task PizzaBaked(Guid orderId)
    {
        var message = new Message<Guid, StatusModel>
        {
            Key = orderId,
            Value = new StatusModel(orderId, DateTime.UtcNow, PizzaStatus.PizzaBaked)
        };

        await Producer.ProduceAsync(Kafka.Topics.PizzaBaked, message);
        Producer.Flush(TimeSpan.FromSeconds(10));
    }
}
