using EduDesk.Shared;
using EduDesk.SupportService.Models;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace EduDesk.SupportService.Data;

public class SupportMemoryDb
{
    private readonly ITenantProvider _tenantProvider;
    // Tüm sistemdeki biletlerin tutulduğu ortak bellek havuzu
    private static readonly List<Ticket> _globalTickets = new();

    public SupportMemoryDb(ITenantProvider tenantProvider)
    {
        _tenantProvider = tenantProvider;
    }

    public Task<List<Ticket>> GetTicketsAsync()
    {
        // 🔑 MÜLAKAT MATRISI - ROW-LEVEL SECURITY SİMÜLASYONU
        // Sisteme istek atan kullanıcının TenantId'si ne ise sadece o verileri filtreler.
        // Kiracılar birbirinin verisine asla erişemez!
        var currentTenant = _tenantProvider.TenantId ?? string.Empty;
        var filtered = _globalTickets.Where(t => t.TenantId == currentTenant).ToList();
        return Task.FromResult(filtered);
    }

    public Task AddTicketAsync(Ticket ticket)
    {
        // Kayıt esnasında isteğin başlığından okunan TenantId otomatik basılır
        ticket.TenantId = _tenantProvider.TenantId
            ?? throw new InvalidOperationException("Hata: Tenant-ID olmadan bilet acilamaz!");

        _globalTickets.Add(ticket);
        return Task.CompletedTask;
    }
}