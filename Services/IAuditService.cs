using PagePulse.Models;

namespace PagePulse.Services
{
    public interface IAuditService
    {
        Task<AuditReport> AuditAsync(string url);
    }
}
