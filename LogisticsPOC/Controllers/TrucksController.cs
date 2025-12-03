using Microsoft.AspNetCore.Mvc;
using LogisticsPOC.Models;
using LogisticsPOC.Services;

namespace LogisticsPOC.Controllers
{
    public class TrucksController : Controller
    {
        private readonly ITruckService _truckService;

        public TrucksController(ITruckService truckService)
        {
            _truckService = truckService;
        }

        // GET: Trucks
        public async Task<IActionResult> Index()
        {
            var trucks = await _truckService.GetAllTrucksAsync();
            return View(trucks);
        }

        // GET: Trucks/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Trucks/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,TruckNumber,TruckStatus,DriverName,Capacity")] Truck truck)
        {
            if (ModelState.IsValid)
            {
                await _truckService.CreateTruckAsync(truck);
                return RedirectToAction(nameof(Index));
            }
            return View(truck);
        }

        // GET: Trucks/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var truck = await _truckService.GetTruckByIdAsync(id.Value);
            if (truck == null)
            {
                return NotFound();
            }
            return View(truck);
        }

        // POST: Trucks/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,TruckNumber,TruckStatus,DriverName,Capacity,CreatedDate")] Truck truck)
        {
            if (id != truck.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    await _truckService.UpdateTruckAsync(truck);
                }
                catch (Exception)
                {
                    if (!await _truckService.TruckExistsAsync(truck.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            return View(truck);
        }

        // GET: Trucks/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var truck = await _truckService.GetTruckByIdAsync(id.Value);
            if (truck == null)
            {
                return NotFound();
            }

            return View(truck);
        }

        // POST: Trucks/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            await _truckService.DeleteTruckAsync(id);
            return RedirectToAction(nameof(Index));
        }
    }
}
