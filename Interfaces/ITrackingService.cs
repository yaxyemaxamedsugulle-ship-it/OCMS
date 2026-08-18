using OCMS2.Models;

namespace OCMS2.Interfaces
{
    public interface ITrackingService
    {
        Task<List<TrackingHistory>> GetHistoryByShipmentIdAsync(int shipmentId);
        Task<TrackingHistory?> GetLatestStatusAsync(int shipmentId);
        Task<bool> AddTrackingUpdateAsync(TrackingHistory tracking);
        Task<Shipment?> GetShipmentByTrackingNumberAsync(string trackingNumber); // public search
    }
}