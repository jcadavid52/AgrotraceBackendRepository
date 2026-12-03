namespace AgroTrace.Application.Ports.Out;

public interface IEmailSender
{
    Task SendAsync(string address, string subject, string body, CancellationToken cancellationToken = default);
}
