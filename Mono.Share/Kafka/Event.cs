using Newtonsoft.Json;

namespace Mono.Share.Kafka
{
    public record Event([property: JsonIgnore] string For, [property: JsonIgnore] string Key);
}
