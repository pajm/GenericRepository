using GenericRepository.Core.Interfaces;

namespace GenericRepository.Core.Repositories
{
    public class InMemoryRepository<T> where T : class, IEntity
    {
        private List<T> _data = new();
        public T? GetById(int id) => _data.FirstOrDefault(x => x.Id == id);
        public IEnumerable<T> GetAll() => _data;
        public T Add(T entity)
        {
            int newId = _data.Any() ? _data.Max(a => a.Id) + 1 : 1;
            entity.Id = newId;
            _data.Add(entity);
            return entity;
        }
        public bool Delete(T obj) => _data.Remove(obj);
    }
}
