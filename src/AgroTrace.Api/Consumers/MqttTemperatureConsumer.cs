using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using AgroTrace.Application.Features.CargoManifests.RegisterTelemetry;
using AgroTrace.Domain.Common;
using AgroTrace.Domain.Repositories;
using MediatR;
using Microsoft.Extensions.Options;
using MQTTnet;

namespace AgroTrace.Api.Consumers
{
    public sealed record TemperatureReading(
        [property: JsonPropertyName("deviceId")] string SensorId,
        [property: JsonPropertyName("celsius")] double Celsius,
        [property: JsonPropertyName("humidity")] double HumidityPercent,
        [property: JsonPropertyName("timestampUtc")] DateTimeOffset? TimestampUtc = null,
        [property: JsonPropertyName("cargoManifestId")] Guid? CargoManifestId = null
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
            if (string.IsNullOrWhiteSpace(_options.Host) || string.IsNullOrWhiteSpace(_options.Topic))
            {
                _logger.LogInformation("MQTT consumer deshabilitado: Host o Topic no configurados.");
                return;
            }

            var factory = new MqttClientFactory();
            using var client = factory.CreateMqttClient();

            var clientOptions = new MqttClientOptionsBuilder()
                .WithTcpServer(_options.Host, _options.Port)
                .WithCleanSession()
                .Build();

            client.ApplicationMessageReceivedAsync += async e =>
            {
                try
                {
                    string payload = Encoding.UTF8.GetString(e.ApplicationMessage.Payload);
                    var reading = JsonSerializer.Deserialize<TemperatureReading>(payload, new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    });

                    if (reading is null)
                    {
                        _logger.LogWarning("Mensaje MQTT ignorado: no se pudo deserializar el payload.");
                        return;
                    }

                    _logger.LogInformation(
                        "Sensor {SensorId}: {Celsius:F2} °C ({HumidityPercent}%)",
                        reading.SensorId, reading.Celsius, reading.HumidityPercent);

                    await using var scope = _scopeFactory.CreateAsyncScope();
                    var sender = scope.ServiceProvider.GetRequiredService<ISender>();
                    var cargoManifestRepository = scope.ServiceProvider.GetRequiredService<ICargoManifestRepository>();
                    var clock = scope.ServiceProvider.GetRequiredService<IClock>();

                    var cargoManifestId = reading.CargoManifestId
                        ?? await cargoManifestRepository.GetActiveCargoManifestIdAsync(stoppingToken);

                    if (cargoManifestId is null)
                    {
                        _logger.LogWarning(
                            "No hay un manifiesto de carga activo para registrar la telemetría del sensor {SensorId}.",
                            reading.SensorId);
                        return;
                    }

                    var timeInfo = reading.TimestampUtc ?? clock.UtcNow;

                    await sender.Send(
                        new RegisterTelemetryCommand(
                            (decimal)reading.Celsius,
                            (decimal)reading.HumidityPercent,
                            timeInfo,
                            cargoManifestId.Value,
                            reading.SensorId),
                        stoppingToken);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error al procesar mensaje MQTT");
                }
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
