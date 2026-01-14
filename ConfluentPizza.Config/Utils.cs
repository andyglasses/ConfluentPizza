using System.ComponentModel;
using System.Reflection;
using Confluent.Kafka;

namespace ConfluentPizza.Config;
public static class Utils
{
    public static string GetEnumDescription(Enum value)
    {
        FieldInfo? fi = value.GetType().GetField(value.ToString());

        if (fi is null) return string.Empty;

        if (fi.GetCustomAttributes(typeof(DescriptionAttribute), false) is DescriptionAttribute[] attributes && attributes.Any())
        {
            return attributes.First().Description;
        }

        return value.ToString();
    }

    public static ClientConfig ApplyConfig(this ClientConfig config)
    {
        config.BootstrapServers = ExampleIni.Bootstrap.Server;
        config.SecurityProtocol = ExampleIni.Security.Protocol;
        config.SaslUsername = ExampleIni.Sasl.Username;
        config.SaslPassword = ExampleIni.Sasl.Password;
        config.SaslMechanism = ExampleIni.Sasl.Mechanism;
        return config;
    }
}
