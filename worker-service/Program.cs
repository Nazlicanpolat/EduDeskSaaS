using EduDesk.WorkerService;
using MassTransit;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

var builder = Host.CreateApplicationBuilder(args);

// Worker Service'e asenkron mesajlarý dinlemesi için MassTransit Consumer'ý tanýtýyoruz
builder.Services.AddMassTransit(x =>
{
    x.AddConsumer<ExamCompletedConsumer>();

    x.UsingInMemory((context, cfg) =>
    {
        cfg.ConfigureEndpoints(context);
    });
});

var host = builder.Build();
host.Run();