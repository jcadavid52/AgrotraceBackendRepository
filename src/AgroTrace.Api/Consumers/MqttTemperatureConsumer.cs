using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.Extensions.Options;
using MQTTnet;

namespace AgroTrace.Api.Consumers
{
    public sealed record TemperatureReading(
        [property: JsonPropertyName("deviceId")] string SensorId,
        [property: JsonPropertyName("celsius")] double Celsius,
        [property: JsonPropertyName("humidity")] double HumidityPercent
    );
    public class MqttTemperatureConsumer : BackgroundService
    {
        private readonly ILogger<MqttTemperatureConsumer> _logger;
        private readonly IServiceScopeFactory _scopeFactory;
        private readonly MqttOptions _options;

        public MqttTemperatureConsumer(
            ILogger<MqttTemperatureConsumer> logger,
            IServiceScopeFactory scopeFactory,
            IOptions<MqttOptions> options)
        {
            _logger = logger;
            _scopeFactory = scopeFactory;
            _options = options.Value;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            var factory = new MqttClientFactory();
            using var client = factory.CreateMqttClient();

            var clientOptions = new MqttClientOptionsBuilder()
                .WithTcpServer(_options.Host, _options.Port)
                .WithCleanSession()
                .Build();

            client.ApplicationMessageReceivedAsync += e =>
            {
                try
                {
                    string payload = Encoding.UTF8.GetString(e.ApplicationMessage.Payload);
                    var reading = JsonSerializer.Deserialize<TemperatureReading>(payload, new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    });

                    if (reading is not null)
                    {
                        _logger.LogInformation(
                            "Sensor {SensorId}: {Celsius:F2} °C ({Humidity})",
                            reading.SensorId, reading.Celsius, reading.HumidityPercent);

                        // NOTA: Para usar servicios Scoped (como MediatR o Repositorios) en un BackgroundService:
                        // using var scope = _scopeFactory.CreateScope();
                        // var mediator = scope.ServiceProvider.GetRequiredService<ISender>();
                        // await mediator.Send(new RegisterTemperatureCommand(reading.SensorId, reading.Celsius, reading.TimestampUtc));
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error al procesar mensaje MQTT");
                }

                return Task.CompletedTask;
            };

            client.DisconnectedAsync += async e =>
            {
                if (stoppingToken.IsCancellationRequested) return;

                _logger.LogWarning("Desconectado del broker MQTT. Reintentando en 5 segundos...");
                await Task.Delay(TimeSpan.FromSeconds(5), stoppingToken);

                try
                {
                    if (!client.IsConnected)
                    {
                        await client.ConnectAsync(clientOptions, stoppingToken);
                        await client.SubscribeAsync(_options.Topic, cancellationToken: stoppingToken);
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error al intentar reconectar con MQTT");
                }
            };

            // Intento de conexión inicial
            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    await client.ConnectAsync(clientOptions, stoppingToken);
                    _logger.LogInformation("Conectado exitosamente al broker MQTT en {Host}:{Port}", _options.Host, _options.Port);
                    
                    await client.SubscribeAsync(_options.Topic, cancellationToken: stoppingToken);
                    _logger.LogInformation("Suscrito al tópico: {Topic}", _options.Topic);
                    
                    break;
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "No se pudo conectar al broker MQTT. Reintentando en 5 segundos...");
                    await Task.Delay(TimeSpan.FromSeconds(5), stoppingToken);
                }
            }

            // Mantener el servicio vivo esperando la señal de parada
            try
            {
                await Task.Delay(Timeout.Infinite, stoppingToken);
            }
            catch (OperationCanceledException)
            {
                _logger.LogInformation("Deteniendo MqttTemperatureConsumer...");
                if (client.IsConnected)
                {
                    await client.DisconnectAsync(cancellationToken: CancellationToken.None);
                }
            }
        }
    }
}
