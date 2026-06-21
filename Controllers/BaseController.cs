using System.Collections.Generic;

namespace Millio.Controllers
{
    public abstract class BaseController<T>
    {
        public abstract List<T> GetAll();
        public abstract bool Create(T entity);
        public abstract bool Update(T entity);
        public abstract bool Delete(int id);
        public virtual bool Validate(T entity) => entity != null;
    }
}
