using Common.Exception.Ex;
using System.ComponentModel.DataAnnotations;

namespace Common.Type.Db
{
    public class Email
    {
        static EmailAddressAttribute addressAttribute = new EmailAddressAttribute();
        public string _email { get; private set; } = null!;
        public Email() { }
        public Email(string email)
        {
            if (!addressAttribute.IsValid(email)) throw new EmailNotValidEx();
            _email = email;
        }

        public static implicit operator Email?(string? email) { if (string.IsNullOrWhiteSpace(email)) return null; return new Email(email); }
        public static implicit operator string?(Email? address) { return address?._email; }
        public override string ToString() => _email.ToString();
    }
}
