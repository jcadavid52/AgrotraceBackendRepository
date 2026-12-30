namespace AgroTrace.Api.Consumers
{
    public class MqttOptions
    {
        public const string SectionName = "MqttOptions";
        public string Host { get; set; } = string.Empty;
        public int Port { get; set; } = 1883;
        public string Topic { get; set; } = string.Empty;
    }
}
