using Microsoft.EntityFrameworkCore;
using OCMS2.Data;
using OCMS2.Interfaces;
using OCMS2.Models;

namespace OCMS2.Services
{
    public class InvoiceService : IInvoiceService
    {
        private readonly ApplicationDbContext _context;

        public InvoiceService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<Invoice>> GetAllInvoicesAsync()
        {
            return await _context.Invoices
                .Include(i => i.Payment)
                    .ThenInclude(p => p!.Shipment)
                .OrderByDescending(i => i.IssuedDate)
                .ToListAsync();
        }

        public async Task<Invoice?> GetInvoiceByIdAsync(int id)
        {
            return await _context.Invoices
                .Include(i => i.Payment)
                    .ThenInclude(p => p!.Shipment)
                .FirstOrDefaultAsync(i => i.InvoiceId == id);
        }

        public async Task<bool> CreateInvoiceAsync(Invoice invoice)
        {
            _context.Invoices.Add(invoice);
            return await _context.SaveChangesAsync() > 0;
        }

        public async Task<bool> DeleteInvoiceAsync(int id)
        {
            var invoice = await _context.Invoices.FindAsync(id);
            if (invoice == null) return false;

            _context.Invoices.Remove(invoice);
            return await _context.SaveChangesAsync() > 0;
        }

        public async Task<string> GenerateInvoiceNumberAsync()
        {
            var today = DateTime.Now;
            var prefix = $"INV{today:yyyyMMdd}";

            var countToday = await _context.Invoices
                .CountAsync(i => i.InvoiceNumber.StartsWith(prefix));

            return $"{prefix}{(countToday + 1):D4}";
        }
    }
}