namespace backend.Models.Requests;

public class CreateTimeLogRequest
{
    public string UserId { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string ProjectId { get; set; } = string.Empty;
    public string TaskId { get; set; } = string.Empty;
    public decimal Duration { get; set; }
    public DateTime StartTime { get; set; }
    public DateTime EndTime { get; set; }
    public string Color { get; set; } = "#3B82F6";
    public string Notes { get; set; } = string.Empty;
    public DateTime Date { get; set; }
    public bool IsWorkFromHome { get; set; } = false;
}

public class UpdateTimeLogRequest
{
    public string Description { get; set; } = string.Empty;
    public string ProjectId { get; set; } = string.Empty;
    public string TaskId { get; set; } = string.Empty;
    public decimal Duration { get; set; }
    public DateTime StartTime { get; set; }
    public DateTime EndTime { get; set; }
    public string Color { get; set; } = "#3B82F6";
    public string Notes { get; set; } = string.Empty;
    public bool IsWorkFromHome { get; set; } = false;
}

public class BulkUpdateTimeLogRequest
{
    public List<string> TimeLogIds { get; set; } = new();
    public string? ProjectId { get; set; }
    public string? TaskId { get; set; }
    public string? Color { get; set; }
    public bool? IsWorkFromHome { get; set; }
}

public class SplitTimeLogRequest
{
    public string TimeLogId { get; set; } = string.Empty;
    public List<TimeLogSplit> Splits { get; set; } = new();
}

public class TimeLogSplit
{
    public string Description { get; set; } = string.Empty;
    public decimal Duration { get; set; }
    public DateTime StartTime { get; set; }
    public DateTime EndTime { get; set; }
    public string ProjectId { get; set; } = string.Empty;
    public string TaskId { get; set; } = string.Empty;
    public string Color { get; set; } = "#3B82F6";
    public string Notes { get; set; } = string.Empty;
}

public class SearchTimeLogRequest
{
    public string? Query { get; set; }
    public string? UserId { get; set; }
    public string? ProjectId { get; set; }
    public string? TaskId { get; set; }
    public DateTime? StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public bool? IsWorkFromHome { get; set; }
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 50;
}
