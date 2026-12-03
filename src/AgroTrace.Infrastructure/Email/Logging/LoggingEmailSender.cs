using AgroTrace.Application.Ports.Out;
using Microsoft.Extensions.Logging;

namespace AgroTrace.Infrastructure.Email.Logging;

/// <summary>
/// Adaptador de ejemplo: sustituir por SMTP, SendGrid u otro proveedor real.
/// </summary>
public sealed class LoggingEmailSender : IEmailSender
{
    private readonly ILogger<LoggingEmailSender> _logger;

    public LoggingEmailSender(ILogger<LoggingEmailSender> logger) => _logger = logger;

    public Task SendAsync(string address, string subject, string body, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Correo simulado a {Address} con asunto {Subject}", address, subject);
        return Task.CompletedTask;
    }
}
