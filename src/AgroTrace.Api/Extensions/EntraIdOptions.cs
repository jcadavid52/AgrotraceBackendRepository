namespace AgroTrace.Api.Extensions
{
    public class EntraIdOptions
    {
        public const string SectionName = "EntraId";
        public string Instance { get; set; } = string.Empty;
        public string TenantId { get; set; } = string.Empty;
        public string Audience { get; set; } = string.Empty;

    }
}
