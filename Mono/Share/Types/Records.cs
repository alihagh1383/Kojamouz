using System;
using System.Collections.Generic;
using System.Text;

namespace Mono.Share.Types
{
    public record Files(string Name, Guid FileId);
    public record GpsLocation(double x, double y);
    public record DayTimeLen(DayOfWeek Day, TimeOnly Time, DateTimeOffset Len);
    public record Accessories(string Name, decimal Price);
}
