using Common.Exception.Ex;

namespace Common.Type.Db
{
    public class Username
    {
        public string _username { get; private set; } = null!;
        public Username() { }
        public Username(string username)
        {
            if (username == null) throw new UsernameNullEx();
            if (username.Length < 8) throw new UsernameMinLenEx();
            _username = username;
        }

        public static implicit operator string(Username u) { return u._username; }
        public static implicit operator Username(string username) { return new Username(username); }
        public override string ToString() => _username.ToString();
    }
}
