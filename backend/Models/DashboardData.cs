namespace backend.Models;

public class DashboardData
{
    public User User { get; set; } = new();
    public List<Project> Projects { get; set; } = new();
    public List<Task> Tasks { get; set; } = new();
    public List<TimeLog> TimeLogs { get; set; } = new();
}
