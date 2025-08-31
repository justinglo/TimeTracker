namespace backend.Interfaces;

public interface IProjectService
{
    Task<IEnumerable<Project>> GetAllProjectsAsync();
    Task<IEnumerable<Project>> GetProjectsByUserIdAsync(string userId);
    Task<Project> CreateProjectAsync(CreateProjectRequest request);
    Task<Project?> GetProjectByIdAsync(string id);
}
