using EduDesk.Shared;
using MassTransit;
using System;
using System.Threading.Tasks;

namespace EduDesk.WorkerService;

// Kuyruğu dinleyen ve mesaj düştüğü an tetiklenen asenkron tüketici sınıfımız (Consumer)
public class ExamCompletedConsumer : IConsumer<ExamCompletedEvent>
{
    public Task Consume(ConsumeContext<ExamCompletedEvent> context)
    {
        var message = context.Message;

        // 🎯 Doküman Gereksinimi (Asenkron PDF Sertifika Üretimi Simülasyonu)
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine($"[WORKER SERVICE] === YENI MESAJ YAKALANDI ===");
        Console.WriteLine($"[TENANT]: {message.TenantId} - [OGRENCI]: {message.StudentId}");
        Console.WriteLine($"[SINAV]: {message.ExamId} - [SKOR]: {message.Score}");
        Console.WriteLine($" durumunda HMAC imzali sertifika PDF pipeline baslatildi...");
        Console.ResetColor();

        return Task.CompletedTask;
    }
}