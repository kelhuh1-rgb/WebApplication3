using Microsoft.EntityFrameworkCore;
using WebApplication3.Data.Services;
using WebApplication3.Models;

namespace WebApplication3.Data.Service
{
    public class ExpencesService : IExpencesService
    {
        private readonly FinanceAppContext _context;

        public ExpencesService(FinanceAppContext context)
        {
            _context = context;
        }


        public async Task Add(Expence expence)
        {
            _context.Expences.Add(expence);
            await _context.SaveChangesAsync();
            
        }

        public async Task Delete(int id)
        {
            var expence = await _context.Expences.FindAsync(id);

            if(expence != null)
            {
                _context.Expences.Remove(expence);
                await _context.SaveChangesAsync();
            }
            
        }

        public async Task<Expence> Edit( Expence neweditexpence)
        {
            var expence = await _context.Expences.FindAsync(neweditexpence.Id);

            
            expence.Description = neweditexpence.Description;
            expence.Category = neweditexpence.Category;
            expence.Amount = neweditexpence.Amount;

            await _context.SaveChangesAsync();

            return expence;

        }

        public async Task<IEnumerable<Expence>> GetAll()
        {
            var expences = await _context.Expences.ToListAsync();

            return expences;
        }

        public async Task<Expence> GetById(int id)
        {
            var expence = await _context.Expences.FindAsync(id);

            return expence;
        }

        public IQueryable GetChartData()
        {
            var data = _context.Expences.GroupBy(x => x.Category).Select(g => new { Category = g.Key, Total = g.Sum(x => x.Amount)  });
            return data;


        }

        

       
    }
}
