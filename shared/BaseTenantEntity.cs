namespace EduDesk.Shared;

public abstract class BaseTenantEntity
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string TenantId { get; set; } = string.Empty;
}