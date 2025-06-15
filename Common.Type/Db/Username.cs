using Common.Exception.Ex;
using System.ComponentModel.DataAnnotations;

namespace Common.Type.Db
{
    public class Username
    {
        private string _username { get; set; } = null!;

        [MinLength(8)]
        [Required(AllowEmptyStrings = false)]
        public string Value
        {
            get => _username; set
            {
                if (value == null) throw new UsernameNullEx();
                if (value.Length < 8) throw new UsernameMinLenEx();
                _username = value;
            }
        }
        public Username() { }
        public Username(string username) { Value = username; }

        public static implicit operator string(Username u) { return u._username; }
        public static implicit operator Username(string username) { return new Username(username); }
        public override string ToString() => _username.ToString();
    }
}
