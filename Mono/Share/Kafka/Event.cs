using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace Mono.Share.Kafka
{
    public record Event([property: JsonIgnore] string For, [property: JsonIgnore] string Key);
}
