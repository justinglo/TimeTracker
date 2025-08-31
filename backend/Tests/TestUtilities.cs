using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using backend.Data;
using backend.Interfaces;
using backend.Services;
using System.Text.Json;
using System.Text;

namespace backend.Tests;

public class TestWebApplicationFactory : WebApplicationFactory<Program>
{
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.ConfigureServices(services =>
        {
            // Replace the real data repository with a test one
            var descriptor = services.SingleOrDefault(
                d => d.ServiceType == typeof(IDataRepository));
            
            if (descriptor != null)
            {
                services.Remove(descriptor);
            }
            
            services.AddSingleton<IDataRepository, TestDataRepository>();
        });
    }
}

public class TestDataRepository : IDataRepository
{
    private readonly List<User> _users = new();
    private readonly List<Project> _projects = new();
    private readonly List<Task> _tasks = new();
    private readonly List<TimeLog> _timeLogs = new();
    private readonly List<UserProjectAssociation> _associations = new();

    public TestDataRepository()
    {
        // Initialize with test data
        InitializeTestData();
    }

    private void InitializeTestData()
    {
        // Add test users
        _users.AddRange(new List<User>
        {
            new User { Id = "1", Username = "testuser1", CreatedAt = DateTime.UtcNow },
            new User { Id = "2", Username = "testuser2", CreatedAt = DateTime.UtcNow }
        });

        // Add test projects
        _projects.AddRange(new List<Project>
        {
            new Project { Id = "1", Name = "Test Project 1", Description = "Test Description 1", CreatedBy = "1", CreatedAt = DateTime.UtcNow },
            new Project { Id = "2", Name = "Test Project 2", Description = "Test Description 2", CreatedBy = "1", CreatedAt = DateTime.UtcNow }
        });

        // Add test tasks
        _tasks.AddRange(new List<Task>
        {
            new Task { Id = "1", ProjectId = "1", Title = "Test Task 1", Description = "Test Task Description 1", Status = "Todo", AssignedTo = "1", DueDate = DateTime.Today },
            new Task { Id = "2", ProjectId = "1", Title = "Test Task 2", Description = "Test Task Description 2", Status = "InProgress", AssignedTo = "1", DueDate = DateTime.Today.AddDays(1) }
        });

        // Add test time logs
        _timeLogs.AddRange(new List<TimeLog>
        {
            new TimeLog 
            { 
                Id = "1", 
                UserId = "1", 
                Description = "Test Time Log 1",
                ProjectId = "1", 
                TaskId = "1", 
                Duration = 2.0m,
                StartTime = DateTime.Today.AddHours(9),
                EndTime = DateTime.Today.AddHours(11),
                Color = "#3B82F6",
                Interval = "9:00 am - 11:00 am",
                Notes = "Test notes",
                Date = DateTime.Today,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow,
                IsWorkFromHome = false,
                Status = "active"
            }
        });

        // Add test associations
        _associations.AddRange(new List<UserProjectAssociation>
        {
            new UserProjectAssociation { UserId = "1", ProjectId = "1" },
            new UserProjectAssociation { UserId = "1", ProjectId = "2" }
        });
    }

    // User methods
    public IEnumerable<User> GetAllUsers() => _users;
    public User? GetUserById(string id) => _users.FirstOrDefault(u => u.Id == id);
    public User? GetUserByUsername(string username) => _users.FirstOrDefault(u => u.Username == username);
    public void AddUser(User user) => _users.Add(user);
    public void UpdateUser(User user)
    {
        var index = _users.FindIndex(u => u.Id == user.Id);
        if (index != -1)
            _users[index] = user;
    }
    public void DeleteUser(string id) => _users.RemoveAll(u => u.Id == id);

    // Project methods
    public IEnumerable<Project> GetAllProjects() => _projects;
    public Project? GetProjectById(string id) => _projects.FirstOrDefault(p => p.Id == id);
    public void AddProject(Project project) => _projects.Add(project);
    public void UpdateProject(Project project)
    {
        var index = _projects.FindIndex(p => p.Id == project.Id);
        if (index != -1)
            _projects[index] = project;
    }
    public void DeleteProject(string id) => _projects.RemoveAll(p => p.Id == id);

    // Task methods
    public IEnumerable<Task> GetAllTasks() => _tasks;
    public Task? GetTaskById(string id) => _tasks.FirstOrDefault(t => t.Id == id);
    public void AddTask(Task task) => _tasks.Add(task);
    public void UpdateTask(Task task)
    {
        var index = _tasks.FindIndex(t => t.Id == task.Id);
        if (index != -1)
            _tasks[index] = task;
    }
    public void DeleteTask(string id) => _tasks.RemoveAll(t => t.Id == id);

    // TimeLog methods
    public IEnumerable<TimeLog> GetAllTimeLogs() => _timeLogs;
    public TimeLog? GetTimeLogById(string id) => _timeLogs.FirstOrDefault(t => t.Id == id);
    public void AddTimeLog(TimeLog timeLog) => _timeLogs.Add(timeLog);
    public void UpdateTimeLog(TimeLog timeLog)
    {
        var index = _timeLogs.FindIndex(t => t.Id == timeLog.Id);
        if (index != -1)
            _timeLogs[index] = timeLog;
    }
    public void DeleteTimeLog(string id) => _timeLogs.RemoveAll(t => t.Id == id);

    // Association methods
    public IEnumerable<UserProjectAssociation> GetAllAssociations() => _associations;
    public void AddAssociation(UserProjectAssociation association) => _associations.Add(association);
    public void RemoveAssociation(string userId, string projectId) => 
        _associations.RemoveAll(a => a.UserId == userId && a.ProjectId == projectId);
}

public static class TestHelpers
{
    public static StringContent CreateJsonContent<T>(T obj)
    {
        var json = JsonSerializer.Serialize(obj);
        return new StringContent(json, Encoding.UTF8, "application/json");
    }

    public static async Task<T?> DeserializeResponse<T>(HttpResponseMessage response)
    {
        var content = await response.Content.ReadAsStringAsync();
        return JsonSerializer.Deserialize<T>(content, new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        });
    }
}

