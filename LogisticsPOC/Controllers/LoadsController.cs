using Microsoft.AspNetCore.Mvc;
using LogisticsPOC.Models;
using LogisticsPOC.Services;

namespace LogisticsPOC.Controllers
{
    public class LoadsController : Controller
    {
        private readonly ILoadService _loadService;

        public LoadsController(ILoadService loadService)
 {
        _loadService = loadService;
        }

      // GET: Loads
 public async Task<IActionResult> Index()
        {
 var loads = await _loadService.GetAllLoadsAsync();
  return View(loads);
        }

        // GET: Loads/Create
     public IActionResult Create()
        {
          return View();
        }

     // POST: Loads/Create
  [HttpPost]
    [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,PickupLocation,Destination,Weight,LoadStatus")] Load load)
    {
         if (ModelState.IsValid)
 {
      await _loadService.CreateLoadAsync(load);
          return RedirectToAction(nameof(Index));
     }
     return View(load);
 }

        // GET: Loads/Edit/5
        public async Task<IActionResult> Edit(int? id)
    {
          if (id == null)
    {
            return NotFound();
  }

   var load = await _loadService.GetLoadByIdAsync(id.Value);
       if (load == null)
     {
       return NotFound();
}
            return View(load);
        }

        // POST: Loads/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
 public async Task<IActionResult> Edit(int id, [Bind("Id,PickupLocation,Destination,Weight,LoadStatus,CreatedDate")] Load load)
     {
 if (id != load.Id)
       {
       return NotFound();
            }

    if (ModelState.IsValid)
    {
    try
    {
         await _loadService.UpdateLoadAsync(load);
      }
   catch (Exception)
   {
       if (!await _loadService.LoadExistsAsync(load.Id))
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
            return View(load);
      }

        // GET: Loads/Delete/5
        public async Task<IActionResult> Delete(int? id)
    {
  if (id == null)
         {
  return NotFound();
      }

var load = await _loadService.GetLoadByIdAsync(id.Value);
   if (load == null)
   {
        return NotFound();
 }

     return View(load);
        }

  // POST: Loads/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
   {
            await _loadService.DeleteLoadAsync(id);
   return RedirectToAction(nameof(Index));
        }
    }
}
