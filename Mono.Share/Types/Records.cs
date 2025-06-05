using Mono.Share.Types;

namespace Mono.Share.Types
{
    public record Files(string Name, Guid? FileId,Files? Parent = null );
    public record GpsLocation(double x, double y);
    public record DayTimeLen(DayOfWeek Day, TimeOnly Time, TimeOnly Len);
    public record Accessories(string Name, decimal Price);
    public record Presence(DateTime Date, bool IsPresence);
}

