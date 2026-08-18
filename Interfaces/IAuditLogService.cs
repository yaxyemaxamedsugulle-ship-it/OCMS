using OCMS2.Models;

namespace OCMS2.Interfaces
{
    public interface IAuditLogService
    {
        Task LogAsync(string? userId, string? userEmail, string action, string entityName, string? entityId = null, string? details = null);
        Task<List<AuditLog>> GetAllLogsAsync();
        Task<List<AuditLog>> GetLogsByEntityAsync(string entityName);
        Task<AuditLog?> GetLogByIdAsync(int id);
    }
}