using System;

namespace TaskService.Models.DTOs
{
    public record TaskDto
    {
        public Guid Id { get; init; }
        public string Title { get; init; } = string.Empty;
        public DateTime CreatedAt { get; init; }
        public bool IsCompleted { get; init; }
        public string TaskType { get; init; } = string.Empty;
        public string? SeverityLevel { get; init; }
        public int? EstimatedHours { get; init; }
    }

    public record CreateBugReportDto(string Title, string SeverityLevel);
    public record CreateFeatureRequestDto(string Title, int EstimatedHours);
    public record CompleteTaskDto(Guid Id);
}
