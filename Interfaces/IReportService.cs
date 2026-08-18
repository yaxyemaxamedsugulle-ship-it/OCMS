using OCMS2.Models;
using OCMS2.ViewModels;

namespace OCMS2.Interfaces
{
    public interface IReportService
    {
        Task<List<Customer>> GetCustomerReportAsync(DateTime? from, DateTime? to);
        Task<List<Shipment>> GetShipmentReportAsync(DateTime? from, DateTime? to, string? status);
        Task<List<RevenueReportRow>> GetRevenueReportAsync(DateTime? from, DateTime? to);
    }
}