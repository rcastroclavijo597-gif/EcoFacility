using EcoFacility.Contracts;
using EcoFacility.Persistence;

namespace EcoFacility.Infrastructure
{
    public class Repository<T, E> : IUnidOfWork, IRepository<T, E> where T : class, IFactory<T>, IEntity<E>, ISerialize<T>
    {
        private readonly List<T> _cache;
        private readonly IDataStore<T> _store;
        private readonly EqualityComparer<E> _comparador = EqualityComparer<E>.Default;

        public Repository(string path)
        {
            _store = new DataStore<T>(path);
            _cache = _store.LoadAll().ToList();
        }

        public int Count => _cache.Count;

        public void Add(T entity)
        {
            if (entity == null) throw new ArgumentNullException(nameof(entity));
            _cache.Add(entity);
        }

        public void AddRange(IEnumerable<T> entities)
        {
            _cache.AddRange(entities);
        }

        public void Delete(E id)
        {
            T entity = GetById(id);
            if (entity != null)
                _cache.Remove(entity);
        }

        public T GetById(E id)
        {
            return _cache.FirstOrDefault(d => _comparador.Equals(d.Id, id));
        }

        public IEnumerable<T> GetAll()
        {
            return _cache;
        }

        public void Update(T entity)
        {
            int index = _cache.FindIndex(d => _comparador.Equals(d.Id, entity.Id));
            if (index != -1)
                _cache[index] = entity;
        }

        public bool Exist(E id)
        {
            return _cache.Exists(d => _comparador.Equals(d.Id, id));
        }

        public void Commit()
        {
            _store.SaveAll(_cache);
        }
    }
}
