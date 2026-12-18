namespace AgroTrace.Application.Exceptions
{
    public class InactiveRelatedEntityException : AppException
    {
        public InactiveRelatedEntityException(string code, string message)
        : base(code, message, statusCode: 422, title: "Conflicto con el estado actual")
        {
        }
    }
}
