using Microsoft.EntityFrameworkCore;
using OCMS2.Data;
using OCMS2.Interfaces;
using OCMS2.Models;
using OCMS2.ViewModels;

namespace OCMS2.Services
{
    public class DashboardService : IDashboardService
    {
        private readonly ApplicationDbContext _context;

        public DashboardService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<DashboardViewModel> GetDashboardDataAsync()
        {
            var model = new DashboardViewModel();

            // KPI Cards
            model.TotalCustomers = await _context.Customers.CountAsync(c => !c.IsDeleted);
            model.TotalShipments = await _context.Shipments.CountAsync();
            model.PendingShipments = await _context.Shipments.CountAsync(s => s.Status == ShipmentStatus.Pending);
            model.DeliveredShipments = await _context.Shipments.CountAsync(s => s.Status == ShipmentStatus.Delivered);
            model.CancelledShipments = await _context.Shipments.CountAsync(s => s.Status == ShipmentStatus.Cancelled);
            model.TotalRevenue = await _context.Payments
                .Where(p => p.Status == PaymentStatus.Paid)
                .SumAsync(p => p.Amount);
            model.PendingDeliveries = await _context.Deliveries
                .CountAsync(d => d.Status != DeliveryStatus.Delivered);

            // Chart: Shipment Status Breakdown
            model.ShipmentStatusBreakdown = await _context.Shipments
                .GroupBy(s => s.Status)
                .Select(g => new { Status = g.Key.ToString(), Count = g.Count() })
                .ToDictionaryAsync(x => x.Status, x => x.Count);

            // Chart: Monthly Shipments (6 bilood ugu dambeeyay)
            var sixMonthsAgo = DateTime.Now.AddMonths(-5);
            var monthlyShipmentsRaw = await _context.Shipments
                .Where(s => s.CreatedAt >= sixMonthsAgo)
                .ToListAsync(); // ku soo qaad memory-ga (GroupBy taariikh EF Core kuma shaqeyn karto SQL translation-ka)

            model.MonthlyShipments = monthlyShipmentsRaw
                .GroupBy(s => s.CreatedAt.ToString("MMM yyyy"))
                .OrderBy(g => DateTime.ParseExact(g.Key, "MMM yyyy", null))
                .ToDictionary(g => g.Key, g => g.Count());

            // Chart: Monthly Revenue (6 bilood ugu dambeeyay)
            var monthlyPaymentsRaw = await _context.Payments
                .Where(p => p.Status == PaymentStatus.Paid && p.PaidAt >= sixMonthsAgo)
                .ToListAsync();

            model.MonthlyRevenue = monthlyPaymentsRaw
                .GroupBy(p => p.PaidAt!.Value.ToString("MMM yyyy"))
                .OrderBy(g => DateTime.ParseExact(g.Key, "MMM yyyy", null))
                .ToDictionary(g => g.Key, g => g.Sum(p => p.Amount));

            // Widgets
            model.LatestShipments = await _context.Shipments
                .Include(s => s.Customer)
                .OrderByDescending(s => s.CreatedAt)
                .Take(5)
                .ToListAsync();

            model.LatestPayments = await _context.Payments
                .Include(p => p.Shipment)
                .OrderByDescending(p => p.CreatedAt)
                .Take(5)
                .ToListAsync();

            return model;
        }
    }
}