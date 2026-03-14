using Microsoft.AspNetCore.Mvc;
using TaskService.Models;
using TaskService.Models.DTOs;
using TaskService.Repositories;
using TaskService.Services;

namespace TaskService.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TasksController : ControllerBase
    {
        private readonly ITaskRepository _taskRepository;
        private readonly ILogger<TasksController> _logger;

        public TasksController(ITaskRepository taskRepository, ILogger<TasksController> logger)
        {
            _taskRepository = taskRepository;
            _logger = logger;
        }

        [HttpGet]
        public ActionResult<IEnumerable<TaskDto>> GetAllTasks()
        {
            var tasks = _taskRepository.GetAll().Select(task => new TaskDto
            {
                Id = task.Id,
                Title = task.Title,
                CreatedAt = task.CreatedAt,
                IsCompleted = task.IsCompleted,
                TaskType = task.GetType().Name,
                SeverityLevel = (task as BugReportTask)?.SeverityLevel,
                EstimatedHours = (task as FeatureRequestTask)?.EstimatedHours
            });

            return Ok(tasks);
        }

        [HttpPost("bug")]
        public ActionResult<Guid> CreateBugReport([FromBody] CreateBugReportDto dto)
        {
            var bugTask = new BugReportTask(dto.Title, dto.SeverityLevel);
            bugTask.OnTaskCompleted += (sender, e) =>
            {
                _logger.LogInformation($"Багрепорт {bugTask.Title} был завершен!");
            };

            _taskRepository.Add(bugTask);
            return CreatedAtAction(nameof(GetAllTasks), new { id = bugTask.Id }, bugTask.Id);
        }

        [HttpPost("feature")]
        public ActionResult<Guid> CreateFeatureRequest([FromBody] CreateFeatureRequestDto dto)
        {
            var featureTask = new FeatureRequestTask(dto.Title, dto.EstimatedHours);
            featureTask.OnTaskCompleted += (sender, e) =>
            {
                _logger.LogInformation($"Запрос функции {featureTask.Title} был завершен!");
            };

            _taskRepository.Add(featureTask);
            return CreatedAtAction(nameof(GetAllTasks), new { id = featureTask.Id }, featureTask.Id);
        }

        [HttpPut("{id}/complete")]
        public IActionResult CompleteTask(Guid id)
        {
            var task = _taskRepository.GetById(id);
            if (task == null)
                return NotFound($"Задача с ID {id} не найдена");

            task.CompleteTask();
            _taskRepository.Update(task);
            return NoContent();
        }

        [HttpGet("filtered-stats")]
        public ActionResult<object> GetFilteredStats()
        {
            var tasks = _taskRepository.GetAll();
            var (highSeverityBugs, totalEstimatedHours) = TaskFilterService.FilterTasks(tasks);

            return Ok(new
            {
                HighSeverityBugs = highSeverityBugs.Select(b => new
                {
                    b.Id,
                    b.Title,
                    b.CreatedAt,
                    b.SeverityLevel
                }),
                TotalEstimatedHours = totalEstimatedHours
            });
        }
    }
}
