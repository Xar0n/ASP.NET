using System;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using Pcf.ReceivingFromPartner.Core.Abstractions.Messaging;
using Pcf.ReceivingFromPartner.Core.Domain;
using RabbitMQ.Client;

namespace Pcf.ReceivingFromPartner.Integration.Messaging
{
    public class PromoCodeReceivedPublisher : IPromoCodeReceivedPublisher, IDisposable
    {
        private static readonly JsonSerializerOptions JsonOptions = new()
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        };

        private readonly RabbitMqSettings _settings;
        private readonly object _sync = new();
        private IConnection _connection;
        private IModel _channel;

        public PromoCodeReceivedPublisher(RabbitMqSettings settings)
        {
            _settings = settings;
        }

        public Task PublishAsync(PromoCode promoCode)
        {
            var message = new PromoCodeReceived
            {
                PromoCodeId = promoCode.Id,
                PromoCode = promoCode.Code,
                ServiceInfo = promoCode.ServiceInfo,
                PartnerId = promoCode.PartnerId,
                PreferenceId = promoCode.PreferenceId,
                BeginDate = promoCode.BeginDate.ToString("yyyy-MM-dd"),
                EndDate = promoCode.EndDate.ToString("yyyy-MM-dd"),
                PartnerManagerId = promoCode.PartnerManagerId
            };

            var body = Encoding.UTF8.GetBytes(JsonSerializer.Serialize(message, JsonOptions));

            lock (_sync)
            {
                EnsureConnected();

                var properties = _channel.CreateBasicProperties();
                properties.Persistent = true;
                properties.ContentType = "application/json";

                _channel.BasicPublish(
                    exchange: _settings.Exchange,
                    routingKey: string.Empty,
                    basicProperties: properties,
                    body: body);
            }

            return Task.CompletedTask;
        }

        public void Dispose()
        {
            lock (_sync)
            {
                _channel?.Dispose();
                _connection?.Dispose();
                _channel = null;
                _connection = null;
            }
        }

        private void EnsureConnected()
        {
            if (_channel is { IsOpen: true })
            {
                return;
            }

            _channel?.Dispose();
            _connection?.Dispose();

            var factory = new ConnectionFactory
            {
                HostName = _settings.Host,
                Port = _settings.Port,
                UserName = _settings.User,
                Password = _settings.Password
            };

            _connection = factory.CreateConnection();
            _channel = _connection.CreateModel();
            _channel.ExchangeDeclare(
                exchange: _settings.Exchange,
                type: ExchangeType.Fanout,
                durable: true,
                autoDelete: false);
        }
    }
}
