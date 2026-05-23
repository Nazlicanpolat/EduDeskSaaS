using EduDesk.Shared;
using EduDesk.SupportService.Data;
using EduDesk.SupportService.Models;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace EduDesk.SupportService.Controllers;

[ApiController]
[Route("api/support/tickets")]
public class TicketController : ControllerBase
{
    private readonly SupportMemoryDb _memoryDb;

    public TicketController(SupportMemoryDb memoryDb)
    {
        _memoryDb = memoryDb;
    }

    [HttpPost]
    public async Task<IActionResult> CreateTicket([FromBody] CreateTicketDto dto)
    {
        // 🧠 BRACKET ÖNCELİK ALGORİTMASI HESABI (Doküman Sayfa 2 - Madde 35)
        // Formül: Skor = Aciliyet x Kalan SLA Süresi x Plan Katsayısı
        double urgency = dto.UrgencyLevel;           // Aciliyet derecesi (1-5)
        double remainingSlaHours = dto.RemainingSlaHours; // Kalan SLA Süresi (Saat)
        double planCoefficient = dto.PlanCoefficient;   // Paket katsayısı (Örn: Pro=2.5)

        if (remainingSlaHours <= 0) remainingSlaHours = 0.5;

        // 🎯 Kalan SLA süresi azaldıkça öncelik skorunun yükselmesi için ters orantı kurduk!
        double calculatedScore = (urgency * planCoefficient) * (100.0 / remainingSlaHours);

        var ticket = new Ticket
        {
            Title = dto.Title,
            Description = dto.Description,
            SlaScore = Math.Round(calculatedScore, 2)
        };

        await _memoryDb.AddTicketAsync(ticket);
        return Ok(ticket);
    }

    [HttpGet]
    public async Task<IActionResult> GetActiveTickets()
    {
        var tickets = await _memoryDb.GetTicketsAsync();

        // Destek kuyruğunu Bracket skoruna göre en acilden en hafife doğru sıralıyoruz (Doküman Madde 36)
        var sortedTickets = tickets.OrderByDescending(t => t.SlaScore).ToList();
        return Ok(sortedTickets);
    }
}

public record CreateTicketDto(string Title, string Description, int UrgencyLevel, double RemainingSlaHours, double PlanCoefficient);