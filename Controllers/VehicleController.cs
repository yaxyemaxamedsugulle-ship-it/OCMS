using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OCMS2.Interfaces;
using OCMS2.Models;
using OCMS2.ViewModels;

namespace OCMS2.Controllers
{
    [Authorize(Roles = "Admin,Manager")]
    public class VehicleController : Controller
    {
        private readonly IVehicleService _vehicleService;

        public VehicleController(IVehicleService vehicleService)
        {
            _vehicleService = vehicleService;
        }

        public async Task<IActionResult> Index()
        {
            var vehicles = await _vehicleService.GetAllVehiclesAsync();
            return View(vehicles);
        }

        public async Task<IActionResult> Details(int id)
        {
            var vehicle = await _vehicleService.GetVehicleByIdAsync(id);
            if (vehicle == null) return NotFound();
            return View(vehicle);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(VehicleViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            var vehicle = new Vehicle
            {
                PlateNumber = model.PlateNumber,
                Type = model.Type,
                Status = model.Status,
                LastMaintenanceDate = model.LastMaintenanceDate
            };

            var success = await _vehicleService.CreateVehicleAsync(vehicle);

            if (success)
            {
                TempData["SuccessMessage"] = "Vehicle-ka si guul leh ayaa loo abuuray!";
                return RedirectToAction(nameof(Index));
            }

            ModelState.AddModelError("", "Khalad ayaa dhacay.");
            return View(model);
        }

        public async Task<IActionResult> Edit(int id)
        {
            var vehicle = await _vehicleService.GetVehicleByIdAsync(id);
            if (vehicle == null) return NotFound();

            var model = new VehicleViewModel
            {
                VehicleId = vehicle.VehicleId,
                PlateNumber = vehicle.PlateNumber,
                Type = vehicle.Type,
                Status = vehicle.Status,
                LastMaintenanceDate = vehicle.LastMaintenanceDate
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, VehicleViewModel model)
        {
            if (id != model.VehicleId) return BadRequest();
            if (!ModelState.IsValid) return View(model);

            var vehicle = new Vehicle
            {
                VehicleId = model.VehicleId,
                PlateNumber = model.PlateNumber,
                Type = model.Type,
                Status = model.Status,
                LastMaintenanceDate = model.LastMaintenanceDate
            };

            var success = await _vehicleService.UpdateVehicleAsync(vehicle);

            if (success)
            {
                TempData["SuccessMessage"] = "Vehicle-ka si guul leh ayaa loo cusboonaysiiyay!";
                return RedirectToAction(nameof(Index));
            }

            ModelState.AddModelError("", "Khalad ayaa dhacay.");
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var success = await _vehicleService.DeleteVehicleAsync(id);
                TempData[success ? "SuccessMessage" : "ErrorMessage"] =
                    success ? "Vehicle-ka waa la tirtiray!" : "Khalad ayaa dhacay.";
            }
            catch (Microsoft.EntityFrameworkCore.DbUpdateException)
            {
                TempData["ErrorMessage"] = "Vehicle-kan lama tirtiri karo — shipments/drivers ayaa weli ku xiran.";
            }

            return RedirectToAction(nameof(Index));
        }
    }
}