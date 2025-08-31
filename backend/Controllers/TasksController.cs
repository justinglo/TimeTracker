using Microsoft.AspNetCore.Mvc;
using backend.Interfaces;
using backend.Models;
using backend.Models.Requests;

namespace backend.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TasksController : ControllerBase
{
    private readonly ITaskService _taskService;

    public TasksController(ITaskService taskService)
    {
        _taskService = taskService;
    }

    /// <summary>
    /// Get all tasks or tasks filtered by project/user
    /// </summary>
    /// <param name="projectId">Optional project ID to filter tasks</param>
    /// <param name="userId">Optional user ID to filter tasks</param>
    /// <returns>List of tasks</returns>
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Task>>> GetTasks([FromQuery] string? projectId, [FromQuery] string? userId)
    {
        try
        {
            if (!string.IsNullOrEmpty(projectId))
            {
                var projectTasks = await _taskService.GetTasksByProjectIdAsync(projectId);
                return Ok(projectTasks);
            }
            
            if (!string.IsNullOrEmpty(userId))
            {
                var userTasks = await _taskService.GetTasksByUserIdAsync(userId);
                return Ok(userTasks);
            }
            
            var allTasks = await _taskService.GetAllTasksAsync();
            return Ok(allTasks);
        }
        catch (Exception ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    /// <summary>
    /// Get task by ID
    /// </summary>
    /// <param name="id">Task ID</param>
    /// <returns>Task details</returns>
    [HttpGet("{id}")]
    public async Task<ActionResult<Task>> GetTask(string id)
    {
        try
        {
            var task = await _taskService.GetTaskByIdAsync(id);
            if (task == null)
                return NotFound(new { error = "Task not found" });

            return Ok(task);
        }
        catch (Exception ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    /// <summary>
    /// Create a new task
    /// </summary>
    /// <param name="request">Task creation request</param>
    /// <returns>Created task</returns>
    [HttpPost]
    public async Task<ActionResult<Task>> CreateTask([FromBody] CreateTaskRequest request)
    {
        try
        {
            var newTask = await _taskService.CreateTaskAsync(request);
            return CreatedAtAction(nameof(GetTask), new { id = newTask.Id }, newTask);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    /// <summary>
    /// Update task status
    /// </summary>
    /// <param name="id">Task ID</param>
    /// <param name="status">New status</param>
    /// <returns>Updated task</returns>
    [HttpPut("{id}/status")]
    public async Task<ActionResult<Task>> UpdateTaskStatus(string id, [FromBody] TaskStatus status)
    {
        try
        {
            var task = await _taskService.GetTaskByIdAsync(id);
            if (task == null)
                return NotFound(new { error = "Task not found" });

            task.Status = status;
            // Note: You'll need to add an UpdateTaskAsync method to ITaskService
            // For now, this is a placeholder
            return Ok(task);
        }
        catch (Exception ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    /// <summary>
    /// Get tasks for a specific project
    /// </summary>
    /// <param name="projectId">Project ID</param>
    /// <returns>List of project tasks</returns>
    [HttpGet("project/{projectId}")]
    public async Task<ActionResult<IEnumerable<Task>>> GetProjectTasks(string projectId)
    {
        try
        {
            var projectTasks = await _taskService.GetTasksByProjectIdAsync(projectId);
            return Ok(projectTasks);
        }
        catch (Exception ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    /// <summary>
    /// Get tasks for a specific user
    /// </summary>
    /// <param name="userId">User ID</param>
    /// <returns>List of user's tasks</returns>
    [HttpGet("user/{userId}")]
    public async Task<ActionResult<IEnumerable<Task>>> GetUserTasks(string userId)
    {
        try
        {
            var userTasks = await _taskService.GetTasksByUserIdAsync(userId);
            return Ok(userTasks);
        }
        catch (Exception ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }
}
