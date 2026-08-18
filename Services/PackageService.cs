using Microsoft.EntityFrameworkCore;
using OCMS2.Data;
using OCMS2.Interfaces;
using OCMS2.Models;

namespace OCMS2.Services
{
    public class PackageService : IPackageService
    {
        private readonly ApplicationDbContext _context;

        public PackageService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<Package>> GetAllPackagesAsync()
        {
            return await _context.Packages
                .Include(p => p.Shipment)
                .OrderByDescending(p => p.CreatedAt)
                .ToListAsync();
        }

        public async Task<Package?> GetPackageByIdAsync(int id)
        {
            return await _context.Packages
                .Include(p => p.Shipment)
                .FirstOrDefaultAsync(p => p.PackageId == id);
        }

        public async Task<List<Package>> GetPackagesByShipmentIdAsync(int shipmentId)
        {
            return await _context.Packages
                .Where(p => p.ShipmentId == shipmentId)
                .ToListAsync();
        }

        public async Task<bool> CreatePackageAsync(Package package)
        {
            package.Barcode = await GenerateBarcodeAsync();
            _context.Packages.Add(package);
            return await _context.SaveChangesAsync() > 0;
        }

        public async Task<bool> UpdatePackageAsync(Package package)
        {
            var existing = await _context.Packages.FindAsync(package.PackageId);
            if (existing == null) return false;

            existing.ShipmentId = package.ShipmentId;
            existing.Description = package.Description;
            existing.Weight = package.Weight;
            existing.Length = package.Length;
            existing.Width = package.Width;
            existing.Height = package.Height;

            return await _context.SaveChangesAsync() > 0;
        }

        public async Task<bool> DeletePackageAsync(int id)
        {
            var package = await _context.Packages.FindAsync(id);
            if (package == null) return false;

            _context.Packages.Remove(package);
            return await _context.SaveChangesAsync() > 0;
        }

        public async Task<string> GenerateBarcodeAsync()
        {
            int count = await _context.Packages.CountAsync();
            int nextNumber = count + 1;
            return $"PKG{DateTime.Now:yyyyMMdd}{nextNumber:D4}";
        }
    }
}