using Microsoft.AspNetCore.Mvc.Testing;
using FluentAssertions;
using backend.Models;
using backend.Models.Requests;
using System.Text.Json;

namespace backend.Tests;

public class AssociationsControllerTests : IClassFixture<TestWebApplicationFactory>
{
    private readonly TestWebApplicationFactory _factory;
    private readonly HttpClient _client;

    public AssociationsControllerTests(TestWebApplicationFactory factory)
    {
        _factory = factory;
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task AssignUserToProject_WithValidData_ShouldReturnSuccess()
    {
        // Arrange
        var assignRequest = new AssignUserToProjectRequest
        {
            UserId = "2",
            ProjectId = "1"
        };
        var content = TestHelpers.CreateJsonContent(assignRequest);

        // Act
        var response = await _client.PostAsync("/api/associations/assign", content);

        // Assert
        response.EnsureSuccessStatusCode();
    }

    [Fact]
    public async Task AssignUserToProject_WithInvalidUserId_ShouldReturnBadRequest()
    {
        // Arrange
        var assignRequest = new AssignUserToProjectRequest
        {
            UserId = "999",
            ProjectId = "1"
        };
        var content = TestHelpers.CreateJsonContent(assignRequest);

        // Act
        var response = await _client.PostAsync("/api/associations/assign", content);

        // Assert
        response.StatusCode.Should().Be(System.Net.HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task AssignUserToProject_WithInvalidProjectId_ShouldReturnBadRequest()
    {
        // Arrange
        var assignRequest = new AssignUserToProjectRequest
        {
            UserId = "1",
            ProjectId = "999"
        };
        var content = TestHelpers.CreateJsonContent(assignRequest);

        // Act
        var response = await _client.PostAsync("/api/associations/assign", content);

        // Assert
        response.StatusCode.Should().Be(System.Net.HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task RemoveUserFromProject_WithValidData_ShouldReturnSuccess()
    {
        // Arrange
        var removeRequest = new AssignUserToProjectRequest
        {
            UserId = "1",
            ProjectId = "1"
        };
        var content = TestHelpers.CreateJsonContent(removeRequest);

        // Act
        var response = await _client.DeleteAsync("/api/associations/remove", content);

        // Assert
        response.EnsureSuccessStatusCode();
    }

    [Fact]
    public async Task GetUsersForProject_WithValidProjectId_ShouldReturnUsers()
    {
        // Act
        var response = await _client.GetAsync("/api/associations/project/1/users");

        // Assert
        response.EnsureSuccessStatusCode();
        var content = await response.Content.ReadAsStringAsync();
        var users = JsonSerializer.Deserialize<List<User>>(content, new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        });

        users.Should().NotBeNull();
        users!.Count.Should().Be(1);
        users.Should().Contain(u => u.Id == "1");
    }

    [Fact]
    public async Task GetUsersForProject_WithInvalidProjectId_ShouldReturnEmptyList()
    {
        // Act
        var response = await _client.GetAsync("/api/associations/project/999/users");

        // Assert
        response.EnsureSuccessStatusCode();
        var content = await response.Content.ReadAsStringAsync();
        var users = JsonSerializer.Deserialize<List<User>>(content, new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        });

        users.Should().NotBeNull();
        users!.Count.Should().Be(0);
    }

    [Fact]
    public async Task GetProjectsForUser_WithValidUserId_ShouldReturnProjects()
    {
        // Act
        var response = await _client.GetAsync("/api/associations/user/1/projects");

        // Assert
        response.EnsureSuccessStatusCode();
        var content = await response.Content.ReadAsStringAsync();
        var projects = JsonSerializer.Deserialize<List<Project>>(content, new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        });

        projects.Should().NotBeNull();
        projects!.Count.Should().Be(2);
        projects.Should().Contain(p => p.Id == "1");
        projects.Should().Contain(p => p.Id == "2");
    }

    [Fact]
    public async Task GetProjectsForUser_WithInvalidUserId_ShouldReturnEmptyList()
    {
        // Act
        var response = await _client.GetAsync("/api/associations/user/999/projects");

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

    [Fact]
    public async Task AssignUserToProject_WithDuplicateAssociation_ShouldReturnBadRequest()
    {
        // Arrange - First assignment
        var assignRequest1 = new AssignUserToProjectRequest
        {
            UserId = "2",
            ProjectId = "1"
        };
        var content1 = TestHelpers.CreateJsonContent(assignRequest1);
        await _client.PostAsync("/api/associations/assign", content1);

        // Arrange - Duplicate assignment
        var assignRequest2 = new AssignUserToProjectRequest
        {
            UserId = "2",
            ProjectId = "1"
        };
        var content2 = TestHelpers.CreateJsonContent(assignRequest2);

        // Act
        var response = await _client.PostAsync("/api/associations/assign", content2);

        // Assert
        response.StatusCode.Should().Be(System.Net.HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task RemoveUserFromProject_WithNonExistentAssociation_ShouldReturnBadRequest()
    {
        // Arrange
        var removeRequest = new AssignUserToProjectRequest
        {
            UserId = "2",
            ProjectId = "2"
        };
        var content = TestHelpers.CreateJsonContent(removeRequest);

        // Act
        var response = await _client.DeleteAsync("/api/associations/remove", content);

        // Assert
        response.StatusCode.Should().Be(System.Net.HttpStatusCode.BadRequest);
    }
}

