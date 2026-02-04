namespace Application.Services;

public interface IEmailService
{
    Task SendSystemDownAlertAsync(string systemName, string url, string recipientEmail);
    Task SendSystemRecoveredAlertAsync(string systemName, string url, string recipientEmail);
    Task SendHighLatencyAlertAsync(string systemName, double latency, double threshold, string recipientEmail);
    Task SendTestEmailAsync(string recipientEmail);
}

public class EmailAlertDto
{
    public string SystemName { get; set; } = "";
    public string Url { get; set; } = "";
    public string AlertType { get; set; } = "";
    public double? Latency { get; set; }
    public double? Threshold { get; set; }
    public DateTime Timestamp { get; set; } = DateTime.Now;
    public string RecipientEmail { get; set; } = "";
}