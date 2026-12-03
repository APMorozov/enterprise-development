using DryCleaner.Generator.Generator;
using DryCleaner.Generator.Options;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace DryCleaner.Generator.Services;

/// <summary>
/// Служба для генерации и отправки заказов через заданные интервалы.
/// </summary>
/// <param name="options">Настройки генерации заказов.</param>
/// <param name="scopeFactory">Фабрика областей зависимостей.</param>
/// <param name="logger">Логгер для записи событий службы.</param>
public class GeneratorService(
    IOptions<GeneratorOptions> options,
    IServiceScopeFactory scopeFactory,
    ILogger<GeneratorService> logger) : BackgroundService
{
    /// <summary>
    /// Генерирует и отправляет заданное количество заказов пакетами.
    /// </summary>
    /// <param name="stoppingToken">Токен остановки приложения.</param>
    /// <returns>Задача генерации и отправки заказов.</returns>
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var settings = options.Value;

        logger.LogInformation("Starting to send {total} orders with {time}s interval with {batch} orders in batch.",
            settings.PayloadLimit, settings.WaitTime, settings.BatchSize);

        using var scope = scopeFactory.CreateScope();
        var producer = scope.ServiceProvider.GetRequiredService<IProducerService>();
        var sent = 0;

        while (sent < settings.PayloadLimit && !stoppingToken.IsCancellationRequested)
        {
            var count = Math.Min(settings.BatchSize, settings.PayloadLimit - sent);
            var batch = OrderGenerator.Generate(count, settings.ClientIds, settings.ProductIds);

            await producer.SendAsync(batch, stoppingToken);
            sent += batch.Count;

            logger.LogInformation("Sent {sent} of {total} orders.", sent, settings.PayloadLimit);

            if (sent < settings.PayloadLimit)
                await Task.Delay(TimeSpan.FromSeconds(settings.WaitTime), stoppingToken);
        }

        if (sent == settings.PayloadLimit)
            logger.LogInformation("Finished sending {total} orders.", sent);
    }
}
