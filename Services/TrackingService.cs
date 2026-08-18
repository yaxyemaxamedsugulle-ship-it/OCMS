using Microsoft.EntityFrameworkCore;
using OCMS2.Data;
using OCMS2.Interfaces;
using OCMS2.Models;

namespace OCMS2.Services
{
    public class TrackingService : ITrackingService
    {
        private readonly ApplicationDbContext _context;

        public TrackingService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<TrackingHistory>> GetHistoryByShipmentIdAsync(int shipmentId)
        {
            return await _context.TrackingHistories
                .Where(t => t.ShipmentId == shipmentId)
                .OrderByDescending(t => t.Timestamp)
                .ToListAsync();
        }

        public async Task<TrackingHistory?> GetLatestStatusAsync(int shipmentId)
        {
            return await _context.TrackingHistories
                .Where(t => t.ShipmentId == shipmentId)
                .OrderByDescending(t => t.Timestamp)
                .FirstOrDefaultAsync();
        }

        public async Task<bool> AddTrackingUpdateAsync(TrackingHistory tracking)
        {
            _context.TrackingHistories.Add(tracking);

            // Sidoo kale cusboonaysii Shipment.Status si dashboard/list-yada ay u muujiyaan xaaladda ugu dambeysay
            var shipment = await _context.Shipments.FindAsync(tracking.ShipmentId);
            if (shipment != null)
            {
                shipment.Status = tracking.Status;
            }

            var result = await _context.SaveChangesAsync();
            return result > 0;
        }

        public async Task<Shipment?> GetShipmentByTrackingNumberAsync(string trackingNumber)
        {
            return await _context.Shipments
                .Include(s => s.TrackingHistories.OrderByDescending(t => t.Timestamp))
                .FirstOrDefaultAsync(s => s.TrackingNumber == trackingNumber);
        }
    }
}