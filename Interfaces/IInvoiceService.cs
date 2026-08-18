using OCMS2.Models;

namespace OCMS2.Interfaces
{
    public interface IInvoiceService
    {
        Task<List<Invoice>> GetAllInvoicesAsync();
        Task<Invoice?> GetInvoiceByIdAsync(int id);
        Task<bool> CreateInvoiceAsync(Invoice invoice);
        Task<bool> DeleteInvoiceAsync(int id);
        Task<string> GenerateInvoiceNumberAsync();
    }
}