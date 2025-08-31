using Microsoft.AspNetCore.Mvc;
using backend.Interfaces;
using backend.Models;

namespace backend.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AssociationsController : ControllerBase
{
    private readonly IAssociationService _associationService;

    public AssociationsController(IAssociationService associationService)
    {
        _associationService = associationService;
    }

    /// <summary>
    /// Assign a user to a project
    /// </summary>
    /// <param name="request">Association request containing UserId and ProjectId</param>
    /// <returns>Success status</returns>
    [HttpPost]
    public async Task<ActionResult<object>> AssignUserToProject([FromBody] AssignUserToProjectRequest request)
    {
        try
        {
            var result = await _associationService.AssignUserToProjectAsync(request.UserId, request.ProjectId);
            return Ok(new { success = result });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    /// <summary>
    /// Remove a user from a project
    /// </summary>
    /// <param name="userId">User ID</param>
    /// <param name="projectId">Project ID</param>
    /// <returns>Success status</returns>
    [HttpDelete("{userId}/{projectId}")]
    public async Task<ActionResult<object>> RemoveUserFromProject(string userId, string projectId)
    {
        try
        {
            var result = await _associationService.RemoveUserFromProjectAsync(userId, projectId);
            return Ok(new { success = result });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    /// <summary>
    /// Get all users assigned to a project
    /// </summary>
    /// <param name="projectId">Project ID</param>
    /// <returns>List of user IDs assigned to the project</returns>
    [HttpGet("project/{projectId}/users")]
    public async Task<ActionResult<IEnumerable<string>>> GetProjectUsers(string projectId)
    {
        try
        {
            // Note: You'll need to add GetUsersByProjectIdAsync method to IAssociationService
            // For now, this is a placeholder
            return NotFound(new { error = "Method not implemented" });
        }
        catch (Exception ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    /// <summary>
    /// Get all projects assigned to a user
    /// </summary>
    /// <param name="userId">User ID</param>
    /// <returns>List of project IDs assigned to the user</returns>
    [HttpGet("user/{userId}/projects")]
    public async Task<ActionResult<IEnumerable<string>>> GetUserProjects(string userId)
    {
        try
        {
            // Note: You'll need to add GetProjectsByUserIdAsync method to IAssociationService
            // For now, this is a placeholder
            return NotFound(new { error = "Method not implemented" });
        }
        catch (Exception ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }
}

// Request model for user-project associations
public class AssignUserToProjectRequest
{
    public string UserId { get; set; } = string.Empty;
    public string ProjectId { get; set; } = string.Empty;
}
