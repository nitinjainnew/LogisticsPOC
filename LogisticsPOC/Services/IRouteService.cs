using LogisticsPOC.Models;

namespace LogisticsPOC.Services
{
    public interface IRouteService
    {
        Task<IEnumerable<Models.Route>> GetAllRoutesAsync();
        Task<Models.Route?> GetRouteByIdAsync(int id);
        Task<Models.Route?> GetRouteWithDetailsAsync(int id);
        Task<Models.Route> CreateRouteAsync(Models.Route route);
        Task<Models.Route> UpdateRouteAsync(Models.Route route);
        Task<bool> DeleteRouteAsync(int id);
        Task<bool> RouteExistsAsync(int id);

        // Load management
        Task<IEnumerable<Load>> GetAvailableLoadsForRouteAsync(int routeId);
        Task<IEnumerable<Load>> GetLoadsInRouteAsync(int routeId);
        Task AssignLoadToRouteAsync(int routeId, int loadId);
        Task RemoveLoadFromRouteAsync(int routeId, int loadId);

        // Truck management
        Task ChangeTruckAsync(int routeId, int? newTruckId);
    }
}
