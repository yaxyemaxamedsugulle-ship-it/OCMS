using Microsoft.EntityFrameworkCore;
using OCMS2.Data;
using OCMS2.Interfaces;
using OCMS2.Models;

namespace OCMS2.Services
{
    public class ShipmentService : IShipmentService
    {
        private readonly ApplicationDbContext _context;

        public ShipmentService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<Shipment>> GetAllShipmentsAsync()
        {
            return await _context.Shipments
                .Include(s => s.Customer)
                .Include(s => s.Category)
                .Where(s => s.IsActive)
                .OrderByDescending(s => s.CreatedAt)
                .ToListAsync();
        }

        public async Task<Shipment?> GetShipmentByIdAsync(int id)
        {
            return await _context.Shipments
                .Include(s => s.Customer)
                .Include(s => s.Category)
                .FirstOrDefaultAsync(s => s.ShipmentId == id);
        }

        public async Task<bool> CreateShipmentAsync(Shipment shipment)
        {
            shipment.TrackingNumber = await GenerateTrackingNumberAsync();
            _context.Shipments.Add(shipment);
            return await _context.SaveChangesAsync() > 0;
        }

        public async Task<bool> UpdateShipmentAsync(Shipment shipment)
        {
            var existing = await _context.Shipments.FindAsync(shipment.ShipmentId);
            if (existing == null) return false;

            existing.CustomerId = shipment.CustomerId;
            existing.CategoryId = shipment.CategoryId;
            existing.Origin = shipment.Origin;
            existing.Destination = shipment.Destination;
            existing.Weight = shipment.Weight;
            existing.Status = shipment.Status;
            existing.EstimatedDeliveryDate = shipment.EstimatedDeliveryDate;

            return await _context.SaveChangesAsync() > 0;
        }

        public async Task<bool> DeleteShipmentAsync(int id)
        {
            var shipment = await _context.Shipments.FindAsync(id);
            if (shipment == null) return false;

            shipment.IsActive = false; // soft delete
            return await _context.SaveChangesAsync() > 0;
        }

        public async Task<string> GenerateTrackingNumberAsync()
        {
            int count = await _context.Shipments.CountAsync();
            int nextNumber = count + 1;
            return $"OCMS-{DateTime.Now.Year}-{nextNumber:D5}";
        }

    }

}