using backend.Interfaces;
using backend.Models;

namespace backend.Services;

public class ProjectService : IProjectService
{
    private readonly IDataRepository _dataRepository;

    public ProjectService(IDataRepository dataRepository)
    {
        _dataRepository = dataRepository;
    }

    public async Task<IEnumerable<Project>> GetAllProjectsAsync()
    {
        return await Task.FromResult(_dataRepository.Projects);
    }

    public async Task<IEnumerable<Project>> GetProjectsByUserIdAsync(string userId)
    {
        var userProjectIds = _dataRepository.UserProjects
            .Where(up => up.UserId == userId)
            .Select(up => up.ProjectId);

        var userProjects = _dataRepository.Projects.Where(p => userProjectIds.Contains(p.Id));
        return await Task.FromResult(userProjects);
    }

    public async Task<Project> CreateProjectAsync(CreateProjectRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Name))
            throw new ArgumentException("Project name cannot be empty");

        if (string.IsNullOrWhiteSpace(request.Description))
            throw new ArgumentException("Project description cannot be empty");

        var newProject = new Project
        {
            Id = Guid.NewGuid().ToString(),
            Name = request.Name.Trim(),
            Description = request.Description.Trim(),
            CreatedAt = DateTime.UtcNow
        };

        _dataRepository.Projects.Add(newProject);
        return await Task.FromResult(newProject);
    }

    public async Task<Project?> GetProjectByIdAsync(string id)
    {
        return await Task.FromResult(_dataRepository.Projects.FirstOrDefault(p => p.Id == id));
    }
}
