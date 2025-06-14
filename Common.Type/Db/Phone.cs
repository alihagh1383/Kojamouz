using Common.Exception.Ex;
using System.ComponentModel.DataAnnotations;

namespace Common.Type.Db
{
    public class Phone
    {
        static PhoneAttribute PhoneAttribute = new PhoneAttribute();
        public string _phone { get; private set; } = null!;
        public Phone() { }
        public Phone(string phone)
        {
            if (!PhoneAttribute.IsValid(phone)) throw new PhoneNotValid();
            if (!phone.StartsWith('+')) throw new PhoneNotStartWhitPlus();
            if (!phone.StartsWith("+98")) throw new PhoneNotForIran();
            _phone = phone;
        }

        public static implicit operator Phone?(string? phone) { if (string.IsNullOrWhiteSpace(phone)) return null; return new Phone(phone); }
        public static implicit operator string?(Phone? phone) { return phone?._phone; }
        public override string ToString() { return _phone; }
    }
}
