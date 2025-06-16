using Common.Type.Db;
using Common.Type.Enum;
using Micro.Auth.Models.Db;

namespace Micro.Auth.Repositories.Interface
{
    public interface IUserDbRepo : IBaseEntityDbRepo<User>
    {
        public void AddByPassword(Username username, Password password);
        public void AddByEmail(Username username, Email email);
        public void AddByPhone(Username username, Phone phone);

        public ICollection<User> GetAll(int page = 0, int count = 50, bool sortName = false, bool sortEmail = false, bool sortPhone = false);

        public User? GetByUsername(Username username);
        public User? GetByEmail(Email email);
        public User? GetByPhone(Phone phone);

        public void ConfirmPhone(Phone phone);
        public void ConfirmEmail(Email email);

        public ICollection<Otp> GetUserOtps(Id id);
        public void AddOtp(Id id, Otp otp);
        public void AddOtp(Phone phone, Otp otp);
        public void ClearOtps(Id id, OtpType type);

        public void ChengePassByUsername(Username username, Password password);
        public void ChengePassByEmail(Email email, Password password);
        public void ChengePassByPhone(Phone phone, Password password);
        public void ChengePassById(Id id, Password password);

        public void EditProf(Id id, Username? username = null, Email? email = null, Phone? phone = null);
        public void EditProf(Phone phone, Username username, Email? email = null);

        public void AddRole(Id id, string Role);
    }
}
