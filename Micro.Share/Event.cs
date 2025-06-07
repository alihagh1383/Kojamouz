using Newtonsoft.Json;

namespace Micro.Share
{
    public record Event([property: JsonIgnore] string For, [property: JsonIgnore] string Key);
}
