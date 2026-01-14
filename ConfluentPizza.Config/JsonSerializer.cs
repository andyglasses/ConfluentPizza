using Confluent.Kafka;
using System.Text;
using System.Text.Json;

namespace ConfluentPizza.Config;
public class JsonSerializer<T> : ISerializer<T>
{
    public byte[] Serialize(T data, SerializationContext context)
    {
        var json = JsonSerializer.Serialize(data);
        return Encoding.UTF8.GetBytes(json);
    }
}
