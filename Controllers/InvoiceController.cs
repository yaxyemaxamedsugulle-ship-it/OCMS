using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using OCMS2.Data;
using OCMS2.Interfaces;
using OCMS2.Models;
using OCMS2.ViewModels;

namespace OCMS2.Controllers
{
    [Authorize(Roles = "Admin,Manager,Cashier")]
    public class InvoiceController : Controller
    {
        private readonly IInvoiceService _invoiceService;
        private readonly ApplicationDbContext _context;

        public InvoiceController(IInvoiceService invoiceService, ApplicationDbContext context)
        {
            _invoiceService = invoiceService;
            _context = context;
        }

        private async Task PopulateDropdowns(int? paymentId = null)
        {
            // Kaliya payments-ka aan weli lahayn invoice
            var usedPaymentIds = await _context.Invoices.Select(i => i.PaymentId).ToListAsync();
            var availablePayments = await _context.Payments
                .Include(p => p.Shipment)
                .Where(p => !usedPaymentIds.Contains(p.PaymentId) || p.PaymentId == paymentId)
                .ToListAsync();

            ViewBag.Payments = new SelectList(
                availablePayments.Select(p => new { p.PaymentId, Display = $"{p.Shipment?.TrackingNumber} - ${p.Amount:N2}" }),
                "PaymentId", "Display", paymentId);
        }

        public async Task<IActionResult> Index()
        {
            var invoices = await _invoiceService.GetAllInvoicesAsync();
            return View(invoices);
        }

        public async Task<IActionResult> Details(int id)
        {
            var invoice = await _invoiceService.GetInvoiceByIdAsync(id);
            if (invoice == null) return NotFound();
            return View(invoice);
        }

        public async Task<IActionResult> Create()
        {
            await PopulateDropdowns();
            var model = new InvoiceViewModel
            {
                InvoiceNumber = await _invoiceService.GenerateInvoiceNumberAsync()
            };
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(InvoiceViewModel model)
        {
            if (!ModelState.IsValid)
            {
                await PopulateDropdowns(model.PaymentId);
                return View(model);
            }

            var invoice = new Invoice
            {
                PaymentId = model.PaymentId,
                InvoiceNumber = model.InvoiceNumber,
                IssuedDate = model.IssuedDate
            };

            try
            {
                var success = await _invoiceService.CreateInvoiceAsync(invoice);

                if (success)
                {
                    TempData["SuccessMessage"] = $"Invoice si guul leh ayaa loo abuuray! Number: {invoice.InvoiceNumber}";
                    return RedirectToAction(nameof(Index));
                }
            }
            catch (DbUpdateException)
            {
                ModelState.AddModelError("", "Payment-kan horeba invoice buu leeyahay.");
            }

            await PopulateDropdowns(model.PaymentId);
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var success = await _invoiceService.DeleteInvoiceAsync(id);
            TempData[success ? "SuccessMessage" : "ErrorMessage"] =
                success ? "Invoice-ka waa la tirtiray!" : "Khalad ayaa dhacay.";

            return RedirectToAction(nameof(Index));
        }
    }
}