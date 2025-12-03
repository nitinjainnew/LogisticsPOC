using Microsoft.EntityFrameworkCore;
using LogisticsPOC.Data;
using LogisticsPOC.Models;

namespace LogisticsPOC.Services
{
    public class RouteService : IRouteService
    {
        private readonly LogisticsDbContext _context;

        public RouteService(LogisticsDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Models.Route>> GetAllRoutesAsync()
        {
            return await _context.Routes
         .Include(r => r.Truck)
   .Include(r => r.RouteLoads)
      .ToListAsync();
        }

        public async Task<Models.Route?> GetRouteByIdAsync(int id)
        {
            return await _context.Routes
        .Include(r => r.Truck)
               .FirstOrDefaultAsync(r => r.Id == id);
        }

        public async Task<Models.Route?> GetRouteWithDetailsAsync(int id)
        {
            return await _context.Routes
          .Include(r => r.Truck)
              .Include(r => r.RouteLoads)
           .ThenInclude(rl => rl.Load)
          .FirstOrDefaultAsync(r => r.Id == id);
        }

        public async Task<Models.Route> CreateRouteAsync(Models.Route route)
        {
            route.CreatedDate = DateTime.Now;
            _context.Routes.Add(route);

            // Business Logic: Update truck status if assigned
            if (route.TruckId.HasValue)
            {
                var truck = await _context.Trucks.FindAsync(route.TruckId.Value);
                if (truck != null)
                {
                    truck.TruckStatus = "Occupied";
                    _context.Trucks.Update(truck);
                }
            }

            await _context.SaveChangesAsync();
            return route;
        }

        public async Task<Models.Route> UpdateRouteAsync(Models.Route route)
        {
            _context.Routes.Update(route);
            await _context.SaveChangesAsync();
            return route;
        }

        public async Task<bool> DeleteRouteAsync(int id)
        {
            var route = await _context.Routes
               .Include(r => r.RouteLoads)
            .FirstOrDefaultAsync(r => r.Id == id);

            if (route == null)
            {
                return false;
            }

            // Business Logic: Free up the truck
            if (route.TruckId.HasValue)
            {
                var truck = await _context.Trucks.FindAsync(route.TruckId.Value);
                if (truck != null)
                {
                    truck.TruckStatus = "Available";
                    _context.Trucks.Update(truck);
                }
            }

            // Business Logic: Update load statuses back to Pending
            foreach (var routeLoad in route.RouteLoads)
            {
                var load = await _context.Loads.FindAsync(routeLoad.LoadId);
                if (load != null)
                {
                    load.LoadStatus = "Pending";
                    _context.Loads.Update(load);
                }
            }

            _context.Routes.Remove(route);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> RouteExistsAsync(int id)
        {
            return await _context.Routes.AnyAsync(e => e.Id == id);
        }

        // Load management methods
        public async Task<IEnumerable<Load>> GetAvailableLoadsForRouteAsync(int routeId)
        {
            var assignedLoadIds = await _context.RouteLoads
              .Where(rl => rl.RouteId != routeId)
                 .Select(rl => rl.LoadId)
                    .ToListAsync();

            return await _context.Loads
               .Where(l => !assignedLoadIds.Contains(l.Id))
              .ToListAsync();
        }

        public async Task<IEnumerable<Load>> GetLoadsInRouteAsync(int routeId)
        {
            var route = await _context.Routes
           .Include(r => r.RouteLoads)
           .ThenInclude(rl => rl.Load)
            .FirstOrDefaultAsync(r => r.Id == routeId);

            return route?.RouteLoads.Select(rl => rl.Load).ToList() ?? new List<Load>();
        }

        public async Task AssignLoadToRouteAsync(int routeId, int loadId)
        {
            var routeLoad = new RouteLoad
            {
                RouteId = routeId,
                LoadId = loadId,
                AssignedDate = DateTime.Now
            };

            _context.RouteLoads.Add(routeLoad);

            // Business Logic: Update load status
            var load = await _context.Loads.FindAsync(loadId);
            if (load != null)
            {
                load.LoadStatus = "Assigned";
                _context.Loads.Update(load);
            }

            await _context.SaveChangesAsync();
        }

        public async Task RemoveLoadFromRouteAsync(int routeId, int loadId)
        {
            var routeLoad = await _context.RouteLoads
            .FirstOrDefaultAsync(rl => rl.RouteId == routeId && rl.LoadId == loadId);

            if (routeLoad != null)
            {
                _context.RouteLoads.Remove(routeLoad);

                // Business Logic: Update load status back to Pending
                var load = await _context.Loads.FindAsync(loadId);
                if (load != null)
                {
                    load.LoadStatus = "Pending";
                    _context.Loads.Update(load);
                }

                await _context.SaveChangesAsync();
            }
        }

        // Truck management methods
        public async Task ChangeTruckAsync(int routeId, int? newTruckId)
        {
            var route = await GetRouteByIdAsync(routeId);
            if (route == null)
            {
                throw new InvalidOperationException($"Route with ID {routeId} not found.");
            }

            var oldTruckId = route.TruckId;

            // Business Logic: Update old truck status to Available
            if (oldTruckId.HasValue)
            {
                var oldTruck = await _context.Trucks.FindAsync(oldTruckId.Value);
                if (oldTruck != null)
                {
                    oldTruck.TruckStatus = "Available";
                    _context.Trucks.Update(oldTruck);
                }
            }

            // Update route with new truck
            route.TruckId = newTruckId;
            _context.Routes.Update(route);

            // Business Logic: Update new truck status to Occupied
            if (newTruckId.HasValue)
            {
                var newTruck = await _context.Trucks.FindAsync(newTruckId.Value);
                if (newTruck != null)
                {
                    newTruck.TruckStatus = "Occupied";
                    _context.Trucks.Update(newTruck);
                }
            }

            await _context.SaveChangesAsync();
        }
    }
}
