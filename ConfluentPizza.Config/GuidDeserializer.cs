using Confluent.Kafka;
using System.Text;

namespace ConfluentPizza.Config;
public class GuidDeserializer : IDeserializer<Guid>
{
    public Guid Deserialize(ReadOnlySpan<byte> data, bool isNull, SerializationContext context)
    {
        var stringVal = Encoding.UTF8.GetString(data);
        return Guid.Parse(stringVal);
    }
}
