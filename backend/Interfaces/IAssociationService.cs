namespace backend.Interfaces;

public interface IAssociationService
{
    Task<bool> AssignUserToProjectAsync(string userId, string projectId);
    Task<bool> RemoveUserFromProjectAsync(string userId, string projectId);
    Task<bool> UserProjectAssociationExistsAsync(string userId, string projectId);
}
