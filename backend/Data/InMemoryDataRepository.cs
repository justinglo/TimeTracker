using backend.Interfaces;
using backend.Models;

namespace backend.Data;

public class InMemoryDataRepository : IDataRepository
{
    private readonly List<User> _users;
    private readonly List<Project> _projects;
    private readonly List<Task> _tasks;
    private readonly List<TimeLog> _timeLogs;
    private readonly List<UserProjectAssociation> _userProjectAssociations;

    public InMemoryDataRepository()
    {
        _users = new List<User>
        {
            new User { Id = "1", Username = "justin", Email = "justin@company.com" },
            new User { Id = "2", Username = "jesu", Email = "jesu@company.com" },
            new User { Id = "3", Username = "xavier", Email = "xavier@company.com" }
        };

        _projects = new List<Project>
        {
            new Project { Id = "1", Name = "PR2-SystemOne", Description = "System One Project", CreatedBy = "1", CreatedAt = DateTime.UtcNow.AddDays(-5) },
            new Project { Id = "2", Name = "Mobile App Development", Description = "New iOS and Android application", CreatedBy = "1", CreatedAt = DateTime.UtcNow.AddDays(-3) },
            new Project { Id = "3", Name = "Database Migration", Description = "Migrate legacy database to new system", CreatedBy = "2", CreatedAt = DateTime.UtcNow.AddDays(-4) },
            new Project { Id = "4", Name = "API Integration", Description = "Integrate third-party payment API", CreatedBy = "3", CreatedAt = DateTime.UtcNow.AddDays(-2) },
            new Project { Id = "5", Name = "Justin's Special Project", Description = "Justin's unique project", CreatedBy = "1", CreatedAt = DateTime.UtcNow.AddDays(-1) }
        };

        _tasks = new List<Task>
        {
            new Task { Id = "1", ProjectId = "1", Title = "TK3195-Support", Description = "Support task for TK3195", Status = "InProgress", AssignedTo = "1", DueDate = DateTime.Today },
            new Task { Id = "2", ProjectId = "1", Title = "Implement Navigation", Description = "Build responsive navigation menu", Status = "Todo", AssignedTo = "1", DueDate = DateTime.Today.AddDays(1) },
            new Task { Id = "3", ProjectId = "2", Title = "Setup React Native", Description = "Project initialization and setup", Status = "Completed", AssignedTo = "1", DueDate = DateTime.Today.AddDays(-1) },
            new Task { Id = "4", ProjectId = "2", Title = "User Authentication", Description = "Implementing login/logout system", Status = "InProgress", AssignedTo = "1", DueDate = DateTime.Today.AddDays(1) },
            new Task { Id = "5", ProjectId = "3", Title = "Database Schema Design", Description = "Design new database structure", Status = "Todo", AssignedTo = "2", DueDate = DateTime.Today.AddDays(3) },
            new Task { Id = "6", ProjectId = "4", Title = "API Documentation", Description = "Reading API docs", Status = "InProgress", AssignedTo = "3", DueDate = DateTime.Today.AddDays(2) }
        };

        _timeLogs = new List<TimeLog>
        {
            new TimeLog 
            { 
                Id = "1", 
                UserId = "1", 
                Description = "SWPPP SE-0020 screen fixes",
                ProjectId = "1", 
                TaskId = "1", 
                Duration = 1.0m,
                StartTime = DateTime.Today.AddHours(19.5),
                EndTime = DateTime.Today.AddHours(20.5),
                Color = "#EF4444",
                Interval = "7:30 pm - 8:30 pm",
                Notes = "Working on screen fixes for SE-0020 module",
                Date = DateTime.Today,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow,
                Status = "active"
            },
            new TimeLog 
            { 
                Id = "2", 
                UserId = "1", 
                Description = "SWPPP team discussion",
                ProjectId = "1", 
                TaskId = "1", 
                Duration = 0.5m,
                StartTime = DateTime.Today.AddHours(19),
                EndTime = DateTime.Today.AddHours(19.5),
                Color = "#F59E0B",
                Interval = "7:00 pm - 7:30 pm",
                Notes = "Team sync meeting to discuss project progress",
                Date = DateTime.Today,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow,
                Status = "active"
            },
            new TimeLog 
            { 
                Id = "3", 
                UserId = "1", 
                Description = "SWPPP user registration",
                ProjectId = "1", 
                TaskId = "1", 
                Duration = 0.75m,
                StartTime = DateTime.Today.AddHours(18.25),
                EndTime = DateTime.Today.AddHours(19),
                Color = "#8B5CF6",
                Interval = "6:15 pm - 7:00 pm",
                Notes = "Implementing user registration functionality",
                Date = DateTime.Today,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow,
                Status = "active"
            },
            new TimeLog 
            { 
                Id = "4", 
                UserId = "1", 
                Description = "SWPPP code review, merge and refactor",
                ProjectId = "1", 
                TaskId = "1", 
                Duration = 0.75m,
                StartTime = DateTime.Today.AddHours(17.5),
                EndTime = DateTime.Today.AddHours(18.25),
                Color = "#EC4899",
                Interval = "5:30 pm - 6:15 pm",
                Notes = "Code review and merge operations for recent changes",
                Date = DateTime.Today,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow,
                Status = "active"
            }
        };

        _userProjectAssociations = new List<UserProjectAssociation>
        {
            new UserProjectAssociation { Id = "1", UserId = "1", ProjectId = "1" },
            new UserProjectAssociation { Id = "2", UserId = "1", ProjectId = "2" },
            new UserProjectAssociation { Id = "3", UserId = "1", ProjectId = "5" },
            new UserProjectAssociation { Id = "4", UserId = "2", ProjectId = "2" },
            new UserProjectAssociation { Id = "5", UserId = "2", ProjectId = "3" },
            new UserProjectAssociation { Id = "6", UserId = "3", ProjectId = "1" },
            new UserProjectAssociation { Id = "7", UserId = "3", ProjectId = "4" }
        };
    }

