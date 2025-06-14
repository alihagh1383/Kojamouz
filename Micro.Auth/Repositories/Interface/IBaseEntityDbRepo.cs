using Common.Type.Db;
using Micro.Auth.Models.Db;

namespace Micro.Auth.Repositories.Interface
{
    public interface IBaseEntityDbRepo<T> where T : BaseEntity
    {
        public T? GetById(Id id);
        public void DeleteById(Id id);
    }
}