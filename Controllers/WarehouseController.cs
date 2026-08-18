using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OCMS2.Interfaces;
using OCMS2.Models;
using OCMS2.ViewModels;

namespace OCMS2.Controllers
{
    [Authorize(Roles = "Admin,Manager,WarehouseOfficer")]
    public class WarehouseController : Controller
    {
        private readonly IWarehouseService _warehouseService;

        public WarehouseController(IWarehouseService warehouseService)
        {
            _warehouseService = warehouseService;
        }

        // GET: /Warehouse
        public async Task<IActionResult> Index()
        {
            var warehouses = await _warehouseService.GetAllWarehousesAsync();

            var viewModels = new List<WarehouseViewModel>();
            foreach (var w in warehouses)
            {
                viewModels.Add(new WarehouseViewModel
                {
                    WarehouseId = w.WarehouseId,
                    Name = w.Name,
                    Location = w.Location,
                    Capacity = w.Capacity,
                    Status = w.Status,
                    CurrentPackageCount = await _warehouseService.GetPackageCountAsync(w.WarehouseId)
                });
            }

            return View(viewModels);
        }

        // GET: /Warehouse/Details/5
        public async Task<IActionResult> Details(int id)
        {
            var warehouse = await _warehouseService.GetWarehouseByIdAsync(id);
            if (warehouse == null) return NotFound();

            var model = new WarehouseViewModel
            {
                WarehouseId = warehouse.WarehouseId,
                Name = warehouse.Name,
                Location = warehouse.Location,
                Capacity = warehouse.Capacity,
                Status = warehouse.Status,
                CurrentPackageCount = await _warehouseService.GetPackageCountAsync(warehouse.WarehouseId)
            };

            return View(model);
        }

        // GET: /Warehouse/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: /Warehouse/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(WarehouseViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var warehouse = new Warehouse
            {
                Name = model.Name,
                Location = model.Location,
                Capacity = model.Capacity,
                Status = model.Status
            };

            var success = await _warehouseService.CreateWarehouseAsync(warehouse);

            if (success)
            {
                TempData["SuccessMessage"] = "Warehouse-ka si guul leh ayaa loo abuuray!";
                return RedirectToAction(nameof(Index));
            }

            ModelState.AddModelError("", "Khalad ayaa dhacay.");
            return View(model);
        }

        // GET: /Warehouse/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            var warehouse = await _warehouseService.GetWarehouseByIdAsync(id);
            if (warehouse == null) return NotFound();

            var model = new WarehouseViewModel
            {
                WarehouseId = warehouse.WarehouseId,
                Name = warehouse.Name,
                Location = warehouse.Location,
                Capacity = warehouse.Capacity,
                Status = warehouse.Status
            };

            return View(model);
        }

        // POST: /Warehouse/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, WarehouseViewModel model)
        {
            if (id != model.WarehouseId) return BadRequest();

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var warehouse = new Warehouse
            {
                WarehouseId = model.WarehouseId,
                Name = model.Name,
                Location = model.Location,
                Capacity = model.Capacity,
                Status = model.Status
            };

            var success = await _warehouseService.UpdateWarehouseAsync(warehouse);

            if (success)
            {
                TempData["SuccessMessage"] = "Warehouse-ka si guul leh ayaa loo cusboonaysiiyay!";
                return RedirectToAction(nameof(Index));
            }

            ModelState.AddModelError("", "Khalad ayaa dhacay.");
            return View(model);
        }

        // POST: /Warehouse/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var success = await _warehouseService.DeleteWarehouseAsync(id);

                TempData[success ? "SuccessMessage" : "ErrorMessage"] =
                    success ? "Warehouse-ka waa la tirtiray!" : "Khalad ayaa dhacay.";
            }
            catch (Microsoft.EntityFrameworkCore.DbUpdateException)
            {
                // Foreign Key constraint — Warehouse-kan weli waxaa ku xiran packages
                TempData["ErrorMessage"] = "Warehouse-kan lama tirtiri karo — packages ayaa weli ku xiran. Marka hore packages-ka u wareeji warehouse kale.";
            }

            return RedirectToAction(nameof(Index));
        }
    }
}