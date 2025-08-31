using backend.Models;

namespace backend.Interfaces;

public interface IDataRepository
{
    List<User> Users { get; }
    List<Project> Projects { get; }
    List<Task> Tasks { get; }
    List<TimeLog> TimeLogs { get; }
    List<UserProject> UserProjects { get; }
}
