using Microsoft.AspNetCore.Mvc.Testing;
using FluentAssertions;
using backend.Models;
using backend.Models.Requests;
using System.Text.Json;

namespace backend.Tests;

public class ProjectsControllerTests : IClassFixture<TestWebApplicationFactory>
{
    private readonly TestWebApplicationFactory _factory;
    private readonly HttpClient _client;

    public ProjectsControllerTests(TestWebApplicationFactory factory)
    {
        _factory = factory;
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task GetProjects_ShouldReturnAllProjects()
    {
        // Act
        var response = await _client.GetAsync("/api/projects");

        // Assert
        response.EnsureSuccessStatusCode();
        var content = await response.Content.ReadAsStringAsync();
        var projects = JsonSerializer.Deserialize<List<Project>>(content, new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        });

        projects.Should().NotBeNull();
        projects!.Count.Should().Be(2);
        projects.Should().Contain(p => p.Name == "Test Project 1");
        projects.Should().Contain(p => p.Name == "Test Project 2");
    }

    [Fact]
    public async Task GetProjects_WithUserId_ShouldReturnUserProjects()
    {
        // Act
        var response = await _client.GetAsync("/api/projects?userId=1");

        // Assert
        response.EnsureSuccessStatusCode();
        var content = await response.Content.ReadAsStringAsync();
        var projects = JsonSerializer.Deserialize<List<Project>>(content, new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        });

        projects.Should().NotBeNull();
        projects!.Count.Should().Be(2);
        projects.Should().OnlyContain(p => p.CreatedBy == "1");
    }

    [Fact]
    public async Task GetProject_WithValidId_ShouldReturnProject()
    {
        // Act
        var response = await _client.GetAsync("/api/projects/1");

        // Assert
        response.EnsureSuccessStatusCode();
        var content = await response.Content.ReadAsStringAsync();
        var project = JsonSerializer.Deserialize<Project>(content, new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        });

        project.Should().NotBeNull();
        project!.Id.Should().Be("1");
        project.Name.Should().Be("Test Project 1");
    }

    [Fact]
    public async Task GetProject_WithInvalidId_ShouldReturnNotFound()
    {
        // Act
        var response = await _client.GetAsync("/api/projects/999");

        // Assert
        response.StatusCode.Should().Be(System.Net.HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task CreateProject_WithValidData_ShouldReturnCreatedProject()
    {
        // Arrange
        var createRequest = new CreateProjectRequest 
        { 
            Name = "New Test Project", 
            Description = "New Test Description" 
        };
        var content = TestHelpers.CreateJsonContent(createRequest);

        // Act
        var response = await _client.PostAsync("/api/projects", content);

        // Assert
        response.EnsureSuccessStatusCode();
        var responseContent = await response.Content.ReadAsStringAsync();
        var project = JsonSerializer.Deserialize<Project>(responseContent, new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        });

        project.Should().NotBeNull();
        project!.Name.Should().Be("New Test Project");
        project.Description.Should().Be("New Test Description");
        project.Id.Should().NotBeNullOrEmpty();
    }

    [Fact]
    public async Task CreateProject_WithEmptyName_ShouldReturnBadRequest()
    {
        // Arrange
        var createRequest = new CreateProjectRequest 
        { 
            Name = "", 
            Description = "Test Description" 
        };
        var content = TestHelpers.CreateJsonContent(createRequest);

        // Act
        var response = await _client.PostAsync("/api/projects", content);

        // Assert
        response.StatusCode.Should().Be(System.Net.HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task GetUserProjects_WithValidUserId_ShouldReturnUserProjects()
    {
        // Act
        var response = await _client.GetAsync("/api/projects/user/1");

        // Assert
        response.EnsureSuccessStatusCode();
        var content = await response.Content.ReadAsStringAsync();
        var projects = JsonSerializer.Deserialize<List<Project>>(content, new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        });

        projects.Should().NotBeNull();
        projects!.Count.Should().Be(2);
        projects.Should().OnlyContain(p => p.CreatedBy == "1");
    }

    [Fact]
    public async Task GetUserProjects_WithInvalidUserId_ShouldReturnEmptyList()
    {
        // Act
        var response = await _client.GetAsync("/api/projects/user/999");

        // Assert
        response.EnsureSuccessStatusCode();
        var content = await response.Content.ReadAsStringAsync();
        var projects = JsonSerializer.Deserialize<List<Project>>(content, new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        });

        projects.Should().NotBeNull();
        projects!.Count.Should().Be(0);
    }
}

