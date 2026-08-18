using OCMS2.Models;

namespace OCMS2.Interfaces
{
    public interface IPackageService
    {
        Task<List<Package>> GetAllPackagesAsync();
        Task<Package?> GetPackageByIdAsync(int id);
        Task<List<Package>> GetPackagesByShipmentIdAsync(int shipmentId);
        Task<bool> CreatePackageAsync(Package package);
        Task<bool> UpdatePackageAsync(Package package);
        Task<bool> DeletePackageAsync(int id);
        Task<string> GenerateBarcodeAsync();
    }
}