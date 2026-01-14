using Confluent.Kafka;
using ConfluentPizza.Config;
using ConfluentPizza.Models;
using ConfluentPizza.Status;
using Microsoft.Extensions.Logging;
using static ConfluentPizza.Config.StateStore;
using Database = ConfluentPizza.Data.Database;

// State Store (Get DB class dynamically)
var db = new Database(string.Format(ConfluentPizza.Config.Database.ConnectionString, Orders.DatabaseName));
db.CreateOrderTable();
db.DeletePastTimestamp(Orders.OrdersTable.TableName, Orders.OrdersTable.RetentionHours);
db.CreateStatusTable();
db.DeletePastTimestamp(Orders.StatusTable.TableName, Orders.StatusTable.RetentionHours);

var consumerConfig = new ConsumerConfig
{
    GroupId = $"{Kafka.ConsumerGroupIds.MicroserviceStatus}_{Environment.MachineName}",
    ClientId = $"{Kafka.ClientIds.MicroserviceStatus}_{Environment.MachineName}",
    AutoOffsetReset = AutoOffsetReset.Earliest,
    EnableAutoCommit = false
}.ApplyConfig();

var runner = new Runner(db)
{
    Consumer = new ConsumerBuilder<Guid, StatusModel>(consumerConfig)
        .SetKeyDeserializer(new GuidDeserializer())
        .SetValueDeserializer(new JsonDeSerializer<StatusModel>()).Build()
};
runner.Consumer.Subscribe(Kafka.Topics.PizzaStatus);
var logger = LoggerFactory.Create(builder => builder.AddConsole()).CreateLogger<Program>();
logger.LogInformation($"Subscribed to topic(s): {Kafka.Topics.PizzaStatus}");

// Set signal handler
var cts = new CancellationTokenSource();
Console.CancelKeyPress += (_, e) =>
{
    e.Cancel = true;
    cts.Cancel();
};


// Order status watchdog
var watchdogTask = Task.Run(() => runner.ThreadStatusWatchdog(cts.Token));

// Start consumer
runner.GetPizzaStatus(cts.Token);

// Wait for watchdog to complete
await watchdogTask;