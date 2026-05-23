using EduDesk.Shared;

namespace EduDesk.SupportService.Models;

public class Ticket : BaseTenantEntity
{
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Status { get; set; } = "Open";
    public double SlaScore { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}