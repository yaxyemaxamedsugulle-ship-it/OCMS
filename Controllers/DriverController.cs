using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using OCMS2.Interfaces;
using OCMS2.Models;
using OCMS2.ViewModels;

namespace OCMS2.Controllers
{
    [Authorize(Roles = "Admin")]
    public class DriverController : Controller
    {
        private readonly IDriverService _driverService;
        private readonly IVehicleService _vehicleService;

        public DriverController(IDriverService driverService, IVehicleService vehicleService)
        {
            _driverService = driverService;
            _vehicleService = vehicleService;
        }

        private async Task PopulateVehicleDropdown(int? selectedId = null)
        {
            var vehicles = await _vehicleService.GetAllVehiclesAsync();
            ViewBag.Vehicles = new SelectList(vehicles, "VehicleId", "PlateNumber", selectedId);
        }

        public async Task<IActionResult> Index()
        {
            var drivers = await _driverService.GetAllDriversAsync();
            return View(drivers);
        }

        public async Task<IActionResult> Details(int id)
        {
            var driver = await _driverService.GetDriverByIdAsync(id);
            if (driver == null) return NotFound();
            return View(driver);
        }

        public async Task<IActionResult> Create()
        {
            await PopulateVehicleDropdown();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(DriverViewModel model)
        {
            if (!ModelState.IsValid)
            {
                await PopulateVehicleDropdown(model.VehicleId);
                return View(model);
            }

            var driver = new Driver
            {
                FullName = model.FullName,
                PhoneNumber = model.PhoneNumber,
                LicenseNumber = model.LicenseNumber,
                LicenseExpiryDate = model.LicenseExpiryDate,
                Status = model.Status,
                VehicleId = model.VehicleId
            };

            var success = await _driverService.CreateDriverAsync(driver);

            if (success)
            {
                TempData["SuccessMessage"] = "Driver-ka si guul leh ayaa loo abuuray!";
                return RedirectToAction(nameof(Index));
            }

            ModelState.AddModelError("", "Khalad ayaa dhacay.");
            await PopulateVehicleDropdown(model.VehicleId);
            return View(model);
        }

        public async Task<IActionResult> Edit(int id)
        {
            var driver = await _driverService.GetDriverByIdAsync(id);
            if (driver == null) return NotFound();

            var model = new DriverViewModel
            {
                DriverId = driver.DriverId,
                FullName = driver.FullName,
                PhoneNumber = driver.PhoneNumber,
                LicenseNumber = driver.LicenseNumber,
                LicenseExpiryDate = driver.LicenseExpiryDate,
                Status = driver.Status,
                VehicleId = driver.VehicleId
            };

            await PopulateVehicleDropdown(driver.VehicleId);
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, DriverViewModel model)
        {
            if (id != model.DriverId) return BadRequest();

            if (!ModelState.IsValid)
            {
                await PopulateVehicleDropdown(model.VehicleId);
                return View(model);
            }

            var driver = new Driver
            {
                DriverId = model.DriverId,
                FullName = model.FullName,
                PhoneNumber = model.PhoneNumber,
                LicenseNumber = model.LicenseNumber,
                LicenseExpiryDate = model.LicenseExpiryDate,
                Status = model.Status,
                VehicleId = model.VehicleId
            };

            var success = await _driverService.UpdateDriverAsync(driver);

            if (success)
            {
                TempData["SuccessMessage"] = "Driver-ka si guul leh ayaa loo cusboonaysiiyay!";
                return RedirectToAction(nameof(Index));
            }

            ModelState.AddModelError("", "Khalad ayaa dhacay.");
            await PopulateVehicleDropdown(model.VehicleId);
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var success = await _driverService.DeleteDriverAsync(id);
                TempData[success ? "SuccessMessage" : "ErrorMessage"] =
                    success ? "Driver-ka waa la tirtiray!" : "Khalad ayaa dhacay.";
            }
            catch (Microsoft.EntityFrameworkCore.DbUpdateException)
            {
                TempData["ErrorMessage"] = "Driver-kan lama tirtiri karo — deliveries ayaa weli ku xiran.";
            }

            return RedirectToAction(nameof(Index));
        }
    }
}