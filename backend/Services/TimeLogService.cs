using backend.Interfaces;
using backend.Models;
using backend.Models.Requests;
using backend.Utilities;

namespace backend.Services;

public class TimeLogService : BaseService, ITimeLogService
{
    public TimeLogService(IDataRepository dataRepository) : base(dataRepository)
    {
    }

    public async Task<IEnumerable<TimeLog>> GetTimeLogsAsync(string? userId = null, DateTime? date = null)
    {
        return await WrapAsync(() =>
        {
            var timeLogs = DataRepository.GetTimeLogs();
            
            if (!string.IsNullOrEmpty(userId))
                timeLogs = timeLogs.Where(tl => tl.UserId == userId);
            
            if (date.HasValue)
                timeLogs = timeLogs.Where(tl => tl.Date.Date == date.Value.Date);
            
            return timeLogs.Where(tl => tl.Status == "active");
        });
    }

    public async Task<IEnumerable<TimeLog>> SearchTimeLogsAsync(SearchTimeLogRequest request)
    {
        return await WrapAsync(() =>
        {
            var timeLogs = DataRepository.GetTimeLogs().Where(tl => tl.Status == "active");

            if (!string.IsNullOrEmpty(request.Query))
            {
                var query = request.Query.ToLower();
                timeLogs = timeLogs.Where(tl => 
                    tl.Description.ToLower().Contains(query) ||
                    tl.Notes.ToLower().Contains(query));
            }

            if (!string.IsNullOrEmpty(request.UserId))
                timeLogs = timeLogs.Where(tl => tl.UserId == request.UserId);

            if (!string.IsNullOrEmpty(request.ProjectId))
                timeLogs = timeLogs.Where(tl => tl.ProjectId == request.ProjectId);

            if (!string.IsNullOrEmpty(request.TaskId))
                timeLogs = timeLogs.Where(tl => tl.TaskId == request.TaskId);

            if (request.StartDate.HasValue)
                timeLogs = timeLogs.Where(tl => tl.Date >= request.StartDate.Value);

            if (request.EndDate.HasValue)
                timeLogs = timeLogs.Where(tl => tl.Date <= request.EndDate.Value);

            if (request.IsWorkFromHome.HasValue)
                timeLogs = timeLogs.Where(tl => tl.IsWorkFromHome == request.IsWorkFromHome.Value);

            return timeLogs.Skip((request.Page - 1) * request.PageSize).Take(request.PageSize);
        });
    }

    public async Task<IEnumerable<TimeLog>> GetTimelineDataAsync(DateTime date, string? userId = null)
    {
        return await WrapAsync(() =>
        {
            var timeLogs = DataRepository.GetTimeLogs()
                .Where(tl => tl.Date.Date == date.Date && tl.Status == "active");

            if (!string.IsNullOrEmpty(userId))
                timeLogs = timeLogs.Where(tl => tl.UserId == userId);

            return timeLogs.OrderBy(tl => tl.StartTime);
        });
    }

    public async Task<TimeLog?> GetTimeLogByIdAsync(string id)
    {
        return await WrapAsync(() =>
        {
            var timeLog = DataRepository.GetTimeLogs().FirstOrDefault(tl => tl.Id == id && tl.Status == "active");
            return timeLog;
        });
    }

    public async Task<TimeLog> CreateTimeLogAsync(CreateTimeLogRequest request)
    {
        return await WrapAsync(() =>
        {
            ValidationUtilities.ValidateRequired(request.UserId, nameof(request.UserId));
            ValidationUtilities.ValidateRequired(request.Description, nameof(request.Description));
            ValidationUtilities.ValidateRequired(request.ProjectId, nameof(request.ProjectId));
            ValidationUtilities.ValidateRequired(request.TaskId, nameof(request.TaskId));

            if (request.Duration <= 0)
                throw new ArgumentException("Duration must be greater than 0");

            if (request.StartTime >= request.EndTime)
                throw new ArgumentException("Start time must be before end time");

            var timeLog = new TimeLog
            {
                Id = Guid.NewGuid().ToString(),
                UserId = request.UserId,
                Description = request.Description,
                ProjectId = request.ProjectId,
                TaskId = request.TaskId,
                Duration = request.Duration,
                StartTime = request.StartTime,
                EndTime = request.EndTime,
                Color = request.Color,
                Notes = request.Notes,
                Date = request.Date,
                IsWorkFromHome = request.IsWorkFromHome,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow,
                Status = "active"
            };

            // Generate interval string
            timeLog.Interval = $"{request.StartTime:hh:mm tt} - {request.EndTime:hh:mm tt}";

            DataRepository.AddTimeLog(timeLog);
            return timeLog;
        });
    }

