using MiniShop.Domain.Contracts;

namespace MiniShop.Repository.Contracts;

// Shared operations. T must have an Id through IEntity.
public interface IRepository<T> where T : class, IEntity
{
    List<T> GetAll();
    T? FindById(int id);
    bool Add(T entity);
    bool Update(T entity);
    int GetNextId();
}
