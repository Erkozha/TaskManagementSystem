using System;
using System.Collections.Generic;
using System.Linq;
using TaskService.Models;

namespace TaskService.Services
{
    public static class TaskFilterService
    {
        public static (List<BugReportTask> HighSeverityBugs, int TotalEstimatedHours) FilterTasks(
            IEnumerable<BaseTask> tasks)
        {
            var highSeverityBugs = tasks
                .OfType<BugReportTask>()
                .Where(b => !b.IsCompleted && b.SeverityLevel?.ToLower() == "high")
                .OrderByDescending(b => b.CreatedAt)
                .ToList();

            var totalEstimatedHours = tasks
                .OfType<FeatureRequestTask>()
                .Where(f => !f.IsCompleted)
                .Sum(f => f.EstimatedHours);

            return (highSeverityBugs, totalEstimatedHours);
        }
    }
}