    public async Task<TimeLog?> UpdateTimeLogAsync(string id, UpdateTimeLogRequest request)
    {
        return await WrapAsync(() =>
        {
            var timeLog = DataRepository.GetTimeLogs().FirstOrDefault(tl => tl.Id == id && tl.Status == "active");
            if (timeLog == null)
                return null;

            ValidationUtilities.ValidateRequired(request.Description, nameof(request.Description));
            ValidationUtilities.ValidateRequired(request.ProjectId, nameof(request.ProjectId));
            ValidationUtilities.ValidateRequired(request.TaskId, nameof(request.TaskId));

            if (request.Duration <= 0)
                throw new ArgumentException("Duration must be greater than 0");

            if (request.StartTime >= request.EndTime)
                throw new ArgumentException("Start time must be before end time");

            timeLog.Description = request.Description;
            timeLog.ProjectId = request.ProjectId;
            timeLog.TaskId = request.TaskId;
            timeLog.Duration = request.Duration;
            timeLog.StartTime = request.StartTime;
            timeLog.EndTime = request.EndTime;
            timeLog.Color = request.Color;
            timeLog.Notes = request.Notes;
            timeLog.IsWorkFromHome = request.IsWorkFromHome;
            timeLog.UpdatedAt = DateTime.UtcNow;

            // Update interval string
            timeLog.Interval = $"{request.StartTime:hh:mm tt} - {request.EndTime:hh:mm tt}";

            DataRepository.UpdateTimeLog(timeLog);
            return timeLog;
        });
    }

    public async Task<bool> DeleteTimeLogAsync(string id)
    {
        return await WrapAsync(() =>
        {
            var timeLog = DataRepository.GetTimeLogs().FirstOrDefault(tl => tl.Id == id && tl.Status == "active");
            if (timeLog == null)
                return false;

            timeLog.Status = "deleted";
            timeLog.UpdatedAt = DateTime.UtcNow;
            DataRepository.UpdateTimeLog(timeLog);
            return true;
        });
    }

    public async Task<bool> BulkUpdateTimeLogsAsync(BulkUpdateTimeLogRequest request)
    {
        return await WrapAsync(() =>
        {
            var timeLogs = DataRepository.GetTimeLogs()
                .Where(tl => request.TimeLogIds.Contains(tl.Id) && tl.Status == "active")
                .ToList();

            foreach (var timeLog in timeLogs)
            {
                if (!string.IsNullOrEmpty(request.ProjectId))
                    timeLog.ProjectId = request.ProjectId;
                
                if (!string.IsNullOrEmpty(request.TaskId))
                    timeLog.TaskId = request.TaskId;
                
                if (!string.IsNullOrEmpty(request.Color))
                    timeLog.Color = request.Color;
                
                if (request.IsWorkFromHome.HasValue)
                    timeLog.IsWorkFromHome = request.IsWorkFromHome.Value;

                timeLog.UpdatedAt = DateTime.UtcNow;
                DataRepository.UpdateTimeLog(timeLog);
            }

            return true;
        });
    }

    public async Task<bool> BulkDeleteTimeLogsAsync(List<string> timeLogIds)
    {
        return await WrapAsync(() =>
        {
            var timeLogs = DataRepository.GetTimeLogs()
                .Where(tl => timeLogIds.Contains(tl.Id) && tl.Status == "active")
                .ToList();

            foreach (var timeLog in timeLogs)
            {
                timeLog.Status = "deleted";
                timeLog.UpdatedAt = DateTime.UtcNow;
                DataRepository.UpdateTimeLog(timeLog);
            }

            return true;
        });
    }

