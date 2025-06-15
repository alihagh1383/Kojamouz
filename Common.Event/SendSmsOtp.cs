using Common.Type.Db;

namespace Common.Event
{
    public class SendSmsOtp
    {
        public Phone Phone { get; set; } = null!;
        public string Otp { get; set; }
    }
}
