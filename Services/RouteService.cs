using Microsoft.EntityFrameworkCore;
using OCMS2.Data;
using OCMS2.Interfaces;
using OCMS2.Models;
using Route = OCMS2.Models.Route;

namespace OCMS2.Services
{
    public class RouteService : IRouteService
    {
        private readonly ApplicationDbContext _context;

        public RouteService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List< Route>> GetAllRoutesAsync()
        {
            return await _context.Routes.OrderBy(r => r.Origin).ToListAsync();
        }

        public async Task<Route?> GetRouteByIdAsync(int id)
        {
            return await _context.Routes.FirstOrDefaultAsync(r => r.RouteId == id);
        }

        public async Task<bool> CreateRouteAsync(Route route)
        {
            _context.Routes.Add(route);
            return await _context.SaveChangesAsync() > 0;
        }

        public async Task<bool> UpdateRouteAsync(Route route)
        {
            _context.Routes.Update(route);
            return await _context.SaveChangesAsync() > 0;
        }

        public async Task<bool> DeleteRouteAsync(int id)
        {
            var route = await _context.Routes.FindAsync(id);
            if (route == null) return false;

            _context.Routes.Remove(route);
            return await _context.SaveChangesAsync() > 0;
        }
    }
}