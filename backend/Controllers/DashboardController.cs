using Microsoft.AspNetCore.Mvc;
using backend.Interfaces;
using backend.Models;

namespace backend.Controllers;

[ApiController]
[Route("api/[controller]")]
public class DashboardController : ControllerBase
{
    private readonly IDashboardService _dashboardService;

    public DashboardController(IDashboardService dashboardService)
    {
        _dashboardService = dashboardService;
    }

    /// <summary>
    /// Get dashboard data for a specific user
    /// </summary>
    /// <param name="userId">User ID</param>
    /// <returns>Dashboard data including user, projects, tasks, and time logs</returns>
    [HttpGet("{userId}")]
    public async Task<ActionResult<DashboardData>> GetDashboardData(string userId)
    {
        try
        {
            var dashboardData = await _dashboardService.GetDashboardDataAsync(userId);
            return Ok(dashboardData);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    /// <summary>
    /// Get dashboard summary for a specific user
    /// </summary>
    /// <param name="userId">User ID</param>
    /// <returns>Summary statistics for the user's dashboard</returns>
    [HttpGet("{userId}/summary")]
    public async Task<ActionResult<object>> GetDashboardSummary(string userId)
    {
        try
        {
            var dashboardData = await _dashboardService.GetDashboardDataAsync(userId);
            
            var summary = new
            {
                totalProjects = dashboardData.Projects.Count,
                totalTasks = dashboardData.Tasks.Count,
                completedTasks = dashboardData.Tasks.Count(t => t.Status == TaskStatus.Completed),
                inProgressTasks = dashboardData.Tasks.Count(t => t.Status == TaskStatus.InProgress),
                todoTasks = dashboardData.Tasks.Count(t => t.Status == TaskStatus.Todo),
                totalHours = dashboardData.TimeLogs.Sum(tl => tl.Hours),
                recentTimeLogs = dashboardData.TimeLogs.Take(5).ToList()
            };
            
            return Ok(summary);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    /// <summary>
    /// Get user's recent activity
    /// </summary>
    /// <param name="userId">User ID</param>
    /// <param name="limit">Number of recent activities to return (default: 10)</param>
    /// <returns>Recent time logs and task updates</returns>
    [HttpGet("{userId}/activity")]
    public async Task<ActionResult<object>> GetRecentActivity(string userId, [FromQuery] int limit = 10)
    {
        try
        {
            var dashboardData = await _dashboardService.GetDashboardDataAsync(userId);
            
            var recentActivity = new
            {
                recentTimeLogs = dashboardData.TimeLogs
                    .OrderByDescending(tl => tl.CreatedAt)
                    .Take(limit)
                    .ToList(),
                recentTasks = dashboardData.Tasks
                    .OrderByDescending(t => t.CreatedAt)
                    .Take(limit)
                    .ToList()
            };
            
            return Ok(recentActivity);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }
}
