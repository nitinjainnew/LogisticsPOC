using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using LogisticsPOC.Models;
using LogisticsPOC.Services;

namespace LogisticsPOC.Controllers
{
    public class RouteMgmtController : Controller
    {
  private readonly IRouteService _routeService;
  private readonly ITruckService _truckService;

public RouteMgmtController(IRouteService routeService, ITruckService truckService)
     {
 _routeService = routeService;
       _truckService = truckService;
    }

 // GET: RouteMgmt
        public async Task<IActionResult> Index()
 {
   var routes = await _routeService.GetAllRoutesAsync();
   return View(routes);
   }

   // GET: RouteMgmt/Details/5
  public async Task<IActionResult> Details(int? id)
 {
  if (id == null)
      {
    return NotFound();
}

   var route = await _routeService.GetRouteWithDetailsAsync(id.Value);
 if (route == null)
   {
   return NotFound();
   }

return View(route);
     }

   // GET: RouteMgmt/Create
  public async Task<IActionResult> Create()
  {
  var availableTrucks = await _truckService.GetAvailableTrucksAsync();
 ViewData["TruckId"] = new SelectList(availableTrucks, "Id", "TruckNumber");
      return View();
   }

   // POST: RouteMgmt/Create
  [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,RouteName,RouteStatus,DepartureDateTime,EstimatedArrivalDateTime,TruckId")] Models.Route route)
        {
if (ModelState.IsValid)
 {
      await _routeService.CreateRouteAsync(route);
return RedirectToAction(nameof(Index));
   }
  
   var availableTrucks = await _truckService.GetAvailableTrucksAsync();
  ViewData["TruckId"] = new SelectList(availableTrucks, "Id", "TruckNumber", route.TruckId);
    return View(route);
 }

  // GET: RouteMgmt/AssignLoads/5
   public async Task<IActionResult> AssignLoads(int? id)
 {
  if (id == null)
         {
   return NotFound();
   }

   var route = await _routeService.GetRouteWithDetailsAsync(id.Value);
   if (route == null)
{
return NotFound();
   }

  var availableLoads = await _routeService.GetAvailableLoadsForRouteAsync(id.Value);
   var currentLoads = await _routeService.GetLoadsInRouteAsync(id.Value);

   ViewBag.AvailableLoads = availableLoads;
 ViewBag.CurrentLoads = currentLoads;
     
   return View(route);
   }

        // POST: RouteMgmt/AssignLoad
        [HttpPost]
   [ValidateAntiForgeryToken]
public async Task<IActionResult> AssignLoad(int routeId, int loadId)
     {
 await _routeService.AssignLoadToRouteAsync(routeId, loadId);
      return RedirectToAction(nameof(AssignLoads), new { id = routeId });
   }

 // POST: RouteMgmt/RemoveLoad
 [HttpPost]
   [ValidateAntiForgeryToken]
public async Task<IActionResult> RemoveLoad(int routeId, int loadId)
   {
   await _routeService.RemoveLoadFromRouteAsync(routeId, loadId);
   return RedirectToAction(nameof(AssignLoads), new { id = routeId });
   }

        // GET: RouteMgmt/ChangeTruck/5
   public async Task<IActionResult> ChangeTruck(int? id)
   {
 if (id == null)
       {
return NotFound();
  }

   var route = await _routeService.GetRouteByIdAsync(id.Value);
 if (route == null)
 {
    return NotFound();
  }

      var availableTrucks = await _truckService.GetAvailableTrucksAsync();
        var trucksForSelection = availableTrucks.ToList();
        
  // Add current truck to the list if it exists and isn't already there
  if (route.TruckId.HasValue && !trucksForSelection.Any(t => t.Id == route.TruckId.Value))
   {
     var currentTruck = await _truckService.GetTruckByIdAsync(route.TruckId.Value);
    if (currentTruck != null)
     {
  trucksForSelection.Add(currentTruck);
}
   }
  
      ViewData["TruckId"] = new SelectList(trucksForSelection, "Id", "TruckNumber", route.TruckId);
   return View(route);
  }

  // POST: RouteMgmt/ChangeTruck
        [HttpPost]
    [ValidateAntiForgeryToken]
  public async Task<IActionResult> ChangeTruck(int id, int? newTruckId)
 {
  try
    {
    await _routeService.ChangeTruckAsync(id, newTruckId);
     return RedirectToAction(nameof(Details), new { id = id });
}
        catch (InvalidOperationException)
    {
  return NotFound();
 }
  }

     // GET: RouteMgmt/Delete/5
   public async Task<IActionResult> Delete(int? id)
   {
            if (id == null)
            {
  return NotFound();
   }

  var route = await _routeService.GetRouteByIdAsync(id.Value);
   if (route == null)
   {
    return NotFound();
}

return View(route);
   }

      // POST: RouteMgmt/Delete/5
 [HttpPost, ActionName("Delete")]
   [ValidateAntiForgeryToken]
      public async Task<IActionResult> DeleteConfirmed(int id)
        {
  await _routeService.DeleteRouteAsync(id);
            return RedirectToAction(nameof(Index));
        }
}
}
