using EduDesk.Shared;
using MassTransit;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace EduDesk.LearningService.Controllers;

[ApiController]
[Route("api/learning/exams")]
public class ExamController : ControllerBase
{
    private readonly IPublishEndpoint _publishEndpoint;
    private readonly ITenantProvider _tenantProvider;
    private const string SecretHmacKey = "SertifikaVeGorselGuvenlikAnahtari2026!";

    public ExamController(IPublishEndpoint publishEndpoint, ITenantProvider tenantProvider)
    {
        _publishEndpoint = publishEndpoint;
        _tenantProvider = tenantProvider;
    }

    [HttpPost("submit")]
    public async Task<IActionResult> SubmitExam([FromBody] SubmitExamDto dto)
    {
        if (string.IsNullOrEmpty(dto.IdempotencyKey))
        {
            return BadRequest("Hata: Idempotency Key zorunludur!");
        }

        var examEvent = new ExamCompletedEvent
        {
            StudentId = Guid.NewGuid(),
            ExamId = dto.ExamId,
            TenantId = _tenantProvider.TenantId ?? "tenant-123",
            Score = dto.Score
        };

        await _publishEndpoint.Publish(examEvent);

        return Ok(new { Message = "Sinav basariyla tamamlandi. Sertifikaniz asenkron olarak uretiliyor.", Event = examEvent });
    }

    [HttpGet("generate-certificate-url")]
    public IActionResult GenerateSecureUrl([FromQuery] string certificateId)
    {
        var tenantId = _tenantProvider.TenantId ?? "tenant-123";
        var expireTime = DateTime.UtcNow.AddMinutes(30).ToString("yyyyMMddHHmm");

        string rawData = $"{certificateId}-{tenantId}-{expireTime}";

        string signature;
        using (var hmac = new HMACSHA256(Encoding.UTF8.GetBytes(SecretHmacKey)))
        {
            var rawHash = hmac.ComputeHash(Encoding.UTF8.GetBytes(rawData));
            signature = Convert.ToBase64String(rawHash);
        }

        string secureUrl = $"/api/learning/certificates/download?id={certificateId}&tenant={tenantId}&expires={expireTime}&signature={Uri.EscapeDataString(signature)}";

        return Ok(new { SecureUrl = secureUrl, ExpiresAt = expireTime });
    }
}

public record SubmitExamDto(Guid ExamId, double Score, string IdempotencyKey);