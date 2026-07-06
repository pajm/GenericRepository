namespace GenericRepository.Core.Interfaces
{
    public interface IRepository<T> where T : class, IEntity
    {
        T? GetById(int id);
        IEnumerable<T> GetAll();
        T Add(T entity);
        bool Delete(int id);
    }
}
