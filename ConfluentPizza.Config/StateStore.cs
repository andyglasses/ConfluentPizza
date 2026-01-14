namespace ConfluentPizza.Config;
public static class StateStore
{
    public static class Orders
    {
        public const string DatabaseName = "orders";

        public static class OrdersTable
        {
            public const string TableName = "orders";
            public const int RetentionHours = 4;
        }

        public static class StatusTable
        {
            public const string TableName = "status";
            public const int RetentionHours = 4;
        }

        public const double StatusWatchdogMinutes = 0.25;
        public const double StatusInvalidTimeoutMinutes = 0.75;
        public static List<int> StatusCompleted = [ (int)PizzaStatus.Delivered, (int)PizzaStatus.Cancelled ];
    }

    public static class Delivery
    {
        public const string DatabaseName = "delivery";

        public static class CustomersTable
        {
            public const string TableName = "customers";
            public const int RetentionHours = 4;
        }
    }
}
