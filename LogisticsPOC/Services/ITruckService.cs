using LogisticsPOC.Models;

namespace LogisticsPOC.Services
{
    public interface ITruckService
    {
        Task<IEnumerable<Truck>> GetAllTrucksAsync();
        Task<Truck?> GetTruckByIdAsync(int id);
        Task<IEnumerable<Truck>> GetAvailableTrucksAsync();
        Task<Truck> CreateTruckAsync(Truck truck);
        Task<Truck> UpdateTruckAsync(Truck truck);
        Task<bool> DeleteTruckAsync(int id);
        Task<bool> TruckExistsAsync(int id);
    }
}
