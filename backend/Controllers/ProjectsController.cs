using Microsoft.AspNetCore.Mvc;
using backend.Interfaces;
using backend.Models;
using backend.Models.Requests;

namespace backend.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProjectsController : ControllerBase
{
    private readonly IProjectService _projectService;

    public ProjectsController(IProjectService projectService)
    {
        _projectService = projectService;
    }

    /// <summary>
    /// Get all projects or projects by user ID
    /// </summary>
    /// <param name="userId">Optional user ID to filter projects</param>
    /// <returns>List of projects</returns>
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Project>>> GetProjects([FromQuery] string? userId)
    {
        try
        {
            if (!string.IsNullOrEmpty(userId))
            {
                var userProjects = await _projectService.GetProjectsByUserIdAsync(userId);
                return Ok(userProjects);
            }
            
            var allProjects = await _projectService.GetAllProjectsAsync();
            return Ok(allProjects);
        }
        catch (Exception ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    /// <summary>
    /// Get project by ID
    /// </summary>
    /// <param name="id">Project ID</param>
    /// <returns>Project details</returns>
    [HttpGet("{id}")]
    public async Task<ActionResult<Project>> GetProject(string id)
    {
        try
        {
            var project = await _projectService.GetProjectByIdAsync(id);
            if (project == null)
                return NotFound(new { error = "Project not found" });

            return Ok(project);
        }
        catch (Exception ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    /// <summary>
    /// Create a new project
    /// </summary>
    /// <param name="request">Project creation request</param>
    /// <returns>Created project</returns>
    [HttpPost]
    public async Task<ActionResult<Project>> CreateProject([FromBody] CreateProjectRequest request)
    {
        try
        {
            var newProject = await _projectService.CreateProjectAsync(request);
            return CreatedAtAction(nameof(GetProject), new { id = newProject.Id }, newProject);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    /// <summary>
    /// Get projects for a specific user
    /// </summary>
    /// <param name="userId">User ID</param>
    /// <returns>List of user's projects</returns>
    [HttpGet("user/{userId}")]
    public async Task<ActionResult<IEnumerable<Project>>> GetUserProjects(string userId)
    {
        try
        {
            var userProjects = await _projectService.GetProjectsByUserIdAsync(userId);
            return Ok(userProjects);
        }
        catch (Exception ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }
}
