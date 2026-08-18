using Microsoft.EntityFrameworkCore;
using OCMS2.Data;
using OCMS2.Interfaces;
using OCMS2.Models;

namespace OCMS2.Services
{
    public class CustomerService : ICustomerService
    {
        private readonly ApplicationDbContext _context;

        public CustomerService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<Customer>> GetAllCustomersAsync()
        {
            return await _context.Customers
                .Where(c => !c.IsDeleted)
                .OrderByDescending(c => c.CreatedAt)
                .ToListAsync();
        }

        public async Task<Customer?> GetCustomerByIdAsync(int id)
        {
            return await _context.Customers
                .FirstOrDefaultAsync(c => c.CustomerId == id && !c.IsDeleted);
        }

        public async Task<bool> CreateCustomerAsync(Customer customer)
        {
            customer.CreatedAt = DateTime.UtcNow;
            customer.IsDeleted = false;
            _context.Customers.Add(customer);
            var result = await _context.SaveChangesAsync();
            return result > 0;
        }

        public async Task<bool> UpdateCustomerAsync(Customer customer)
        {
            _context.Customers.Update(customer);
            var result = await _context.SaveChangesAsync();
            return result > 0;
        }

        public async Task<bool> DeleteCustomerAsync(int id)
        {
            var customer = await _context.Customers.FindAsync(id);
            if (customer == null) return false;

            customer.IsDeleted = true;   // Soft delete — ma aha _context.Customers.Remove()
            var result = await _context.SaveChangesAsync();
            return result > 0;
        }

        public async Task<List<Customer>> SearchCustomersAsync(string searchTerm)
        {
            return await _context.Customers
                .Where(c => !c.IsDeleted &&
                    (c.FullName.Contains(searchTerm) || c.Email.Contains(searchTerm) || c.Phone.Contains(searchTerm)))
                .ToListAsync();
        }
    }
}