using Microsoft.AspNetCore.Mvc.Testing;
using FluentAssertions;
using backend.Models;
using backend.Models.Requests;
using System.Text.Json;

namespace backend.Tests;

public class TasksControllerTests : IClassFixture<TestWebApplicationFactory>
{
    private readonly TestWebApplicationFactory _factory;
    private readonly HttpClient _client;

    public TasksControllerTests(TestWebApplicationFactory factory)
    {
        _factory = factory;
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task GetTasks_ShouldReturnAllTasks()
    {
        // Act
        var response = await _client.GetAsync("/api/tasks");

        // Assert
        response.EnsureSuccessStatusCode();
        var content = await response.Content.ReadAsStringAsync();
        var tasks = JsonSerializer.Deserialize<List<Task>>(content, new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        });

        tasks.Should().NotBeNull();
        tasks!.Count.Should().Be(2);
        tasks.Should().Contain(t => t.Title == "Test Task 1");
        tasks.Should().Contain(t => t.Title == "Test Task 2");
    }

    [Fact]
    public async Task GetTasks_WithProjectId_ShouldReturnProjectTasks()
    {
        // Act
        var response = await _client.GetAsync("/api/tasks?projectId=1");

        // Assert
        response.EnsureSuccessStatusCode();
        var content = await response.Content.ReadAsStringAsync();
        var tasks = JsonSerializer.Deserialize<List<Task>>(content, new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        });

        tasks.Should().NotBeNull();
        tasks!.Count.Should().Be(2);
        tasks.Should().OnlyContain(t => t.ProjectId == "1");
    }

    [Fact]
    public async Task GetTasks_WithUserId_ShouldReturnUserTasks()
    {
        // Act
        var response = await _client.GetAsync("/api/tasks?userId=1");

        // Assert
        response.EnsureSuccessStatusCode();
        var content = await response.Content.ReadAsStringAsync();
        var tasks = JsonSerializer.Deserialize<List<Task>>(content, new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        });

        tasks.Should().NotBeNull();
        tasks!.Count.Should().Be(2);
        tasks.Should().OnlyContain(t => t.AssignedTo == "1");
    }

    [Fact]
    public async Task GetTask_WithValidId_ShouldReturnTask()
    {
        // Act
        var response = await _client.GetAsync("/api/tasks/1");

        // Assert
        response.EnsureSuccessStatusCode();
        var content = await response.Content.ReadAsStringAsync();
        var task = JsonSerializer.Deserialize<Task>(content, new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        });

        task.Should().NotBeNull();
        task!.Id.Should().Be("1");
        task.Title.Should().Be("Test Task 1");
    }

    [Fact]
    public async Task GetTask_WithInvalidId_ShouldReturnNotFound()
    {
        // Act
        var response = await _client.GetAsync("/api/tasks/999");

        // Assert
        response.StatusCode.Should().Be(System.Net.HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task CreateTask_WithValidData_ShouldReturnCreatedTask()
    {
        // Arrange
        var createRequest = new CreateTaskRequest
        {
            ProjectId = "1",
            Title = "New Test Task",
            Description = "New Test Task Description",
            Status = "Todo"
        };
        var content = TestHelpers.CreateJsonContent(createRequest);

        // Act
        var response = await _client.PostAsync("/api/tasks", content);

        // Assert
        response.EnsureSuccessStatusCode();
        var responseContent = await response.Content.ReadAsStringAsync();
        var task = JsonSerializer.Deserialize<Task>(responseContent, new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        });

        task.Should().NotBeNull();
        task!.Title.Should().Be("New Test Task");
        task.Description.Should().Be("New Test Task Description");
        task.ProjectId.Should().Be("1");
        task.Id.Should().NotBeNullOrEmpty();
    }

    [Fact]
    public async Task CreateTask_WithEmptyTitle_ShouldReturnBadRequest()
    {
        // Arrange
        var createRequest = new CreateTaskRequest
        {
            ProjectId = "1",
            Title = "",
            Description = "Test Description",
            Status = "Todo"
        };
        var content = TestHelpers.CreateJsonContent(createRequest);

        // Act
        var response = await _client.PostAsync("/api/tasks", content);

        // Assert
        response.StatusCode.Should().Be(System.Net.HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task UpdateTask_WithValidData_ShouldReturnUpdatedTask()
    {
        // Arrange
        var updateRequest = new UpdateTaskRequest
        {
            ProjectId = "1",
            Title = "Updated Test Task",
            Description = "Updated Test Task Description",
            Status = "InProgress"
        };
        var content = TestHelpers.CreateJsonContent(updateRequest);

        // Act
        var response = await _client.PutAsync("/api/tasks/1", content);

        // Assert
        response.EnsureSuccessStatusCode();
        var responseContent = await response.Content.ReadAsStringAsync();
        var task = JsonSerializer.Deserialize<Task>(responseContent, new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        });

        task.Should().NotBeNull();
        task!.Title.Should().Be("Updated Test Task");
        task.Description.Should().Be("Updated Test Task Description");
        task.Status.Should().Be("InProgress");
    }

    [Fact]
    public async Task UpdateTask_WithInvalidId_ShouldReturnNotFound()
    {
        // Arrange
        var updateRequest = new UpdateTaskRequest
        {
            ProjectId = "1",
            Title = "Updated Test Task",
            Description = "Updated Test Task Description",
            Status = "InProgress"
        };
        var content = TestHelpers.CreateJsonContent(updateRequest);

        // Act
        var response = await _client.PutAsync("/api/tasks/999", content);

        // Assert
        response.StatusCode.Should().Be(System.Net.HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task GetProjectTasks_WithValidProjectId_ShouldReturnProjectTasks()
    {
        // Act
        var response = await _client.GetAsync("/api/tasks/project/1");

        // Assert
        response.EnsureSuccessStatusCode();
        var content = await response.Content.ReadAsStringAsync();
        var tasks = JsonSerializer.Deserialize<List<Task>>(content, new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        });

        tasks.Should().NotBeNull();
        tasks!.Count.Should().Be(2);
        tasks.Should().OnlyContain(t => t.ProjectId == "1");
    }

    [Fact]
    public async Task GetUserTasks_WithValidUserId_ShouldReturnUserTasks()
    {
        // Act
        var response = await _client.GetAsync("/api/tasks/user/1");

        // Assert
        response.EnsureSuccessStatusCode();
        var content = await response.Content.ReadAsStringAsync();
        var tasks = JsonSerializer.Deserialize<List<Task>>(content, new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        });

        tasks.Should().NotBeNull();
        tasks!.Count.Should().Be(2);
        tasks.Should().OnlyContain(t => t.AssignedTo == "1");
    }
}

