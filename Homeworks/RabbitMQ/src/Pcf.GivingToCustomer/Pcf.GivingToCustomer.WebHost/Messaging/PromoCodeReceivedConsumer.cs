using System;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Pcf.GivingToCustomer.Core.Models;
using Pcf.GivingToCustomer.Core.Services;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;

namespace Pcf.GivingToCustomer.WebHost.Messaging;

public class PromoCodeReceivedConsumer : BackgroundService
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    private readonly RabbitMqSettings _settings;
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly IHostApplicationLifetime _lifetime;
    private readonly ILogger<PromoCodeReceivedConsumer> _logger;

    public PromoCodeReceivedConsumer(
        RabbitMqSettings settings,
        IServiceScopeFactory scopeFactory,
        IHostApplicationLifetime lifetime,
        ILogger<PromoCodeReceivedConsumer> logger)
    {
        _settings = settings;
        _scopeFactory = scopeFactory;
        _lifetime = lifetime;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var started = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        _lifetime.ApplicationStarted.Register(() => started.TrySetResult());
        await started.Task.WaitAsync(stoppingToken);

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await ConsumeAsync(stoppingToken);
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                break;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Не удалось подключиться к RabbitMQ ({_settings.Host}:{_settings.Port}), повтор через 5 секунд");
                await Task.Delay(TimeSpan.FromSeconds(5), stoppingToken);
            }
        }
    }

    private async Task ConsumeAsync(CancellationToken stoppingToken)
    {
        var factory = new ConnectionFactory
        {
            HostName = _settings.Host,
            Port = _settings.Port,
            UserName = _settings.User,
            Password = _settings.Password,
            DispatchConsumersAsync = true
        };

        using var connection = factory.CreateConnection();
        using var channel = connection.CreateModel();

        channel.ExchangeDeclare(
            exchange: _settings.Exchange,
            type: ExchangeType.Fanout,
            durable: true,
            autoDelete: false);

        channel.QueueDeclare(
            queue: _settings.Queue,
            durable: true,
            exclusive: false,
            autoDelete: false);

        channel.QueueBind(
            queue: _settings.Queue,
            exchange: _settings.Exchange,
            routingKey: string.Empty);

        channel.BasicQos(prefetchSize: 0, prefetchCount: 1, global: false);

        var consumer = new AsyncEventingBasicConsumer(channel);
        consumer.Received += async (_, ea) =>
        {
            try
            {
                var message = JsonSerializer.Deserialize<PromoCodeReceived>(
                    Encoding.UTF8.GetString(ea.Body.ToArray()), JsonOptions);

                using var scope = _scopeFactory.CreateScope();
                var promoCodeService = scope.ServiceProvider.GetRequiredService<PromoCodeService>();

                var created = await promoCodeService.GivePromoCodeToCustomersWithPreferenceAsync(
                    new GivePromoCodeRequest
                    {
                        PromoCodeId = message.PromoCodeId,
                        PromoCode = message.PromoCode,
                        ServiceInfo = message.ServiceInfo,
                        PartnerId = message.PartnerId,
                        PreferenceId = message.PreferenceId,
                        BeginDate = message.BeginDate,
                        EndDate = message.EndDate
                    });

                if (created)
                    _logger.LogInformation($"Промокод {message.PromoCodeId} выдан клиентам с предпочтением {message.PreferenceId}");
                else
                    _logger.LogWarning($"Предпочтение {message.PreferenceId} не найдено, сообщение из очереди {_settings.Queue} пропущено");

                channel.BasicAck(ea.DeliveryTag, false);
            }
            catch (Exception ex) when (ex is JsonException or FormatException)
            {
                _logger.LogError(ex, $"Некорректное сообщение из очереди {_settings.Queue}, сообщение отклонено");
                channel.BasicNack(ea.DeliveryTag, false, requeue: false);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Ошибка обработки сообщения из очереди {_settings.Queue}, сообщение возвращено в очередь");
                channel.BasicNack(ea.DeliveryTag, false, requeue: true);
            }
        };

        channel.BasicConsume(
            queue: _settings.Queue,
            autoAck: false,
            consumer: consumer);

        await Task.Delay(Timeout.InfiniteTimeSpan, stoppingToken);
    }
}
