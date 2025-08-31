using backend.Interfaces;
using backend.Models;

namespace backend.Services;

public class DashboardService : IDashboardService
{
    private readonly IUserService _userService;
    private readonly IProjectService _projectService;
    private readonly ITaskService _taskService;
    private readonly ITimeLogService _timeLogService;

    public DashboardService(
        IUserService userService,
        IProjectService projectService,
        ITaskService taskService,
        ITimeLogService timeLogService)
    {
        _userService = userService;
        _projectService = projectService;
        _taskService = taskService;
        _timeLogService = timeLogService;
    }

    public async Task<DashboardData> GetDashboardDataAsync(string userId)
    {
        if (string.IsNullOrWhiteSpace(userId))
            throw new ArgumentException("User ID cannot be empty");

        var user = await _userService.GetUserByIdAsync(userId);
        if (user == null)
            throw new ArgumentException("Invalid user ID");

        var projects = await _projectService.GetProjectsByUserIdAsync(userId);
        var tasks = await _taskService.GetTasksByUserIdAsync(userId);
        var timeLogs = await _timeLogService.GetTimeLogsByUserIdAsync(userId);

        return new DashboardData
        {
            User = user,
            Projects = projects.ToList(),
            Tasks = tasks.ToList(),
            TimeLogs = timeLogs.ToList()
        };
    }
}
