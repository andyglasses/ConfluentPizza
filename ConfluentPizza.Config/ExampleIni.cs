using Confluent.Kafka;

namespace ConfluentPizza.Config;
public static class ExampleIni
{
    public static class Bootstrap
    {
        public const string Server = "pkc-56d1g.eastus.azure.confluent.cloud:9092";
    }

    public static class Security
    {
        public const SecurityProtocol Protocol = SecurityProtocol.SaslSsl;
    }

    public static class Sasl
    {
        public const SaslMechanism Mechanism = SaslMechanism.Plain;
        public const string Username = "GMQQYE3YWDZEISMZ";
        public const string Password = "ajEkPwTvaH0HrNRL96SOAmp9LDmKJMsJIqIZzSDkumeD+nFo3RD+Wq/FU1t6hBd6";
    }
}
