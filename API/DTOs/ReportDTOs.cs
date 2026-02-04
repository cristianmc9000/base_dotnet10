namespace API.DTOs
{
    public class ReportDto
    {
        public double OverallUptime { get; set; }
        public double AverageLatency { get; set; }
        public int TotalIncidents { get; set; }
        public int TotalDowntimeMinutes { get; set; }
        public List<SystemReportDto> SystemReports { get; set; } = new();
        public List<IncidentDto> RecentIncidents { get; set; } = new();
    }

    public class SystemReportDto
    {
        public string SystemName { get; set; } = "";
        public double UptimePercentage { get; set; }
        public double AverageLatency { get; set; }
        public int IncidentCount { get; set; }
        public int DowntimeMinutes { get; set; }
        public DateTime? LastIncident { get; set; }
        public bool CurrentStatus { get; set; }
    }

    public class IncidentDto
    {
        public string SystemName { get; set; } = "";
        public string Description { get; set; } = "";
        public DateTime StartTime { get; set; }
        public DateTime? EndTime { get; set; }
        public bool IsResolved { get; set; }
    }

    public class TestEmailRequest
    {
        public string Email { get; set; } = "";
    }

    public class SystemFormDto
    {
        public string Name { get; set; } = "";
        public string UrlDomain { get; set; } = "";
        public string? UrlApi { get; set; }
        public int CheckIntervalMinutes { get; set; } = 5;
        public bool IsActive { get; set; } = true;
    }

    public class SystemDetailDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public string UrlDomain { get; set; } = "";
        public string? UrlApi { get; set; }
        public int CheckIntervalMinutes { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime LastCheck { get; set; }
    }
}