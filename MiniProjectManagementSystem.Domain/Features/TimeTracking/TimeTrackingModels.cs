using MiniProjectManagementSystem.Shared;

namespace MiniProjectManagementSystem.Domain.Features.TimeTracking;

public class TimeTrackingModels
{
    public class TimeLogDto
    {
        public int Id { get; set; }
        public int TaskId { get; set; }
        public string TaskTitle { get; set; } = string.Empty;
        public int UserId { get; set; }
        public string UserName { get; set; } = string.Empty;
        public DateOnly LogDate { get; set; }
        public decimal HoursWorked { get; set; }
        public string? Description { get; set; }
    }

    public class CreateTimeLogRequest
    {
        public int TaskId { get; set; }
        public int UserId { get; set; }
        public DateOnly LogDate { get; set; }
        public decimal HoursWorked { get; set; }
        public string? Description { get; set; }
    }

    public class CreateTimeLogResponse : BaseResponse<TimeLogDto> { }

    public class UpdateTimeLogRequest
    {
        public int Id { get; set; }
        public DateOnly LogDate { get; set; }
        public decimal HoursWorked { get; set; }
        public string? Description { get; set; }
    }

    public class UpdateTimeLogResponse : BaseResponse<TimeLogDto> { }

    public class DeleteTimeLogRequest
    {
        public int Id { get; set; }
    }

    public class DeleteTimeLogResponse : BaseResponse { }

    public class TimeLogListResponse : BaseResponse<List<TimeLogDto>> { }
}
