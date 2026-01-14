using Confluent.Kafka;

namespace ConfluentPizza.Config;
public static class ExampleIni
{
    public static class Bootstrap
    {
        public const string Server = ""; // eg. pkc-123a4b.eastus.azure.confluent.cloud:9092
    }

    public static class Security
    {
        public const SecurityProtocol Protocol = SecurityProtocol.SaslSsl;
    }

    public static class Sasl
    {
        public const SaslMechanism Mechanism = SaslMechanism.Plain;
        public const string Username = ""; // eg. AMQQYE3YWDZEISMZ
        public const string Password = ""; // eg. jEkPzTvaH9HrNRL96SOAmp9LDmUIMsJIqIZzSDkumeD+nFo3RD+Wq/FU1t5hBd6
    }
}
