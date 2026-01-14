using Confluent.Kafka;
using System.Text;
using System.Text.Json;

namespace ConfluentPizza.Config;
public class JsonDeSerializer<T> : IDeserializer<T>
{
    public T Deserialize(ReadOnlySpan<byte> data, bool isNull, SerializationContext context)
    {
        if (isNull)
        {
            return default!;
        }

        var json = Encoding.UTF8.GetString(data);

        if (string.IsNullOrEmpty(json))
        {
            return default!;
        }

        return JsonSerializer.Deserialize<T>(json) ?? default!;
    }
}
