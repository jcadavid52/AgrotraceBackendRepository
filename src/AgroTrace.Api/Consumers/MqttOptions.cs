namespace AgroTrace.Api.Consumers
{
    public class MqttOptions
    {
        public const string SectionName = "MqttOptions";
        public string Host { get; set; } = "localhost";
        public int Port { get; set; } = 1883;
        public string Topic { get; set; } = "telemetry/sensors/+";
    }
}
