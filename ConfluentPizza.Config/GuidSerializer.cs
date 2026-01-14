using System.Text;
using Confluent.Kafka;

namespace ConfluentPizza.Config;
public class GuidSerializer :ISerializer<Guid>
{
    public byte[] Serialize(Guid data, SerializationContext context)
    {
        return Encoding.UTF8.GetBytes(data.ToString());
    }
}
