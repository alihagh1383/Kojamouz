using Common.Type.Db;

namespace Common.Event
{
    public class UserRegisterEvent
    {
        public Username Username = null!;
        public Password? Password;
        public Email? Email;
        public Phone? Phone;
    }
}
