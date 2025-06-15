using Common.Exception.Ex;
using System.ComponentModel.DataAnnotations;

namespace Common.Type.Db
{
    public class Email
    {
        static EmailAddressAttribute addressAttribute = new EmailAddressAttribute();
        private string _email { get; set; } = null!;
        [EmailAddress]
        [Required(AllowEmptyStrings = false)]
        public string Value
        {
            get => _email; set
            {
                if (!addressAttribute.IsValid(value)) throw new EmailNotValidEx();
                _email = value;
            }
        }

        public Email() { }
        public Email(string email) { Value = email; }

        public static implicit operator Email?(string? email) { if (string.IsNullOrWhiteSpace(email)) return null; return new Email(email); }
        public static implicit operator string?(Email? address) { return address?._email; }
        public override string ToString() => _email.ToString();
    }
}
