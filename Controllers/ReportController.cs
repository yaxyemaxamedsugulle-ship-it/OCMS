using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OCMS2.Data;
using Microsoft.EntityFrameworkCore;
using OCMS2.Interfaces;

namespace OCMS2.Controllers
{
    [Authorize(Roles = "Admin,Manager")]
    public class ReportController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IReportService _reportService;

        public ReportController(ApplicationDbContext context, IReportService reportService)
        {
            _context = context;
            _reportService = reportService;
        }

        public async Task<IActionResult> Index()
        {
            ViewBag.TotalCustomers = await _context.Customers.CountAsync();
            ViewBag.TotalShipments = await _context.Shipments.CountAsync();
            ViewBag.PendingShipments = await _context.Shipments.CountAsync(s => s.Status == Models.ShipmentStatus.Pending);
            ViewBag.DeliveredShipments = await _context.Shipments.CountAsync(s => s.Status == Models.ShipmentStatus.Delivered);
            ViewBag.TotalVehicles = await _context.Vehicles.CountAsync();
            ViewBag.TotalDrivers = await _context.Drivers.CountAsync();
            ViewBag.TotalEmployees = await _context.Employees.CountAsync();
            return View();
        }

        // ⭐ CUSUB
        public async Task<IActionResult> Customers(DateTime? from, DateTime? to)
        {
            var data = await _reportService.GetCustomerReportAsync(from, to);
            ViewBag.From = from?.ToString("yyyy-MM-dd");
            ViewBag.To = to?.ToString("yyyy-MM-dd");
            return View(data);
        }

        // ⭐ CUSUB
        public async Task<IActionResult> Shipments(DateTime? from, DateTime? to, string? status)
        {
            var data = await _reportService.GetShipmentReportAsync(from, to, status);
            ViewBag.From = from?.ToString("yyyy-MM-dd");
            ViewBag.To = to?.ToString("yyyy-MM-dd");
            ViewBag.Status = status;
            return View(data);
        }

        // ⭐ CUSUB
        public async Task<IActionResult> Revenue(DateTime? from, DateTime? to)
        {
            var data = await _reportService.GetRevenueReportAsync(from, to);
            ViewBag.From = from?.ToString("yyyy-MM-dd");
            ViewBag.To = to?.ToString("yyyy-MM-dd");
            return View(data);
        }
    }
}