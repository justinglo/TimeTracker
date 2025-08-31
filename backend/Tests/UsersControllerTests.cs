using Microsoft.AspNetCore.Mvc.Testing;
using FluentAssertions;
using backend.Models;
using backend.Models.Requests;
using System.Text.Json;

namespace backend.Tests;

public class UsersControllerTests : IClassFixture<TestWebApplicationFactory>
{
    private readonly TestWebApplicationFactory _factory;
    private readonly HttpClient _client;

    public UsersControllerTests(TestWebApplicationFactory factory)
    {
        _factory = factory;
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task GetUsers_ShouldReturnAllUsers()
    {
        // Act
        var response = await _client.GetAsync("/api/users");

        // Assert
        response.EnsureSuccessStatusCode();
        var content = await response.Content.ReadAsStringAsync();
        var users = JsonSerializer.Deserialize<List<User>>(content, new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        });

        users.Should().NotBeNull();
        users!.Count.Should().Be(2);
        users.Should().Contain(u => u.Username == "testuser1");
        users.Should().Contain(u => u.Username == "testuser2");
    }

    [Fact]
    public async Task GetUser_WithValidId_ShouldReturnUser()
    {
        // Act
        var response = await _client.GetAsync("/api/users/1");

        // Assert
        response.EnsureSuccessStatusCode();
        var content = await response.Content.ReadAsStringAsync();
        var user = JsonSerializer.Deserialize<User>(content, new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        });

        user.Should().NotBeNull();
        user!.Id.Should().Be("1");
        user.Username.Should().Be("testuser1");
    }

    [Fact]
    public async Task GetUser_WithInvalidId_ShouldReturnNotFound()
    {
        // Act
        var response = await _client.GetAsync("/api/users/999");

        // Assert
        response.StatusCode.Should().Be(System.Net.HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task CreateUser_WithValidData_ShouldReturnCreatedUser()
    {
        // Arrange
        var createRequest = new CreateUserRequest { Username = "newuser" };
        var content = TestHelpers.CreateJsonContent(createRequest);

        // Act
        var response = await _client.PostAsync("/api/users", content);

        // Assert
        response.EnsureSuccessStatusCode();
        var responseContent = await response.Content.ReadAsStringAsync();
        var user = JsonSerializer.Deserialize<User>(responseContent, new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        });

        user.Should().NotBeNull();
        user!.Username.Should().Be("newuser");
        user.Id.Should().NotBeNullOrEmpty();
    }

    [Fact]
    public async Task CreateUser_WithEmptyUsername_ShouldReturnBadRequest()
    {
        // Arrange
        var createRequest = new CreateUserRequest { Username = "" };
        var content = TestHelpers.CreateJsonContent(createRequest);

        // Act
        var response = await _client.PostAsync("/api/users", content);

        // Assert
        response.StatusCode.Should().Be(System.Net.HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task CreateUser_WithDuplicateUsername_ShouldReturnBadRequest()
    {
        // Arrange
        var createRequest = new CreateUserRequest { Username = "testuser1" };
        var content = TestHelpers.CreateJsonContent(createRequest);

        // Act
        var response = await _client.PostAsync("/api/users", content);

        // Assert
        response.StatusCode.Should().Be(System.Net.HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task CheckUserExists_WithExistingUsername_ShouldReturnTrue()
    {
        // Act
        var response = await _client.GetAsync("/api/users/exists/testuser1");

        // Assert
        response.EnsureSuccessStatusCode();
        var content = await response.Content.ReadAsStringAsync();
        var result = JsonSerializer.Deserialize<bool>(content);

        result.Should().BeTrue();
    }

    [Fact]
    public async Task CheckUserExists_WithNonExistingUsername_ShouldReturnFalse()
    {
        // Act
        var response = await _client.GetAsync("/api/users/exists/nonexistinguser");

        // Assert
        response.EnsureSuccessStatusCode();
        var content = await response.Content.ReadAsStringAsync();
        var result = JsonSerializer.Deserialize<bool>(content);

        result.Should().BeFalse();
    }
}

