using Microsoft.AspNetCore.Mvc;
using backend.Interfaces;
using backend.Models;
using backend.Models.Requests;

namespace backend.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TimeLogsController : ControllerBase
{
    private readonly ITimeLogService _timeLogService;

    public TimeLogsController(ITimeLogService timeLogService)
    {
        _timeLogService = timeLogService;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<TimeLog>>> GetTimeLogs(
        [FromQuery] string? userId = null,
        [FromQuery] DateTime? date = null)
    {
        try
        {
            var timeLogs = await _timeLogService.GetTimeLogsAsync(userId, date);
            return Ok(timeLogs);
        }
        catch (Exception ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    [HttpGet("search")]
    public async Task<ActionResult<IEnumerable<TimeLog>>> SearchTimeLogs([FromQuery] SearchTimeLogRequest request)
    {
        try
        {
            var timeLogs = await _timeLogService.SearchTimeLogsAsync(request);
            return Ok(timeLogs);
        }
        catch (Exception ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    [HttpGet("timeline/{date:datetime}")]
    public async Task<ActionResult<IEnumerable<TimeLog>>> GetTimelineData(DateTime date, [FromQuery] string? userId = null)
    {
        try
        {
            var timeLogs = await _timeLogService.GetTimelineDataAsync(date, userId);
            return Ok(timeLogs);
        }
        catch (Exception ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<TimeLog>> GetTimeLog(string id)
    {
        try
        {
            var timeLog = await _timeLogService.GetTimeLogByIdAsync(id);
            if (timeLog == null)
                return NotFound();

            return Ok(timeLog);
        }
        catch (Exception ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    [HttpPost]
    public async Task<ActionResult<TimeLog>> CreateTimeLog([FromBody] CreateTimeLogRequest request)
    {
        try
        {
            var timeLog = await _timeLogService.CreateTimeLogAsync(request);
            return CreatedAtAction(nameof(GetTimeLog), new { id = timeLog.Id }, timeLog);
        }
        catch (Exception ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<TimeLog>> UpdateTimeLog(string id, [FromBody] UpdateTimeLogRequest request)
    {
        try
        {
            var timeLog = await _timeLogService.UpdateTimeLogAsync(id, request);
            if (timeLog == null)
                return NotFound();

            return Ok(timeLog);
        }
        catch (Exception ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult> DeleteTimeLog(string id)
    {
        try
        {
            var success = await _timeLogService.DeleteTimeLogAsync(id);
            if (!success)
                return NotFound();

            return NoContent();
        }
        catch (Exception ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    [HttpPost("bulk-update")]
    public async Task<ActionResult> BulkUpdateTimeLogs([FromBody] BulkUpdateTimeLogRequest request)
    {
        try
        {
            var success = await _timeLogService.BulkUpdateTimeLogsAsync(request);
            return Ok(new { success, message = "Bulk update completed" });
        }
        catch (Exception ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    [HttpDelete("bulk-delete")]
    public async Task<ActionResult> BulkDeleteTimeLogs([FromBody] List<string> timeLogIds)
    {
        try
        {
            var success = await _timeLogService.BulkDeleteTimeLogsAsync(timeLogIds);
            return Ok(new { success, message = "Bulk delete completed" });
        }
        catch (Exception ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    [HttpPost("split")]
    public async Task<ActionResult<List<TimeLog>>> SplitTimeLog([FromBody] SplitTimeLogRequest request)
    {
        try
        {
            var timeLogs = await _timeLogService.SplitTimeLogAsync(request);
            return Ok(timeLogs);
        }
        catch (Exception ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    [HttpPost("{id}/associate")]
    public async Task<ActionResult<TimeLog>> AssociateProjectTask(string id, [FromBody] AssociateProjectTaskRequest request)
    {
        try
        {
            var timeLog = await _timeLogService.AssociateProjectTaskAsync(id, request.ProjectId, request.TaskId);
            if (timeLog == null)
                return NotFound();

            return Ok(timeLog);
        }
        catch (Exception ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    [HttpPost("{id}/set-wfh")]
    public async Task<ActionResult<TimeLog>> SetAsWorkFromHome(string id, [FromBody] SetWorkFromHomeRequest request)
    {
        try
        {
            var timeLog = await _timeLogService.SetAsWorkFromHomeAsync(id, request.IsWorkFromHome);
            if (timeLog == null)
                return NotFound();

            return Ok(timeLog);
        }
        catch (Exception ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    [HttpPost("{id}/restart")]
    public async Task<ActionResult<TimeLog>> RestartTimeLog(string id)
    {
        try
        {
            var timeLog = await _timeLogService.RestartTimeLogAsync(id);
            if (timeLog == null)
                return NotFound();

            return Ok(timeLog);
        }
        catch (Exception ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }
}

public class AssociateProjectTaskRequest
{
    public string ProjectId { get; set; } = string.Empty;
    public string TaskId { get; set; } = string.Empty;
}

public class SetWorkFromHomeRequest
{
    public bool IsWorkFromHome { get; set; }
}
