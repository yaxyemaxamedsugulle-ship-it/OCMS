using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OCMS2.Interfaces;
using OCMS2.Models;
using OCMS2.ViewModels;

namespace OCMS2.Controllers
{
    [Authorize(Roles = "Admin,Manager,CargoOfficer")]
    public class ShipmentController : Controller
    {
        private readonly IShipmentService _shipmentService;
        private readonly ICustomerService _customerService;
        private readonly ICategoryService _categoryService;

        public ShipmentController(
            IShipmentService shipmentService,
            ICustomerService customerService,
            ICategoryService categoryService)
        {
            _shipmentService = shipmentService;
            _customerService = customerService;
            _categoryService = categoryService;
        }

        // GET: /Shipment
        public async Task<IActionResult> Index()
        {
            var shipments = await _shipmentService.GetAllShipmentsAsync();
            return View(shipments);
        }

        // GET: /Shipment/Details/5
        public async Task<IActionResult> Details(int id)
        {
            var shipment = await _shipmentService.GetShipmentByIdAsync(id);
            if (shipment == null) return NotFound();
            return View(shipment);
        }

        // GET: /Shipment/Create
        public async Task<IActionResult> Create()
        {
            var model = new ShipmentViewModel
            {
                CustomerList = await _customerService.GetAllCustomersAsync(),
                CategoryList = await _categoryService.GetAllCategoriesAsync()
            };
            return View(model);
        }

        // POST: /Shipment/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ShipmentViewModel model)
        {
            if (!ModelState.IsValid)
            {
                model.CustomerList = await _customerService.GetAllCustomersAsync();
                model.CategoryList = await _categoryService.GetAllCategoriesAsync();
                return View(model);
            }

            var shipment = new Shipment
            {
                CustomerId = model.CustomerId,
                CategoryId = model.CategoryId,
                Origin = model.Origin,
                Destination = model.Destination,
                Weight = model.Weight,
                Status = model.Status,
                EstimatedDeliveryDate = model.EstimatedDeliveryDate
            };

            var success = await _shipmentService.CreateShipmentAsync(shipment);

            if (success)
            {
                TempData["SuccessMessage"] = $"Shipment-ka si guul leh ayaa loo abuuray! Tracking: {shipment.TrackingNumber}";
                return RedirectToAction(nameof(Index));
            }

            ModelState.AddModelError("", "Khalad ayaa dhacay marka la abuurayay shipment-ka.");
            model.CustomerList = await _customerService.GetAllCustomersAsync();
            model.CategoryList = await _categoryService.GetAllCategoriesAsync();
            return View(model);
        }

        // GET: /Shipment/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            var shipment = await _shipmentService.GetShipmentByIdAsync(id);
            if (shipment == null) return NotFound();

            var model = new ShipmentViewModel
            {
                ShipmentId = shipment.ShipmentId,
                TrackingNumber = shipment.TrackingNumber,
                CustomerId = shipment.CustomerId,
                CategoryId = shipment.CategoryId,
                Origin = shipment.Origin,
                Destination = shipment.Destination,
                Weight = shipment.Weight,
                Status = shipment.Status,
                EstimatedDeliveryDate = shipment.EstimatedDeliveryDate,
                CustomerList = await _customerService.GetAllCustomersAsync(),
                CategoryList = await _categoryService.GetAllCategoriesAsync()
            };

            return View(model);
        }

        // POST: /Shipment/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, ShipmentViewModel model)
        {
            if (id != model.ShipmentId) return BadRequest();

            if (!ModelState.IsValid)
            {
                model.CustomerList = await _customerService.GetAllCustomersAsync();
                model.CategoryList = await _categoryService.GetAllCategoriesAsync();
                return View(model);
            }

            var shipment = new Shipment
            {
                ShipmentId = model.ShipmentId,
                CustomerId = model.CustomerId,
                CategoryId = model.CategoryId,
                Origin = model.Origin,
                Destination = model.Destination,
                Weight = model.Weight,
                Status = model.Status,
                EstimatedDeliveryDate = model.EstimatedDeliveryDate
            };

            var success = await _shipmentService.UpdateShipmentAsync(shipment);

            if (success)
            {
                TempData["SuccessMessage"] = "Shipment-ka si guul leh ayaa loo cusboonaysiiyay!";
                return RedirectToAction(nameof(Index));
            }

            ModelState.AddModelError("", "Khalad ayaa dhacay marka la cusboonaysiinayay shipment-ka.");
            model.CustomerList = await _customerService.GetAllCustomersAsync();
            model.CategoryList = await _categoryService.GetAllCategoriesAsync();
            return View(model);
        }

        // POST: /Shipment/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var success = await _shipmentService.DeleteShipmentAsync(id);

            TempData[success ? "SuccessMessage" : "ErrorMessage"] =
                success ? "Shipment-ka waa la tirtiray!" : "Khalad ayaa dhacay.";

            return RedirectToAction(nameof(Index));
        }
    }
}