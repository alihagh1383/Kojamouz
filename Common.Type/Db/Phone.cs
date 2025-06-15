using Common.Exception.Ex;
using System.ComponentModel.DataAnnotations;

namespace Common.Type.Db
{
    public class Phone
    {
        static PhoneAttribute PhoneAttribute = new PhoneAttribute();
        private string _phone { get; set; } = null!;
        [Phone]
        [Required(AllowEmptyStrings = false)]
        public string Value
        {
            get => _phone; set
            {
                if (!PhoneAttribute.IsValid(value)) throw new PhoneNotValid();
                if (!value.StartsWith('+')) throw new PhoneNotStartWhitPlus();
                if (!value.StartsWith("+98")) throw new PhoneNotForIran();
                _phone = value;
            }
        }
        public Phone() { }
        public Phone(string phone) { Value = phone; }

        public static implicit operator Phone?(string? phone) { if (string.IsNullOrWhiteSpace(phone)) return null; return new Phone(phone); }
        public static implicit operator string?(Phone? phone) { return phone?._phone; }
        public override string ToString() { return _phone; }
    }
}
