namespace backend.Models;

public class TimeLog
{
    public string Id { get; set; } = string.Empty;
    public string UserId { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string ProjectId { get; set; } = string.Empty;
    public string TaskId { get; set; } = string.Empty;
    public decimal Duration { get; set; } // Hours as decimal
    public DateTime StartTime { get; set; }
    public DateTime EndTime { get; set; }
    public string Color { get; set; } = "#3B82F6"; // Timeline color
    public string Interval { get; set; } = string.Empty; // Formatted time range like "7:30 pm - 8:30 pm"
    public string Notes { get; set; } = string.Empty;
    public DateTime Date { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    public bool IsWorkFromHome { get; set; } = false;
    public string Status { get; set; } = "active"; // active, deleted, archived
}
