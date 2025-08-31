using backend.Interfaces;
using backend.Models;

namespace backend.Services;

public class AssociationService : IAssociationService
{
    private readonly IDataRepository _dataRepository;

    public AssociationService(IDataRepository dataRepository)
    {
        _dataRepository = dataRepository;
    }

    public async Task<bool> AssignUserToProjectAsync(string userId, string projectId)
    {
        if (string.IsNullOrWhiteSpace(userId))
            throw new ArgumentException("User ID cannot be empty");

        if (string.IsNullOrWhiteSpace(projectId))
            throw new ArgumentException("Project ID cannot be empty");

        if (!_dataRepository.Users.Any(u => u.Id == userId))
            throw new ArgumentException("Invalid user ID");

        if (!_dataRepository.Projects.Any(p => p.Id == projectId))
            throw new ArgumentException("Invalid project ID");

        if (await UserProjectAssociationExistsAsync(userId, projectId))
            throw new InvalidOperationException("User is already assigned to this project");

        var newAssociation = new UserProject
        {
            UserId = userId,
            ProjectId = projectId
        };

        _dataRepository.UserProjects.Add(newAssociation);
        return await Task.FromResult(true);
    }

    public async Task<bool> RemoveUserFromProjectAsync(string userId, string projectId)
    {
        if (string.IsNullOrWhiteSpace(userId))
            throw new ArgumentException("User ID cannot be empty");

        if (string.IsNullOrWhiteSpace(projectId))
            throw new ArgumentException("Project ID cannot be empty");

        var association = _dataRepository.UserProjects.FirstOrDefault(up => up.UserId == userId && up.ProjectId == projectId);
        if (association == null)
            throw new InvalidOperationException("User is not assigned to this project");

        _dataRepository.UserProjects.Remove(association);
        return await Task.FromResult(true);
    }

    public async Task<bool> UserProjectAssociationExistsAsync(string userId, string projectId)
    {
        return await Task.FromResult(_dataRepository.UserProjects.Any(up => up.UserId == userId && up.ProjectId == projectId));
    }
}
