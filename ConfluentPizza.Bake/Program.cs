using Confluent.Kafka;
using ConfluentPizza.Bake;
using ConfluentPizza.Config;
using ConfluentPizza.Models;


var producerConfig = new ProducerConfig
{
    ClientId = $"{Kafka.ClientIds.MicroserviceBaked}_{Environment.MachineName}",
}.ApplyConfig();

var consumerConfig = new ConsumerConfig
{
    GroupId = $"{Kafka.ConsumerGroupIds.MicroserviceBaked}_{Environment.MachineName}",
    AutoOffsetReset = AutoOffsetReset.Earliest,
    EnableAutoCommit = false,
    ClientId = $"{Kafka.ClientIds.MicroserviceBaked}_{Environment.MachineName}",
}.ApplyConfig();

var producer = new ProducerBuilder<Guid, StatusModel>(producerConfig).SetKeySerializer(new GuidSerializer())
    .SetValueSerializer(new JsonSerializer<StatusModel>()).Build();
var consumer = new ConsumerBuilder<Guid, AssembledPizzaModel>(consumerConfig)
    .SetValueDeserializer(new JsonDeSerializer<AssembledPizzaModel>()).SetKeyDeserializer(new GuidDeserializer())
    .Build();

var runner = new Runner()
{
    Producer = producer,
    Consumer = consumer
};
runner.Consumer.Subscribe([Kafka.Topics.PizzaAssembled]);

var cts = new CancellationTokenSource();
Console.CancelKeyPress += (_, e) =>
{
    e.Cancel = true;
    cts.Cancel();
};
// Start consumer
await runner.ReceivePizzaAssembled(cts.Token);