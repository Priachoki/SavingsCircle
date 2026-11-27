namespace SavingsCircle.API.Repositories.Interfaces
{
    public interface IRepository<T> where T : class
    {
        Task<T?> GetByIdAsync (int id);
        Task<List<T>> GetAllAsynce();
        Task AddAsync(T entity);
        void Update(T entity);
        void Remove(T entity);

        //Save every change made in this report in one go
        Task SaveChangesAsync();
    }
}
