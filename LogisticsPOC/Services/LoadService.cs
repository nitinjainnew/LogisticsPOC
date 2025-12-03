using Microsoft.EntityFrameworkCore;
using LogisticsPOC.Data;
using LogisticsPOC.Models;

namespace LogisticsPOC.Services
{
    public class LoadService : ILoadService
    {
        private readonly LogisticsDbContext _context;

        public LoadService(LogisticsDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Load>> GetAllLoadsAsync()
        {
            return await _context.Loads.ToListAsync();
        }

        public async Task<Load?> GetLoadByIdAsync(int id)
        {
            return await _context.Loads.FirstOrDefaultAsync(l => l.Id == id);
        }

        public async Task<Load> CreateLoadAsync(Load load)
        {
            load.CreatedDate = DateTime.Now;
            _context.Loads.Add(load);
            await _context.SaveChangesAsync();
            return load;
        }

        public async Task<Load> UpdateLoadAsync(Load load)
        {
            _context.Loads.Update(load);
            await _context.SaveChangesAsync();
            return load;
        }

        public async Task<bool> DeleteLoadAsync(int id)
        {
            var load = await _context.Loads.FindAsync(id);
            if (load == null)
            {
                return false;
            }

            _context.Loads.Remove(load);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> LoadExistsAsync(int id)
        {
            return await _context.Loads.AnyAsync(e => e.Id == id);
        }
    }
}
