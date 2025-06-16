using Common.Exception.Ex;
using Common.Type.Db;
using Common.Type.Enum;
using Micro.Auth.Models.Db;
using Micro.Auth.Repositories.Interface;
using MongoDB.Driver;

namespace Micro.Auth.Repositories.Imp
{
    public class UserMongoRepo : BaseEntityMongoRepo<User>, IUserDbRepo
    {
        public UserMongoRepo(IMongoDatabase database)
        {
            Collection = database.GetCollection<User>(nameof(User));
        }
        public void AddByPassword(Username username, Password password)
        {
            if (GetByUsername(username) is not null) throw new UsernameExistEx();
            var newuser = new User() { UserName = username, Password = password };
            Collection.InsertOne(newuser);
        }
        public void AddByEmail(Username username, Email email)
        {
            if (GetByUsername(username) is not null) throw new UsernameExistEx();
            if (GetByEmail(email) is not null) throw new EmailExistEx();
            var newuser = new User() { UserName = username, Email = email };
            Collection.InsertOne(newuser);
        }
        public void AddByPhone(Username username, Phone phone)
        {
            if (GetByUsername(username) is not null) throw new UsernameExistEx();
            if (GetByPhone(phone) is not null) throw new PhoneExistEx();
            var newuser = new User() { UserName = username, Phone = phone };
            Collection.InsertOne(newuser);
        }

        public ICollection<User> GetAll(int page = 0, int count = 50, bool sortUsername = false, bool sortEmail = false, bool sortPhone = false)
        {
            var sort = Builders<User>.Sort.Ascending(p => p.CreateDate);
            if (sortUsername) sort.Ascending(p => p.UserName);
            if (sortEmail) sort.Ascending(p => p.Email);
            if (sortUsername) sort.Ascending(p => p.Phone);
            return Collection
                .Find(Builders<User>.Filter.Empty)
                .Sort(sort)
                .Skip(page * count).Limit(count)
                .ToList();
        }

        public User? GetByUsername(Username username)
        {
            return Collection.Find(p => p.UserName == username).FirstOrDefault();
        }
        public User? GetByEmail(Email email)
        {
            return Collection.Find(p => p.Email == email).FirstOrDefault();
        }
        public User? GetByPhone(Phone phone)
        {
            return Collection.Find(p => p.Phone == phone).FirstOrDefault();
        }

        public void ConfirmPhone(Phone phone)
        {
            Collection.UpdateOne(
                Builders<User>.Filter.Eq(p => p.Phone, phone),
                Builders<User>.Update.Set(p => p.IsPhoneConfirmed, true));
        }
        public void ConfirmEmail(Email email)
        {
            Collection.UpdateOne(
                Builders<User>.Filter.Eq(p => p.Email, email),
                Builders<User>.Update.Set(p => p.IsEmailConfirmed, true));
        }

        public ICollection<Otp> GetUserOtps(Id id)
        {
            if (GetById(id) is not { } u) throw new UserIdNotExistEx();
            return u.Otps;
        }
        public void AddOtp(Id id, Otp otp)
        {
            Collection.UpdateOne(
                Builders<User>.Filter.Eq(p => p.Id, id),
                Builders<User>.Update.AddToSet(p => p.Otps, otp));
        }
        public void AddOtp(Phone phone, Otp otp)
        {
            Collection.UpdateOne(
                Builders<User>.Filter.Eq(p => p.Phone, phone),
                Builders<User>.Update.AddToSet(p => p.Otps, otp));
        }

        public void ClearOtps(Id id, OtpType type)
        {
            if (GetById(id) is not { } u) throw new UserIdNotExistEx();
            u.Otps = u.Otps.Where(p => p.OtpFor != OtpType.Phone).ToList();
            Collection.UpdateOne(
                Builders<User>.Filter.Eq(p => p.Id, id),
                Builders<User>.Update.Set(p => p.Otps, u.Otps));
        }

        public void ChengePassByUsername(Username username, Password password)
        {
            Collection.UpdateOne(
                Builders<User>.Filter.Eq(p => p.UserName, username),
                Builders<User>.Update.Set(p => p.Password, password));
        }

        public void ChengePassByEmail(Email email, Password password)
        {
            Collection.UpdateOne(
               Builders<User>.Filter.Eq(p => p.Email, email),
               Builders<User>.Update.Set(p => p.Password, password));
        }

        public void ChengePassByPhone(Phone phone, Password password)
        {
            Collection.UpdateOne(
               Builders<User>.Filter.Eq(p => p.Phone, phone),
               Builders<User>.Update.Set(p => p.Password, password));
        }

        public void ChengePassById(Id id, Password password)
        {
            Collection.UpdateOne(
               Builders<User>.Filter.Eq(p => p.Id, id),
               Builders<User>.Update.Set(p => p.Password, password));
        }

        public void EditProf(Id id, Username? username = null, Email? email = null, Phone? phone = null)
        {

            UpdateDefinition<User>? update = null;
            if (username is not null) update = Builders<User>.Update.Set(p => p.UserName, username);
            if (email is not null)
                update = (update is null)
                     ? update.Set(p => p.Email, email).Set(p => p.IsEmailConfirmed, false)
                     : Builders<User>.Update.Set(p => p.Email, email).Set(p => p.IsEmailConfirmed, false);
            if (phone is not null)
                update = (update is null)
                     ? update.Set(p => p.Phone, phone).Set(p => p.IsPhoneConfirmed, false)
                     : Builders<User>.Update.Set(p => p.Phone, phone).Set(p => p.IsPhoneConfirmed, false);
            if (update is not null)
                Collection.UpdateOne(Builders<User>.Filter.Eq(p => p.Id, id), update);
        }

        public void EditProf(Phone phone, Username username, Email? email = null)
        {
            var update = Builders<User>.Update.Set(p => p.UserName, username);
            if (email is not null) update.Set(p => p.Email, email);
            Collection.UpdateOne(Builders<User>.Filter.Eq(p => p.Phone, phone), update);
        }

        public void AddRole(Id id, string Role)
        {
            Collection.UpdateOne(
              Builders<User>.Filter.Eq(p => p.Id, id),
              Builders<User>.Update.AddToSet(p => p.Roles, Role));
        }
    }
}
