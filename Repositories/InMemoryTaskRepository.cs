using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using TaskService.Models;

namespace TaskService.Repositories
{
    public class InMemoryTaskRepository : ITaskRepository
    {
        private readonly ConcurrentDictionary<Guid, BaseTask> _tasks = new();

        public IEnumerable<BaseTask> GetAll() => _tasks.Values.ToList();

        public BaseTask? GetById(Guid id) =>
            _tasks.TryGetValue(id, out var task) ? task : null;

        public void Add(BaseTask task)
        {
            if (task == null) throw new ArgumentNullException(nameof(task));
            _tasks[task.Id] = task;
        }

        public void Update(BaseTask task)
        {
            if (task == null) throw new ArgumentNullException(nameof(task));
            _tasks[task.Id] = task;
        }
    }
}
