using Microsoft.AspNetCore.Mvc;
using LogisticsPOC.Services;

namespace LogisticsPOC.Controllers.Api
{
    [Route("api/[controller]")]
    [ApiController]
  public class RoutesController : ControllerBase
 {
  private readonly IRouteService _routeService;

      public RoutesController(IRouteService routeService)
{
 _routeService = routeService;
   }

     // GET: api/Routes/5
  // Endpoint to get complete route details including truck and loads
      [HttpGet("{id}")]
      public async Task<ActionResult<RouteDetailsDto>> GetRouteDetails(int id)
   {
 var route = await _routeService.GetRouteWithDetailsAsync(id);

     if (route == null)
    {
   return NotFound(new { message = $"Route with ID {id} not found." });
          }

   var routeDetails = new RouteDetailsDto
      {
  RouteId = route.Id,
RouteName = route.RouteName,
      RouteStatus = route.RouteStatus,
  DepartureDateTime = route.DepartureDateTime,
    EstimatedArrivalDateTime = route.EstimatedArrivalDateTime,
          CreatedDate = route.CreatedDate,
  Truck = route.Truck != null ? new TruckDto
      {
    TruckId = route.Truck.Id,
     TruckNumber = route.Truck.TruckNumber,
    TruckStatus = route.Truck.TruckStatus,
       DriverName = route.Truck.DriverName,
  Capacity = route.Truck.Capacity
            } : null,
  Loads = route.RouteLoads.Select(rl => new LoadDto
       {
  LoadId = rl.Load.Id,
     PickupLocation = rl.Load.PickupLocation,
     Destination = rl.Load.Destination,
Weight = rl.Load.Weight,
   LoadStatus = rl.Load.LoadStatus,
    AssignedDate = rl.AssignedDate
    }).ToList()
      };

return Ok(routeDetails);
        }
    }

    // DTOs for the API response
    public class RouteDetailsDto
    {
 public int RouteId { get; set; }
 public string RouteName { get; set; } = string.Empty;
        public string RouteStatus { get; set; } = string.Empty;
        public DateTime DepartureDateTime { get; set; }
   public DateTime? EstimatedArrivalDateTime { get; set; }
  public DateTime CreatedDate { get; set; }
     public TruckDto? Truck { get; set; }
    public List<LoadDto> Loads { get; set; } = new();
 }

    public class TruckDto
    {
public int TruckId { get; set; }
   public string TruckNumber { get; set; } = string.Empty;
        public string TruckStatus { get; set; } = string.Empty;
   public string? DriverName { get; set; }
        public double Capacity { get; set; }
    }

    public class LoadDto
    {
        public int LoadId { get; set; }
     public string PickupLocation { get; set; } = string.Empty;
 public string Destination { get; set; } = string.Empty;
     public double Weight { get; set; }
        public string LoadStatus { get; set; } = string.Empty;
   public DateTime AssignedDate { get; set; }
    }
}
