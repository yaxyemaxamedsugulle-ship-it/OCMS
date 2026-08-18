using Microsoft.EntityFrameworkCore;
using OCMS2.Data;
using OCMS2.Interfaces;
using OCMS2.Models;

namespace OCMS2.Services
{
    public class DeliveryService : IDeliveryService
    {
        private readonly ApplicationDbContext _context;

        public DeliveryService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<Delivery>> GetAllDeliveriesAsync()
        {
            return await _context.Deliveries
                .Include(d => d.Shipment)
                .Include(d => d.Driver)
                .Include(d => d.Vehicle)
                .Include(d => d.Route)
                .OrderByDescending(d => d.ScheduledDate)
                .ToListAsync();
        }

        public async Task<Delivery?> GetDeliveryByIdAsync(int id)
        {
            return await _context.Deliveries
                .Include(d => d.Shipment)
                .Include(d => d.Driver)
                .Include(d => d.Vehicle)
                .Include(d => d.Route)
                .FirstOrDefaultAsync(d => d.DeliveryId == id);
        }

        public async Task<bool> CreateDeliveryAsync(Delivery delivery)
        {
            _context.Deliveries.Add(delivery);

            // Sidoo kale cusboonaysii Shipment.Status
            var shipment = await _context.Shipments.FindAsync(delivery.ShipmentId);
            if (shipment != null && delivery.Status == DeliveryStatus.Delivered)
            {
                shipment.Status = ShipmentStatus.Delivered;
            }

            return await _context.SaveChangesAsync() > 0;
        }

        public async Task<bool> UpdateDeliveryAsync(Delivery delivery)
        {
            _context.Deliveries.Update(delivery);

            var shipment = await _context.Shipments.FindAsync(delivery.ShipmentId);
            if (shipment != null && delivery.Status == DeliveryStatus.Delivered)
            {
                shipment.Status = ShipmentStatus.Delivered;
            }

            return await _context.SaveChangesAsync() > 0;
        }

        public async Task<bool> DeleteDeliveryAsync(int id)
        {
            var delivery = await _context.Deliveries.FindAsync(id);
            if (delivery == null) return false;

            _context.Deliveries.Remove(delivery);
            return await _context.SaveChangesAsync() > 0;
        }
    }
}