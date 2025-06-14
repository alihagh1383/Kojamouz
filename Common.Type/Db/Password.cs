using Common.Exception.Ex;
using MrX.Web.Security;

namespace Common.Type.Db
{
    public class Password
    {
        public string _password { get; private set; } = null!;
        public Password() { }
        public Password(string password)
        {
            if (password == null) throw new PasswordNullEx();
            if (password.Length < 8) throw new PasswordMinLenEx();
            if (!PasswordCheck.UpLetters_checker(password)) throw new PasswordUpLettersEx();
            if (!PasswordCheck.LowLetters_checker(password)) throw new PasswordLowLettersEx();
            if (!PasswordCheck.Numbers_checker(password)) throw new PasswordNumbersEx();
            _password = PasswordHash.Hash(password);
        }
        public bool PasswordVerify(string password) => PasswordHash.Verify(password, _password);

        public static implicit operator string(Password password) { return password._password; }
        public static implicit operator Password(string Password) { return new Password(Password); }
        public override string ToString() => _password.ToString();

    }
}
