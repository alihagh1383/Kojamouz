using Common.Type.Db;
using Micro.Auth.Models.Db;
using Micro.Auth.Repositories.Interface;
using MongoDB.Driver;

namespace Micro.Auth.Repositories.Imp
{
    public class BaseEntityMongoRepo<T> : IBaseEntityDbRepo<T> where T : BaseEntity
    {
        protected IMongoCollection<T> Collection { get; set; } = null!;

        public void DeleteById(Id id)
        {
            Collection.UpdateOne(Builders<T>.Filter.Eq(p => p.Id, id), Builders<T>.Update.Set(p => p.IsDeleted, true));
        }
        public T? GetById(Id id)
        {
            return Collection.Find(p => p.Id == id).FirstOrDefault();
        }
    }
}
