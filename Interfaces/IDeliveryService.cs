using OCMS2.Models;

namespace OCMS2.Interfaces
{
    public interface IDeliveryService
    {
        Task<List<Delivery>> GetAllDeliveriesAsync();
        Task<Delivery?> GetDeliveryByIdAsync(int id);
        Task<bool> CreateDeliveryAsync(Delivery delivery);
        Task<bool> UpdateDeliveryAsync(Delivery delivery);
        Task<bool> DeleteDeliveryAsync(int id);
    }
}