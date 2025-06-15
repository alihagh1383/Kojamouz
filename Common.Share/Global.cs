using System.Security.Claims;

namespace Common.Share
{
    public static class Global
    {
        public static DateTime NowDateTime => DateTime.UtcNow;
        public static int OtpLen { get; set; } = 8;
        public static string SMSTopic { get; set; } = "SMS";
        public static string SMSOTPKey { get; set; } = "OTP";
        public static string UserTopic { get; set; } = "User";
        public static string UserRigestirKey { get; set; } = "Rigester";
        public static string JWTId { get; set; } = ClaimTypes.NameIdentifier;
        public static string JWTUserName { get; set; } = ClaimTypes.Name;
        public static string JWTEmail { get; set; } = ClaimTypes.Email;
        public static string JWTPhone { get; set; } = ClaimTypes.MobilePhone;
        public static string JWTRole { get; set; } = ClaimTypes.Role;
    }
}
