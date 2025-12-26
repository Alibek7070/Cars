namespace Cars2.IRepositories
{
    public interface IGenericRepository<D>
    {
        D Add(D company);
        D GetById(int id);
        D Update(D company);
        void Remove(D company);
        IQueryable<D> GetAll();
    }
}
