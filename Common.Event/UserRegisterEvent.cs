using Common.Type.Db;
using System;
using System.Collections.Generic;
using System.Text;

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
