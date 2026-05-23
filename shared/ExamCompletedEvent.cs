using System;

namespace EduDesk.Shared;

// Mikroservisler arasında uçuşacak olan asenkron mesaj modelimiz
public class ExamCompletedEvent
{
    public Guid StudentId { get; set; }
    public Guid ExamId { get; set; }
    public string TenantId { get; set; } = string.Empty;
    public double Score { get; set; }
    public DateTime CompletedAt { get; set; } = DateTime.UtcNow;
}