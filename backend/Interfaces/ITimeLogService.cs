using backend.Models;
using backend.Models.Requests;

namespace backend.Interfaces;

public interface ITimeLogService
{
    Task<IEnumerable<TimeLog>> GetTimeLogsAsync(string? userId = null, DateTime? date = null);
    Task<IEnumerable<TimeLog>> SearchTimeLogsAsync(SearchTimeLogRequest request);
    Task<IEnumerable<TimeLog>> GetTimelineDataAsync(DateTime date, string? userId = null);
    Task<TimeLog?> GetTimeLogByIdAsync(string id);
    Task<TimeLog> CreateTimeLogAsync(CreateTimeLogRequest request);
    Task<TimeLog?> UpdateTimeLogAsync(string id, UpdateTimeLogRequest request);
    Task<bool> DeleteTimeLogAsync(string id);
    Task<bool> BulkUpdateTimeLogsAsync(BulkUpdateTimeLogRequest request);
    Task<bool> BulkDeleteTimeLogsAsync(List<string> timeLogIds);
    Task<List<TimeLog>> SplitTimeLogAsync(SplitTimeLogRequest request);
    Task<TimeLog?> AssociateProjectTaskAsync(string id, string projectId, string taskId);
    Task<TimeLog?> SetAsWorkFromHomeAsync(string id, bool isWorkFromHome);
    Task<TimeLog?> RestartTimeLogAsync(string id);
}
