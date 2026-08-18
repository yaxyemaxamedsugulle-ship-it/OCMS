using OCMS2.Models;

namespace OCMS2.Interfaces
{
    public interface IShipmentService
    {
        Task<List<Shipment>> GetAllShipmentsAsync();
        Task<Shipment?> GetShipmentByIdAsync(int id);
        Task<bool> CreateShipmentAsync(Shipment shipment);
        Task<bool> UpdateShipmentAsync(Shipment shipment);
        Task<bool> DeleteShipmentAsync(int id);
        Task<string> GenerateTrackingNumberAsync();
    }
}