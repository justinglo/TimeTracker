using Microsoft.AspNetCore.Mvc.Testing;
using FluentAssertions;
using backend.Models;
using System.Text.Json;

namespace backend.Tests;

public class DashboardControllerTests : IClassFixture<TestWebApplicationFactory>
{
    private readonly TestWebApplicationFactory _factory;
    private readonly HttpClient _client;

    public DashboardControllerTests(TestWebApplicationFactory factory)
    {
        _factory = factory;
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task GetDashboardData_WithValidUserId_ShouldReturnDashboardData()
    {
        // Act
        var response = await _client.GetAsync("/api/dashboard/1");

        // Assert
        response.EnsureSuccessStatusCode();
        var content = await response.Content.ReadAsStringAsync();
        var dashboardData = JsonSerializer.Deserialize<DashboardData>(content, new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        });

        dashboardData.Should().NotBeNull();
        dashboardData!.TotalHours.Should().BeGreaterThan(0);
        dashboardData.ActiveProjects.Should().BeGreaterThan(0);
        dashboardData.TotalTasks.Should().BeGreaterThan(0);
        dashboardData.RecentTimeLogs.Should().NotBeNull();
        dashboardData.RecentTimeLogs!.Count.Should().BeGreaterThan(0);
    }

    [Fact]
    public async Task GetDashboardData_WithInvalidUserId_ShouldReturnEmptyData()
    {
        // Act
        var response = await _client.GetAsync("/api/dashboard/999");

        // Assert
        response.EnsureSuccessStatusCode();
        var content = await response.Content.ReadAsStringAsync();
        var dashboardData = JsonSerializer.Deserialize<DashboardData>(content, new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        });

        dashboardData.Should().NotBeNull();
        dashboardData!.TotalHours.Should().Be(0);
        dashboardData.ActiveProjects.Should().Be(0);
        dashboardData.TotalTasks.Should().Be(0);
        dashboardData.RecentTimeLogs.Should().NotBeNull();
        dashboardData.RecentTimeLogs!.Count.Should().Be(0);
    }

    [Fact]
    public async Task GetDashboardSummary_WithValidUserId_ShouldReturnSummary()
    {
        // Act
        var response = await _client.GetAsync("/api/dashboard/1/summary");

        // Assert
        response.EnsureSuccessStatusCode();
        var content = await response.Content.ReadAsStringAsync();
        var summary = JsonSerializer.Deserialize<object>(content, new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        });

        summary.Should().NotBeNull();
    }

    [Fact]
    public async Task GetDashboardSummary_WithInvalidUserId_ShouldReturnEmptySummary()
    {
        // Act
        var response = await _client.GetAsync("/api/dashboard/999/summary");

        // Assert
        response.EnsureSuccessStatusCode();
        var content = await response.Content.ReadAsStringAsync();
        var summary = JsonSerializer.Deserialize<object>(content, new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        });

        summary.Should().NotBeNull();
    }

    [Fact]
    public async Task GetRecentActivity_WithValidUserId_ShouldReturnActivity()
    {
        // Act
        var response = await _client.GetAsync("/api/dashboard/1/activity");

        // Assert
        response.EnsureSuccessStatusCode();
        var content = await response.Content.ReadAsStringAsync();
        var activities = JsonSerializer.Deserialize<List<object>>(content, new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        });

        activities.Should().NotBeNull();
        activities!.Count.Should().BeGreaterThan(0);
    }

    [Fact]
    public async Task GetRecentActivity_WithInvalidUserId_ShouldReturnEmptyList()
    {
        // Act
        var response = await _client.GetAsync("/api/dashboard/999/activity");

        // Assert
        response.EnsureSuccessStatusCode();
        var content = await response.Content.ReadAsStringAsync();
        var activities = JsonSerializer.Deserialize<List<object>>(content, new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        });

        activities.Should().NotBeNull();
        activities!.Count.Should().Be(0);
    }

    [Fact]
    public async Task GetDashboardData_ShouldIncludeCorrectDataStructure()
    {
        // Act
        var response = await _client.GetAsync("/api/dashboard/1");

        // Assert
        response.EnsureSuccessStatusCode();
        var content = await response.Content.ReadAsStringAsync();
        var dashboardData = JsonSerializer.Deserialize<DashboardData>(content, new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        });

        dashboardData.Should().NotBeNull();
        dashboardData!.Should().HaveProperty("TotalHours");
        dashboardData.Should().HaveProperty("ActiveProjects");
        dashboardData.Should().HaveProperty("TotalTasks");
        dashboardData.Should().HaveProperty("RecentTimeLogs");
        dashboardData.Should().HaveProperty("WeeklyHours");
        dashboardData.Should().HaveProperty("MonthlyHours");
    }

    [Fact]
    public async Task GetDashboardData_ShouldHaveValidTimeLogData()
    {
        // Act
        var response = await _client.GetAsync("/api/dashboard/1");

        // Assert
        response.EnsureSuccessStatusCode();
        var content = await response.Content.ReadAsStringAsync();
        var dashboardData = JsonSerializer.Deserialize<DashboardData>(content, new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        });

        dashboardData.Should().NotBeNull();
        dashboardData!.RecentTimeLogs.Should().NotBeNull();
        
        if (dashboardData.RecentTimeLogs!.Count > 0)
        {
            var firstTimeLog = dashboardData.RecentTimeLogs.First();
            firstTimeLog.Should().HaveProperty("Id");
            firstTimeLog.Should().HaveProperty("Description");
            firstTimeLog.Should().HaveProperty("Duration");
            firstTimeLog.Should().HaveProperty("Date");
        }
    }
}

