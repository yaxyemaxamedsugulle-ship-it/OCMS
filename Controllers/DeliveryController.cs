using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using OCMS2.Interfaces;
using OCMS2.Models;
using OCMS2.ViewModels;

namespace OCMS2.Controllers
{
    [Authorize(Roles = "Admin,Driver")]
    public class DeliveryController : Controller
    {
        private readonly IDeliveryService _deliveryService;
        private readonly IShipmentService _shipmentService;
        private readonly IDriverService _driverService;
        private readonly IVehicleService _vehicleService;
        private readonly IRouteService _routeService;

        public DeliveryController(
            IDeliveryService deliveryService,
            IShipmentService shipmentService,
            IDriverService driverService,
            IVehicleService vehicleService,
            IRouteService routeService)
        {
            _deliveryService = deliveryService;
            _shipmentService = shipmentService;
            _driverService = driverService;
            _vehicleService = vehicleService;
            _routeService = routeService;
        }

        private async Task PopulateDropdowns(int? shipmentId = null, int? driverId = null, int? vehicleId = null, int? routeId = null)
        {
            var shipments = await _shipmentService.GetAllShipmentsAsync();
            var drivers = await _driverService.GetAllDriversAsync();
            var vehicles = await _vehicleService.GetAllVehiclesAsync();
            var routes = await _routeService.GetAllRoutesAsync();

            ViewBag.Shipments = new SelectList(shipments, "ShipmentId", "TrackingNumber", shipmentId);
            ViewBag.Drivers = new SelectList(drivers, "DriverId", "FullName", driverId);
            ViewBag.Vehicles = new SelectList(vehicles, "VehicleId", "PlateNumber", vehicleId);
            ViewBag.Routes = new SelectList(routes, "RouteId", "Origin", routeId);
        }

        public async Task<IActionResult> Index()
        {
            var deliveries = await _deliveryService.GetAllDeliveriesAsync();
            return View(deliveries);
        }

        public async Task<IActionResult> Details(int id)
        {
            var delivery = await _deliveryService.GetDeliveryByIdAsync(id);
            if (delivery == null) return NotFound();
            return View(delivery);
        }

        public async Task<IActionResult> Create()
        {
            await PopulateDropdowns();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(DeliveryViewModel model)
        {
            if (!ModelState.IsValid)
            {
                await PopulateDropdowns(model.ShipmentId, model.DriverId, model.VehicleId, model.RouteId);
                return View(model);
            }

            var delivery = new Delivery
            {
                ShipmentId = model.ShipmentId,
                DriverId = model.DriverId,
                VehicleId = model.VehicleId,
                RouteId = model.RouteId,
                ScheduledDate = model.ScheduledDate,
                DeliveredDate = model.DeliveredDate,
                ReceiverName = model.ReceiverName,
                OTP = model.OTP,
                SignatureConfirmed = model.SignatureConfirmed,
                DeliveryNotes = model.DeliveryNotes,
                Status = model.Status
            };

            var success = await _deliveryService.CreateDeliveryAsync(delivery);

            if (success)
            {
                TempData["SuccessMessage"] = "Delivery-ga si guul leh ayaa loo abuuray!";
                return RedirectToAction(nameof(Index));
            }

            ModelState.AddModelError("", "Khalad ayaa dhacay.");
            await PopulateDropdowns(model.ShipmentId, model.DriverId, model.VehicleId, model.RouteId);
            return View(model);
        }

        public async Task<IActionResult> Edit(int id)
        {
            var delivery = await _deliveryService.GetDeliveryByIdAsync(id);
            if (delivery == null) return NotFound();

            var model = new DeliveryViewModel
            {
                DeliveryId = delivery.DeliveryId,
                ShipmentId = delivery.ShipmentId,
                DriverId = delivery.DriverId,
                VehicleId = delivery.VehicleId,
                RouteId = delivery.RouteId,
                ScheduledDate = delivery.ScheduledDate,
                DeliveredDate = delivery.DeliveredDate,
                ReceiverName = delivery.ReceiverName,
                OTP = delivery.OTP,
                SignatureConfirmed = delivery.SignatureConfirmed,
                DeliveryNotes = delivery.DeliveryNotes,
                Status = delivery.Status
            };

            await PopulateDropdowns(delivery.ShipmentId, delivery.DriverId, delivery.VehicleId, delivery.RouteId);
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, DeliveryViewModel model)
        {
            if (id != model.DeliveryId) return BadRequest();

            if (!ModelState.IsValid)
            {
                await PopulateDropdowns(model.ShipmentId, model.DriverId, model.VehicleId, model.RouteId);
                return View(model);
            }

            var delivery = new Delivery
            {
                DeliveryId = model.DeliveryId,
                ShipmentId = model.ShipmentId,
                DriverId = model.DriverId,
                VehicleId = model.VehicleId,
                RouteId = model.RouteId,
                ScheduledDate = model.ScheduledDate,
                DeliveredDate = model.DeliveredDate,
                ReceiverName = model.ReceiverName,
                OTP = model.OTP,
                SignatureConfirmed = model.SignatureConfirmed,
                DeliveryNotes = model.DeliveryNotes,
                Status = model.Status
            };

            var success = await _deliveryService.UpdateDeliveryAsync(delivery);

            if (success)
            {
                TempData["SuccessMessage"] = "Delivery-ga si guul leh ayaa loo cusboonaysiiyay!";
                return RedirectToAction(nameof(Index));
            }

            ModelState.AddModelError("", "Khalad ayaa dhacay.");
            await PopulateDropdowns(model.ShipmentId, model.DriverId, model.VehicleId, model.RouteId);
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var success = await _deliveryService.DeleteDeliveryAsync(id);
            TempData[success ? "SuccessMessage" : "ErrorMessage"] =
                success ? "Delivery-ga waa la tirtiray!" : "Khalad ayaa dhacay.";

            return RedirectToAction(nameof(Index));
        }
    }
}