using backend.Interfaces;
using backend.Models;

namespace backend.Services;

public class TaskService : ITaskService
{
    private readonly IDataRepository _dataRepository;

    public TaskService(IDataRepository dataRepository)
    {
        _dataRepository = dataRepository;
    }

    public async Task<IEnumerable<Task>> GetAllTasksAsync()
    {
        return await Task.FromResult(_dataRepository.Tasks);
    }

    public async Task<IEnumerable<Task>> GetTasksByProjectIdAsync(string projectId)
    {
        var projectTasks = _dataRepository.Tasks.Where(t => t.ProjectId == projectId);
        return await Task.FromResult(projectTasks);
    }

    public async Task<IEnumerable<Task>> GetTasksByUserIdAsync(string userId)
    {
        var userProjectIds = _dataRepository.UserProjects
            .Where(up => up.UserId == userId)
            .Select(up => up.ProjectId);

        var userTasks = _dataRepository.Tasks.Where(t => userProjectIds.Contains(t.ProjectId));
        return await Task.FromResult(userTasks);
    }

    public async Task<Task> CreateTaskAsync(CreateTaskRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Title))
            throw new ArgumentException("Task title cannot be empty");

        if (string.IsNullOrWhiteSpace(request.ProjectId))
            throw new ArgumentException("Project ID cannot be empty");

        if (!_dataRepository.Projects.Any(p => p.Id == request.ProjectId))
            throw new ArgumentException("Invalid project ID");

        if (!Enum.TryParse<TaskStatus>(request.Status ?? "Todo", out var status))
            throw new ArgumentException("Invalid task status");

        var newTask = new Task
        {
            Id = Guid.NewGuid().ToString(),
            ProjectId = request.ProjectId,
            Title = request.Title.Trim(),
            Description = request.Description?.Trim() ?? "",
            Status = status,
            CreatedAt = DateTime.UtcNow
        };

        _dataRepository.Tasks.Add(newTask);
        return await Task.FromResult(newTask);
    }

    public async Task<Task?> GetTaskByIdAsync(string id)
    {
        return await Task.FromResult(_dataRepository.Tasks.FirstOrDefault(t => t.Id == id));
    }
}
