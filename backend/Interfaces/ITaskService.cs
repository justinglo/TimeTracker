namespace backend.Interfaces;

public interface ITaskService
{
    Task<IEnumerable<Task>> GetAllTasksAsync();
    Task<IEnumerable<Task>> GetTasksByProjectIdAsync(string projectId);
    Task<IEnumerable<Task>> GetTasksByUserIdAsync(string userId);
    Task<Task> CreateTaskAsync(CreateTaskRequest request);
    Task<Task?> GetTaskByIdAsync(string id);
}
