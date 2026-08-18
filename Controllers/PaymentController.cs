using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using OCMS2.Interfaces;
using OCMS2.Models;
using OCMS2.ViewModels;

namespace OCMS2.Controllers
{
    [Authorize(Roles = "Admin,Manager,Cashier")]
    public class PaymentController : Controller
    {
        private readonly IPaymentService _paymentService;
        private readonly IShipmentService _shipmentService;

        public PaymentController(IPaymentService paymentService, IShipmentService shipmentService)
        {
            _paymentService = paymentService;
            _shipmentService = shipmentService;
        }

        private async Task PopulateDropdowns(int? shipmentId = null)
        {
            var shipments = await _shipmentService.GetAllShipmentsAsync();
            ViewBag.Shipments = new SelectList(shipments, "ShipmentId", "TrackingNumber", shipmentId);
        }

        public async Task<IActionResult> Index()
        {
            var payments = await _paymentService.GetAllPaymentsAsync();
            return View(payments);
        }

        public async Task<IActionResult> Details(int id)
        {
            var payment = await _paymentService.GetPaymentByIdAsync(id);
            if (payment == null) return NotFound();
            return View(payment);
        }

        public async Task<IActionResult> Create()
        {
            await PopulateDropdowns();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(PaymentViewModel model)
        {
            if (!ModelState.IsValid)
            {
                await PopulateDropdowns(model.ShipmentId);
                return View(model);
            }

            var payment = new Payment
            {
                ShipmentId = model.ShipmentId,
                Amount = model.Amount,
                Method = model.Method,
                Status = model.Status,
                PaidAt = model.PaidAt
            };

            var success = await _paymentService.CreatePaymentAsync(payment);

            if (success)
            {
                TempData["SuccessMessage"] = "Payment-ka si guul leh ayaa loo abuuray!";
                return RedirectToAction(nameof(Index));
            }

            ModelState.AddModelError("", "Khalad ayaa dhacay.");
            await PopulateDropdowns(model.ShipmentId);
            return View(model);
        }

        public async Task<IActionResult> Edit(int id)
        {
            var payment = await _paymentService.GetPaymentByIdAsync(id);
            if (payment == null) return NotFound();

            var model = new PaymentViewModel
            {
                PaymentId = payment.PaymentId,
                ShipmentId = payment.ShipmentId,
                Amount = payment.Amount,
                Method = payment.Method,
                Status = payment.Status,
                PaidAt = payment.PaidAt
            };

            await PopulateDropdowns(payment.ShipmentId);
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, PaymentViewModel model)
        {
            if (id != model.PaymentId) return BadRequest();

            if (!ModelState.IsValid)
            {
                await PopulateDropdowns(model.ShipmentId);
                return View(model);
            }

            var payment = new Payment
            {
                PaymentId = model.PaymentId,
                ShipmentId = model.ShipmentId,
                Amount = model.Amount,
                Method = model.Method,
                Status = model.Status,
                PaidAt = model.PaidAt
            };

            var success = await _paymentService.UpdatePaymentAsync(payment);

            if (success)
            {
                TempData["SuccessMessage"] = "Payment-ka si guul leh ayaa loo cusboonaysiiyay!";
                return RedirectToAction(nameof(Index));
            }

            ModelState.AddModelError("", "Khalad ayaa dhacay.");
            await PopulateDropdowns(model.ShipmentId);
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var success = await _paymentService.DeletePaymentAsync(id);
            TempData[success ? "SuccessMessage" : "ErrorMessage"] =
                success ? "Payment-ka waa la tirtiray!" : "Khalad ayaa dhacay.";

            return RedirectToAction(nameof(Index));
        }
    }
}