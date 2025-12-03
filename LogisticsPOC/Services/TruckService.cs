using Microsoft.EntityFrameworkCore;
using LogisticsPOC.Data;
using LogisticsPOC.Models;

namespace LogisticsPOC.Services
{
    public class TruckService : ITruckService
    {
        private readonly LogisticsDbContext _context;

        public TruckService(LogisticsDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Truck>> GetAllTrucksAsync()
        {
            return await _context.Trucks.ToListAsync();
        }

        public async Task<Truck?> GetTruckByIdAsync(int id)
        {
            return await _context.Trucks.FirstOrDefaultAsync(t => t.Id == id);
        }

        public async Task<IEnumerable<Truck>> GetAvailableTrucksAsync()
        {
            return await _context.Trucks
               .Where(t => t.TruckStatus == "Available")
             .ToListAsync();
        }

        public async Task<Truck> CreateTruckAsync(Truck truck)
        {
            truck.CreatedDate = DateTime.Now;
            _context.Trucks.Add(truck);
            await _context.SaveChangesAsync();
            return truck;
        }

        public async Task<Truck> UpdateTruckAsync(Truck truck)
        {
            _context.Trucks.Update(truck);
            await _context.SaveChangesAsync();
            return truck;
        }

        public async Task<bool> DeleteTruckAsync(int id)
        {
            var truck = await _context.Trucks.FindAsync(id);
            if (truck == null)
            {
                return false;
            }

            _context.Trucks.Remove(truck);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> TruckExistsAsync(int id)
        {
            return await _context.Trucks.AnyAsync(e => e.Id == id);
        }
    }
}