    public async Task<List<TimeLog>> SplitTimeLogAsync(SplitTimeLogRequest request)
    {
        return await WrapAsync(() =>
        {
            var originalTimeLog = DataRepository.GetTimeLogs().FirstOrDefault(tl => tl.Id == request.TimeLogId && tl.Status == "active");
            if (originalTimeLog == null)
                throw new ArgumentException("Time log not found");

            // Mark original as deleted
            originalTimeLog.Status = "deleted";
            originalTimeLog.UpdatedAt = DateTime.UtcNow;
            DataRepository.UpdateTimeLog(originalTimeLog);

            var newTimeLogs = new List<TimeLog>();

            foreach (var split in request.Splits)
            {
                var newTimeLog = new TimeLog
                {
                    Id = Guid.NewGuid().ToString(),
                    UserId = originalTimeLog.UserId,
                    Description = split.Description,
                    ProjectId = split.ProjectId,
                    TaskId = split.TaskId,
                    Duration = split.Duration,
                    StartTime = split.StartTime,
                    EndTime = split.EndTime,
                    Color = split.Color,
                    Notes = split.Notes,
                    Date = originalTimeLog.Date,
                    IsWorkFromHome = originalTimeLog.IsWorkFromHome,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow,
                    Status = "active"
                };

                newTimeLog.Interval = $"{split.StartTime:hh:mm tt} - {split.EndTime:hh:mm tt}";
                DataRepository.AddTimeLog(newTimeLog);
                newTimeLogs.Add(newTimeLog);
            }

            return newTimeLogs;
        });
    }

    public async Task<TimeLog?> AssociateProjectTaskAsync(string id, string projectId, string taskId)
    {
        return await WrapAsync(() =>
        {
            var timeLog = DataRepository.GetTimeLogs().FirstOrDefault(tl => tl.Id == id && tl.Status == "active");
            if (timeLog == null)
                return null;

            timeLog.ProjectId = projectId;
            timeLog.TaskId = taskId;
            timeLog.UpdatedAt = DateTime.UtcNow;

            DataRepository.UpdateTimeLog(timeLog);
            return timeLog;
        });
    }

    public async Task<TimeLog?> SetAsWorkFromHomeAsync(string id, bool isWorkFromHome)
    {
        return await WrapAsync(() =>
        {
            var timeLog = DataRepository.GetTimeLogs().FirstOrDefault(tl => tl.Id == id && tl.Status == "active");
            if (timeLog == null)
                return null;

            timeLog.IsWorkFromHome = isWorkFromHome;
            timeLog.UpdatedAt = DateTime.UtcNow;

            DataRepository.UpdateTimeLog(timeLog);
            return timeLog;
        });
    }

    public async Task<TimeLog?> RestartTimeLogAsync(string id)
    {
        return await WrapAsync(() =>
        {
            var timeLog = DataRepository.GetTimeLogs().FirstOrDefault(tl => tl.Id == id && tl.Status == "active");
            if (timeLog == null)
                return null;

            // Create a new time log with the same details but new start/end times
            var newTimeLog = new TimeLog
            {
                Id = Guid.NewGuid().ToString(),
                UserId = timeLog.UserId,
                Description = timeLog.Description,
                ProjectId = timeLog.ProjectId,
                TaskId = timeLog.TaskId,
                Duration = timeLog.Duration,
                StartTime = DateTime.Now,
                EndTime = DateTime.Now.AddHours((double)timeLog.Duration),
                Color = timeLog.Color,
                Notes = timeLog.Notes,
                Date = DateTime.Today,
                IsWorkFromHome = timeLog.IsWorkFromHome,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow,
                Status = "active"
            };

            newTimeLog.Interval = $"{newTimeLog.StartTime:hh:mm tt} - {newTimeLog.EndTime:hh:mm tt}";
            DataRepository.AddTimeLog(newTimeLog);
            return newTimeLog;
        });
    }
}
