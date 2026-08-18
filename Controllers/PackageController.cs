using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OCMS2.Interfaces;
using OCMS2.Models;
using OCMS2.ViewModels;

namespace OCMS2.Controllers
{
    [Authorize(Roles = "Admin,Manager,CargoOfficer,WarehouseOfficer")]
    public class PackageController : Controller
    {
        private readonly IPackageService _packageService;
        private readonly IShipmentService _shipmentService;

        public PackageController(
            IPackageService packageService,
            IShipmentService shipmentService)
        {
            _packageService = packageService;
            _shipmentService = shipmentService;
        }

        // GET: /Package
        public async Task<IActionResult> Index()
        {
            var packages = await _packageService.GetAllPackagesAsync();
            return View(packages);
        }

        // GET: /Package/Details/5
        public async Task<IActionResult> Details(int id)
        {
            var package = await _packageService.GetPackageByIdAsync(id);
            if (package == null) return NotFound();
            return View(package);
        }

        // GET: /Package/Create
        public async Task<IActionResult> Create()
        {
            var model = new PackageViewModel
            {
                ShipmentList = await _shipmentService.GetAllShipmentsAsync()
            };
            return View(model);
        }

        // POST: /Package/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(PackageViewModel model)
        {
            if (!ModelState.IsValid)
            {
                model.ShipmentList = await _shipmentService.GetAllShipmentsAsync();
                return View(model);
            }

            var package = new Package
            {
                ShipmentId = model.ShipmentId,
                Description = model.Description,
                Weight = model.Weight,
                Length = model.Length,
                Width = model.Width,
                Height = model.Height
            };

            var success = await _packageService.CreatePackageAsync(package);

            if (success)
            {
                TempData["SuccessMessage"] = $"Package-ka si guul leh ayaa loo abuuray! Barcode: {package.Barcode}";
                return RedirectToAction(nameof(Index));
            }

            ModelState.AddModelError("", "Khalad ayaa dhacay marka la abuurayay package-ka.");
            model.ShipmentList = await _shipmentService.GetAllShipmentsAsync();
            return View(model);
        }

        // GET: /Package/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            var package = await _packageService.GetPackageByIdAsync(id);
            if (package == null) return NotFound();

            var model = new PackageViewModel
            {
                PackageId = package.PackageId,
                ShipmentId = package.ShipmentId,
                Description = package.Description,
                Weight = package.Weight,
                Length = package.Length,
                Width = package.Width,
                Height = package.Height,
                Barcode = package.Barcode,
                ShipmentList = await _shipmentService.GetAllShipmentsAsync()
            };

            return View(model);
        }

        // POST: /Package/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, PackageViewModel model)
        {
            if (id != model.PackageId) return BadRequest();

            if (!ModelState.IsValid)
            {
                model.ShipmentList = await _shipmentService.GetAllShipmentsAsync();
                return View(model);
            }

            var package = new Package
            {
                PackageId = model.PackageId,
                ShipmentId = model.ShipmentId,
                Description = model.Description,
                Weight = model.Weight,
                Length = model.Length,
                Width = model.Width,
                Height = model.Height
            };

            var success = await _packageService.UpdatePackageAsync(package);

            if (success)
            {
                TempData["SuccessMessage"] = "Package-ka si guul leh ayaa loo cusboonaysiiyay!";
                return RedirectToAction(nameof(Index));
            }

            ModelState.AddModelError("", "Khalad ayaa dhacay marka la cusboonaysiinayay package-ka.");
            model.ShipmentList = await _shipmentService.GetAllShipmentsAsync();
            return View(model);
        }

        // POST: /Package/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var success = await _packageService.DeletePackageAsync(id);

            TempData[success ? "SuccessMessage" : "ErrorMessage"] =
                success ? "Package-ka waa la tirtiray!" : "Khalad ayaa dhacay.";

            return RedirectToAction(nameof(Index));
        }
    }
}