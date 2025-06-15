using Common.Exception.Ex;
using MrX.Web.Security;
using System.ComponentModel.DataAnnotations;

namespace Common.Type.Db
{
    public class Password
    {
        private string _password { get; set; } = null!;
        [Required]
        [MinLength(8)]
        [RegularExpression("^(?=.*?[A-Z])(?=.*?[a-z])(?=.*?[0-9])(?=.*?[#?!@$%^&*-]).{8,}$")]
        public string Value
        {
            get => _password; set
            {
                if (value == null) throw new PasswordNullEx();
                if (value.Length < 8) throw new PasswordMinLenEx();
                if (!PasswordCheck.UpLetters_checker(value)) throw new PasswordUpLettersEx();
                if (!PasswordCheck.LowLetters_checker(value)) throw new PasswordLowLettersEx();
                if (!PasswordCheck.Numbers_checker(value)) throw new PasswordNumbersEx();
                _password = PasswordHash.Hash(value);
            }
        }
        public Password() { }
        public Password(string password) { Value = password; }
        public bool PasswordVerify(string password) => PasswordHash.Verify(password, _password);

        public static implicit operator string(Password password) { return password._password; }
        public static implicit operator Password(string Password) { return new Password(Password); }
        public override string ToString() => _password.ToString();

    }
}
