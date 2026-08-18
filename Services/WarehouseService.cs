using Microsoft.EntityFrameworkCore;
using OCMS2.Data;
using OCMS2.Interfaces;
using OCMS2.Models;

namespace OCMS2.Services
{
    public class WarehouseService : IWarehouseService
    {
        private readonly ApplicationDbContext _context;

        public WarehouseService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<Warehouse>> GetAllWarehousesAsync()
        {
            return await _context.Warehouses.OrderBy(w => w.Name).ToListAsync();
        }

        public async Task<Warehouse?> GetWarehouseByIdAsync(int id)
        {
            return await _context.Warehouses.FirstOrDefaultAsync(w => w.WarehouseId == id);
        }

        public async Task<bool> CreateWarehouseAsync(Warehouse warehouse)
        {
            _context.Warehouses.Add(warehouse);
            return await _context.SaveChangesAsync() > 0;
        }

        public async Task<bool> UpdateWarehouseAsync(Warehouse warehouse)
        {
            _context.Warehouses.Update(warehouse);
            return await _context.SaveChangesAsync() > 0;
        }

        public async Task<bool> DeleteWarehouseAsync(int id)
        {
            var warehouse = await _context.Warehouses.FindAsync(id);
            if (warehouse == null) return false;

            _context.Warehouses.Remove(warehouse);
            return await _context.SaveChangesAsync() > 0;
        }

        public async Task<int> GetPackageCountAsync(int warehouseId)
        {
            return await _context.Packages.CountAsync(p => p.WarehouseId == warehouseId);
        }
    }
}