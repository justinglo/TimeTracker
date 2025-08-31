using Microsoft.AspNetCore.Mvc.Testing;
using FluentAssertions;
using backend.Models;
using backend.Models.Requests;
using System.Text.Json;

namespace backend.Tests;

public class TimeLogsControllerTests : IClassFixture<TestWebApplicationFactory>
{
    private readonly TestWebApplicationFactory _factory;
    private readonly HttpClient _client;

    public TimeLogsControllerTests(TestWebApplicationFactory factory)
    {
        _factory = factory;
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task GetTimeLogs_ShouldReturnAllTimeLogs()
    {
        // Act
        var response = await _client.GetAsync("/api/timelogs");

        // Assert
        response.EnsureSuccessStatusCode();
        var content = await response.Content.ReadAsStringAsync();
        var timeLogs = JsonSerializer.Deserialize<List<TimeLog>>(content, new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        });

        timeLogs.Should().NotBeNull();
        timeLogs!.Count.Should().Be(1);
        timeLogs.Should().Contain(t => t.Description == "Test Time Log 1");
    }

    [Fact]
    public async Task GetTimeLogs_WithUserId_ShouldReturnUserTimeLogs()
    {
        // Act
        var response = await _client.GetAsync("/api/timelogs?userId=1");

        // Assert
        response.EnsureSuccessStatusCode();
        var content = await response.Content.ReadAsStringAsync();
        var timeLogs = JsonSerializer.Deserialize<List<TimeLog>>(content, new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        });

