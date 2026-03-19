using WebApplication3.Models;

namespace WebApplication3.Data.Services
{
    public interface IExpencesService
    {
        Task<IEnumerable<Expence>> GetAll();

        Task Add(Expence expence);
        IQueryable GetChartData();

        Task Delete(int id);

        Task<Expence> GetById(int id);

        Task<Expence> Edit(Expence neweditexpence);
    }
}
 