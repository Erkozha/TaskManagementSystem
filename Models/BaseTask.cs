using System;

namespace TaskService.Models
{
    public abstract class BaseTask
    {
        public delegate void TaskCompletedHandler(object sender, EventArgs e);
        public event TaskCompletedHandler? OnTaskCompleted;

        public Guid Id { get; private set; }
        public DateTime CreatedAt { get; private set; }
        public string Title { get; set; }
        public bool IsCompleted { get; private set; }

        protected BaseTask(string title)
        {
            Id = Guid.NewGuid();
            CreatedAt = DateTime.UtcNow;
            Title = title;
            IsCompleted = false;
        }

        public virtual void CompleteTask()
        {
            if (!IsCompleted)
            {
                IsCompleted = true;
                OnTaskCompleted?.Invoke(this, EventArgs.Empty);
            }
        }
    }

    public class BugReportTask : BaseTask
    {
        public string SeverityLevel { get; set; }

        public BugReportTask(string title, string severityLevel) : base(title)
        {
            SeverityLevel = severityLevel;
        }
    }

    public class FeatureRequestTask : BaseTask
    {
        public int EstimatedHours { get; set; }

        public FeatureRequestTask(string title, int estimatedHours) : base(title)
        {
            EstimatedHours = estimatedHours;
        }
    }
}
