namespace backend.Models.Requests;

public class CreateTimeLogRequest
{
    public string UserId { get; set; } = string.Empty;
    public string ProjectId { get; set; } = string.Empty;
    public string TaskId { get; set; } = string.Empty;
    public string Date { get; set; } = string.Empty;
    public double Hours { get; set; }
    public string? Description { get; set; }
}
