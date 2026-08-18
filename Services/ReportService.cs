using Microsoft.EntityFrameworkCore;
using OCMS2.Data;
using OCMS2.Interfaces;
using OCMS2.Models;
using OCMS2.ViewModels;

namespace OCMS2.Services
{
    public class ReportService : IReportService
    {
        private readonly ApplicationDbContext _context;

        public ReportService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<Customer>> GetCustomerReportAsync(DateTime? from, DateTime? to)
        {
            var query = _context.Customers.Where(c => !c.IsDeleted);

            if (from.HasValue) query = query.Where(c => c.CreatedAt >= from.Value);
            if (to.HasValue) query = query.Where(c => c.CreatedAt <= to.Value);

            return await query.OrderByDescending(c => c.CreatedAt).ToListAsync();
        }

        public async Task<List<Shipment>> GetShipmentReportAsync(DateTime? from, DateTime? to, string? status)
        {
            var query = _context.Shipments
                .Include(s => s.Customer)
                .AsQueryable();

            if (from.HasValue) query = query.Where(s => s.CreatedAt >= from.Value);
            if (to.HasValue) query = query.Where(s => s.CreatedAt <= to.Value);
            if (!string.IsNullOrEmpty(status) && Enum.TryParse<ShipmentStatus>(status, out var statusEnum))
                query = query.Where(s => s.Status == statusEnum);

            return await query.OrderByDescending(s => s.CreatedAt).ToListAsync();
        }

        public async Task<List<RevenueReportRow>> GetRevenueReportAsync(DateTime? from, DateTime? to)
        {
            var query = _context.Payments.AsQueryable();

            if (from.HasValue) query = query.Where(p => p.CreatedAt >= from.Value);
            if (to.HasValue) query = query.Where(p => p.CreatedAt <= to.Value);

            var raw = await query.ToListAsync();

            return raw
                .GroupBy(p => p.CreatedAt.ToString("MMM yyyy"))
                .Select(g => new RevenueReportRow
                {
                    Month = g.Key,
                    TotalShipments = g.Select(p => p.ShipmentId).Distinct().Count(),
                    TotalRevenue = g.Where(p => p.Status == PaymentStatus.Paid).Sum(p => p.Amount),
                    PaidCount = g.Count(p => p.Status == PaymentStatus.Paid),
                    PendingCount = g.Count(p => p.Status == PaymentStatus.Pending)
                })
                .OrderByDescending(r => DateTime.ParseExact(r.Month, "MMM yyyy", null))
                .ToList();
        }
    }
}