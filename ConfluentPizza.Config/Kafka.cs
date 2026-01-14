namespace ConfluentPizza.Config;

public static class Kafka
{
    public static class Topics
    {
        public const string PizzaPending = "pizza-pending";
        public const string PizzaOrdered = "pizza-ordered";
        public const string PizzaAssembled = "pizza-assembled";
        public const string PizzaBaked = "pizza-baked";
        public const string PizzaDelivered = "pizza-delivered";
        public const string PizzaStatus = "pizza-status";
    }

    public const int NumPartitions = 1;
    public const int ReplicationFactor = 3;

    public static class ConsumerGroupIds
    {
        public const string MicroserviceStatus = "pizza_status";
        public const string MicroserviceOrdered = "pizza_ordered";
        public const string MicroserviceAssembled = "pizza_assemble";
        public const string MicroserviceBaked = "pizza_bake";
        public const string MicroserviceDelivery = "pizza_delivery";
    }

    public static class ClientIds
    {
        public const string Webapp = "pizza_client_webapp";
        public const string MicroserviceStatus = "pizza_client_status";
        public const string MicroserviceOrdered = "pizza_client_ordered";
        public const string MicroserviceAssembled = "pizza_client_assemble";
        public const string MicroserviceBaked = "pizza_client_bake";
        public const string MicroserviceDelivery = "pizza_client_delivery";
    }
}