    public IEnumerable<User> GetUsers() => _users;
    public IEnumerable<Project> GetProjects() => _projects;
    public IEnumerable<Task> GetTasks() => _tasks;
    public IEnumerable<TimeLog> GetTimeLogs() => _timeLogs;
    public IEnumerable<UserProjectAssociation> GetUserProjectAssociations() => _userProjectAssociations;

    public void AddUser(User user) => _users.Add(user);
    public void AddProject(Project project) => _projects.Add(project);
    public void AddTask(Task task) => _tasks.Add(task);
    public void AddTimeLog(TimeLog timeLog) => _timeLogs.Add(timeLog);
    public void AddUserProjectAssociation(UserProjectAssociation association) => _userProjectAssociations.Add(association);

    public void UpdateUser(User user)
    {
        var existingUser = _users.FirstOrDefault(u => u.Id == user.Id);
        if (existingUser != null)
        {
            var index = _users.IndexOf(existingUser);
            _users[index] = user;
        }
    }

    public void UpdateProject(Project project)
    {
        var existingProject = _projects.FirstOrDefault(p => p.Id == project.Id);
        if (existingProject != null)
        {
            var index = _projects.IndexOf(existingProject);
            _projects[index] = project;
        }
    }

    public void UpdateTask(Task task)
    {
        var existingTask = _tasks.FirstOrDefault(t => t.Id == task.Id);
        if (existingTask != null)
        {
            var index = _tasks.IndexOf(existingTask);
            _tasks[index] = task;
        }
    }

    public void UpdateTimeLog(TimeLog timeLog)
    {
        var existingTimeLog = _timeLogs.FirstOrDefault(tl => tl.Id == timeLog.Id);
        if (existingTimeLog != null)
        {
            var index = _timeLogs.IndexOf(existingTimeLog);
            _timeLogs[index] = timeLog;
        }
    }

    public void RemoveUserProjectAssociation(string userId, string projectId)
    {
        var association = _userProjectAssociations.FirstOrDefault(a => a.UserId == userId && a.ProjectId == projectId);
        if (association != null)
        {
            _userProjectAssociations.Remove(association);
        }
    }
}
