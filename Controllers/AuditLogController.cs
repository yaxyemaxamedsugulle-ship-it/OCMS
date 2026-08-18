using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OCMS2.Interfaces;

namespace OCMS2.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AuditLogController : Controller
    {
        private readonly IAuditLogService _auditLogService;

        public AuditLogController(IAuditLogService auditLogService)
        {
            _auditLogService = auditLogService;
        }

        public async Task<IActionResult> Index()
        {
            var logs = await _auditLogService.GetAllLogsAsync();
            return View(logs);
        }

        public async Task<IActionResult> Details(int id)
        {
            var log = await _auditLogService.GetLogByIdAsync(id);
            if (log == null) return NotFound();
            return View(log);
        }
    }
}