        timeLogs.Should().NotBeNull();
        timeLogs!.Count.Should().Be(1);
        timeLogs.Should().OnlyContain(t => t.UserId == "1");
    }

    [Fact]
    public async Task GetTimeLogs_WithDate_ShouldReturnDateTimeLogs()
    {
        // Act
        var today = DateTime.Today.ToString("yyyy-MM-dd");
        var response = await _client.GetAsync($"/api/timelogs?date={today}");

        // Assert
        response.EnsureSuccessStatusCode();
        var content = await response.Content.ReadAsStringAsync();
        var timeLogs = JsonSerializer.Deserialize<List<TimeLog>>(content, new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        });

        timeLogs.Should().NotBeNull();
        timeLogs!.Count.Should().Be(1);
    }

    [Fact]
    public async Task GetTimeLog_WithValidId_ShouldReturnTimeLog()
    {
        // Act
        var response = await _client.GetAsync("/api/timelogs/1");

        // Assert
        response.EnsureSuccessStatusCode();
        var content = await response.Content.ReadAsStringAsync();
        var timeLog = JsonSerializer.Deserialize<TimeLog>(content, new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        });

        timeLog.Should().NotBeNull();
        timeLog!.Id.Should().Be("1");
        timeLog.Description.Should().Be("Test Time Log 1");
    }

    [Fact]
    public async Task GetTimeLog_WithInvalidId_ShouldReturnNotFound()
    {
        // Act
        var response = await _client.GetAsync("/api/timelogs/999");

        // Assert
        response.StatusCode.Should().Be(System.Net.HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task CreateTimeLog_WithValidData_ShouldReturnCreatedTimeLog()
    {
        // Arrange
        var createRequest = new CreateTimeLogRequest
        {
            UserId = "1",
            Description = "New Test Time Log",
            ProjectId = "1",
            TaskId = "1",
            Duration = 1.5m,
            StartTime = DateTime.Today.AddHours(10),
            EndTime = DateTime.Today.AddHours(11.5),
            Color = "#3B82F6",
            Notes = "Test notes",
            Date = DateTime.Today,
            IsWorkFromHome = false
        };
        var content = TestHelpers.CreateJsonContent(createRequest);

        // Act
        var response = await _client.PostAsync("/api/timelogs", content);

        // Assert
        response.EnsureSuccessStatusCode();
        var responseContent = await response.Content.ReadAsStringAsync();
        var timeLog = JsonSerializer.Deserialize<TimeLog>(responseContent, new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        });

        timeLog.Should().NotBeNull();
        timeLog!.Description.Should().Be("New Test Time Log");
        timeLog.Duration.Should().Be(1.5m);
        timeLog.UserId.Should().Be("1");
        timeLog.Id.Should().NotBeNullOrEmpty();
    }

    [Fact]
    public async Task CreateTimeLog_WithInvalidData_ShouldReturnBadRequest()
    {
        // Arrange
        var createRequest = new CreateTimeLogRequest
        {
            UserId = "",
            Description = "Test",
            ProjectId = "1",
            TaskId = "1",
            Duration = 1.5m,
            StartTime = DateTime.Today.AddHours(10),
            EndTime = DateTime.Today.AddHours(11.5),
            Date = DateTime.Today
        };
        var content = TestHelpers.CreateJsonContent(createRequest);

        // Act
        var response = await _client.PostAsync("/api/timelogs", content);

        // Assert
        response.StatusCode.Should().Be(System.Net.HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task UpdateTimeLog_WithValidData_ShouldReturnUpdatedTimeLog()
    {
        // Arrange
        var updateRequest = new UpdateTimeLogRequest
        {
            Description = "Updated Test Time Log",
            ProjectId = "1",
            TaskId = "1",
            Duration = 3.0m,
            StartTime = DateTime.Today.AddHours(9),
            EndTime = DateTime.Today.AddHours(12),
            Color = "#EF4444",
            Notes = "Updated notes",
            IsWorkFromHome = true
        };
        var content = TestHelpers.CreateJsonContent(updateRequest);

        // Act
        var response = await _client.PutAsync("/api/timelogs/1", content);

        // Assert
        response.EnsureSuccessStatusCode();
        var responseContent = await response.Content.ReadAsStringAsync();
        var timeLog = JsonSerializer.Deserialize<TimeLog>(responseContent, new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        });

        timeLog.Should().NotBeNull();
        timeLog!.Description.Should().Be("Updated Test Time Log");
        timeLog.Duration.Should().Be(3.0m);
        timeLog.IsWorkFromHome.Should().BeTrue();
    }

    [Fact]
    public async Task DeleteTimeLog_WithValidId_ShouldReturnSuccess()
    {
        // Act
        var response = await _client.DeleteAsync("/api/timelogs/1");

        // Assert
        response.EnsureSuccessStatusCode();
    }

    [Fact]
    public async Task DeleteTimeLog_WithInvalidId_ShouldReturnNotFound()
    {
        // Act
        var response = await _client.DeleteAsync("/api/timelogs/999");

        // Assert
        response.StatusCode.Should().Be(System.Net.HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task SearchTimeLogs_WithQuery_ShouldReturnFilteredResults()
    {
        // Arrange
        var searchRequest = new SearchTimeLogRequest
        {
            Query = "Test Time Log",
            UserId = "1"
        };
        var content = TestHelpers.CreateJsonContent(searchRequest);

        // Act
        var response = await _client.PostAsync("/api/timelogs/search", content);

        // Assert
        response.EnsureSuccessStatusCode();
        var responseContent = await response.Content.ReadAsStringAsync();
        var timeLogs = JsonSerializer.Deserialize<List<TimeLog>>(responseContent, new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        });

        timeLogs.Should().NotBeNull();
        timeLogs!.Count.Should().Be(1);
        timeLogs.Should().OnlyContain(t => t.Description.Contains("Test Time Log"));
    }

    [Fact]
    public async Task GetTimelineData_WithValidDate_ShouldReturnTimelineData()
    {
        // Act
        var today = DateTime.Today.ToString("yyyy-MM-dd");
        var response = await _client.GetAsync($"/api/timelogs/timeline/{today}");

        // Assert
        response.EnsureSuccessStatusCode();
        var content = await response.Content.ReadAsStringAsync();
        var timeLogs = JsonSerializer.Deserialize<List<TimeLog>>(content, new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        });

        timeLogs.Should().NotBeNull();
        timeLogs!.Count.Should().Be(1);
    }

    [Fact]
    public async Task BulkUpdateTimeLogs_WithValidData_ShouldReturnSuccess()
    {
        // Arrange
        var bulkUpdateRequest = new BulkUpdateTimeLogRequest
        {
            TimeLogIds = new List<string> { "1" },
            ProjectId = "2",
            TaskId = "2",
            Color = "#EF4444",
            IsWorkFromHome = true
        };
        var content = TestHelpers.CreateJsonContent(bulkUpdateRequest);

        // Act
        var response = await _client.PostAsync("/api/timelogs/bulk-update", content);

        // Assert
        response.EnsureSuccessStatusCode();
    }

    [Fact]
    public async Task BulkDeleteTimeLogs_WithValidIds_ShouldReturnSuccess()
    {
        // Arrange
        var timeLogIds = new List<string> { "1" };
        var content = TestHelpers.CreateJsonContent(timeLogIds);

        // Act
        var response = await _client.DeleteAsync("/api/timelogs/bulk-delete", content);

        // Assert
        response.EnsureSuccessStatusCode();
    }

    [Fact]
    public async Task AssociateProjectTask_WithValidData_ShouldReturnUpdatedTimeLog()
    {
        // Act
        var response = await _client.PostAsync("/api/timelogs/1/associate?projectId=2&taskId=2", null);

        // Assert
        response.EnsureSuccessStatusCode();
        var responseContent = await response.Content.ReadAsStringAsync();
        var timeLog = JsonSerializer.Deserialize<TimeLog>(responseContent, new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        });

        timeLog.Should().NotBeNull();
        timeLog!.ProjectId.Should().Be("2");
        timeLog.TaskId.Should().Be("2");
    }

    [Fact]
    public async Task SetAsWorkFromHome_WithValidData_ShouldReturnUpdatedTimeLog()
    {
        // Act
        var response = await _client.PostAsync("/api/timelogs/1/set-wfh?isWorkFromHome=true", null);

        // Assert
        response.EnsureSuccessStatusCode();
        var responseContent = await response.Content.ReadAsStringAsync();
        var timeLog = JsonSerializer.Deserialize<TimeLog>(responseContent, new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        });

        timeLog.Should().NotBeNull();
        timeLog!.IsWorkFromHome.Should().BeTrue();
    }

    [Fact]
    public async Task RestartTimeLog_WithValidId_ShouldReturnNewTimeLog()
    {
        // Act
        var response = await _client.PostAsync("/api/timelogs/1/restart", null);

        // Assert
        response.EnsureSuccessStatusCode();
        var responseContent = await response.Content.ReadAsStringAsync();
        var timeLog = JsonSerializer.Deserialize<TimeLog>(responseContent, new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        });

        timeLog.Should().NotBeNull();
        timeLog!.Id.Should().NotBe("1"); // Should be a new ID
        timeLog.Description.Should().Be("Test Time Log 1"); // Should copy description
    }
}

