using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OCMS2.Interfaces;
using OCMS2.Models;
using OCMS2.ViewModels;

namespace OCMS2.Controllers
{
    public class TrackingController : Controller
    {
        private readonly ITrackingService _trackingService;
        private readonly IShipmentService _shipmentService;

        public TrackingController(
            ITrackingService trackingService,
            IShipmentService shipmentService)
        {
            _trackingService = trackingService;
            _shipmentService = shipmentService;
        }

        // GET: /Tracking  → Public search page (login la'aan)
        [AllowAnonymous]
        public IActionResult Index()
        {
            return View();
        }

        // POST: /Tracking/Search  → Public search action
        [AllowAnonymous]
        [HttpGet]
        public async Task<IActionResult> Search(string trackingNumber)
        {
            if (string.IsNullOrWhiteSpace(trackingNumber))
            {
                ViewBag.ErrorMessage = "Fadlan geli Tracking Number.";
                return View("Index");
            }

            var shipment = await _trackingService.GetShipmentByTrackingNumberAsync(trackingNumber);

            if (shipment == null)
            {
                ViewBag.ErrorMessage = $"Lama helin shipment leh Tracking Number: {trackingNumber}";
                return View("Index");
            }

            return View("Result", shipment);
        }

        // GET: /Tracking/History/5  → Internal — dhammaan taariikhda hal Shipment (Officer/Admin)
        [Authorize(Roles = "Admin,Manager,CargoOfficer,WarehouseOfficer")]
        public async Task<IActionResult> History(int id)
        {
            var shipment = await _shipmentService.GetShipmentByIdAsync(id);
            if (shipment == null) return NotFound();

            var history = await _trackingService.GetHistoryByShipmentIdAsync(id);

            ViewBag.Shipment = shipment;
            return View(history);
        }

        // GET: /Tracking/AddUpdate/5  → Form-ka Officer-ku isticmaalo
        [Authorize(Roles = "Admin,Manager,CargoOfficer,WarehouseOfficer")]
        public async Task<IActionResult> AddUpdate(int id)
        {
            var shipment = await _shipmentService.GetShipmentByIdAsync(id);
            if (shipment == null) return NotFound();

            var model = new TrackingHistoryViewModel
            {
                ShipmentId = id
            };

            ViewBag.Shipment = shipment;
            return View(model);
        }

        // POST: /Tracking/AddUpdate/5
        [HttpPost]
        [Authorize(Roles = "Admin,Manager,CargoOfficer,WarehouseOfficer")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddUpdate(int id, TrackingHistoryViewModel model)
        {
            if (id != model.ShipmentId) return BadRequest();

            if (!ModelState.IsValid)
            {
                var shipment = await _shipmentService.GetShipmentByIdAsync(id);
                ViewBag.Shipment = shipment;
                return View(model);
            }

            var tracking = new TrackingHistory
            {
                ShipmentId = model.ShipmentId,
                Status = model.Status,
                Location = model.Location,
                Remarks = model.Remarks,
                UpdatedBy = User.Identity?.Name ?? "System"
            };

            var success = await _trackingService.AddTrackingUpdateAsync(tracking);

            if (success)
            {
                TempData["SuccessMessage"] = "Tracking update-kii si guul leh ayaa loo diiwaan geliyay!";
                return RedirectToAction(nameof(History), new { id = model.ShipmentId });
            }

            ModelState.AddModelError("", "Khalad ayaa dhacay.");
            var s = await _shipmentService.GetShipmentByIdAsync(id);
            ViewBag.Shipment = s;
            return View(model);
        }
    }
}