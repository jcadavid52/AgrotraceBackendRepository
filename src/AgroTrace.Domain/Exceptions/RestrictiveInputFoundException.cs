using AgroTrace.Domain.Aggregates.HarvestsOrders.Dtos;

namespace AgroTrace.Domain.Exceptions
{
    public class RestrictiveInputFoundException : BusinessRuleException
    {
        public RestrictiveInputDetailDto RestrictiveInputDetail { get; }
        public RestrictiveInputFoundException(string code, string message, RestrictiveInputDetailDto restrictiveInputDetailDto, string? title = null, Exception? inner = null) : base(code, message, title, inner)
        {
            RestrictiveInputDetail = restrictiveInputDetailDto;
        }
    }
}
