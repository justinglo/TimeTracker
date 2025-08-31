using backend.Interfaces;

namespace backend.Services;

public abstract class BaseService
{
    protected readonly IDataRepository _dataRepository;

    protected BaseService(IDataRepository dataRepository)
    {
        _dataRepository = dataRepository;
    }

    protected static async Task<T> WrapAsync<T>(T result)
    {
        return await Task.FromResult(result);
    }

    protected static void ValidateRequiredString(string value, string fieldName)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new ArgumentException($"{fieldName} cannot be empty");
    }

    protected static void ValidatePositiveNumber(double value, string fieldName)
    {
        if (value <= 0)
            throw new ArgumentException($"{fieldName} must be greater than 0");
    }

    protected bool UserExists(string userId)
    {
        return _dataRepository.Users.Any(u => u.Id == userId);
    }

    protected bool ProjectExists(string projectId)
    {
        return _dataRepository.Projects.Any(p => p.Id == projectId);
    }

    protected bool TaskExists(string taskId)
    {
        return _dataRepository.Tasks.Any(t => t.Id == taskId);
    }

    protected static string GenerateId()
    {
        return Guid.NewGuid().ToString();
    }

    protected static DateTime GetCurrentUtcTime()
    {
        return DateTime.UtcNow;
    }
}
