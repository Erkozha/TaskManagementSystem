using System;
using System.Collections.Generic;
using TaskService.Models;

namespace TaskService.Repositories
{
    public interface ITaskRepository
    {
        IEnumerable<BaseTask> GetAll();
        BaseTask? GetById(Guid id);
        void Add(BaseTask task);
        void Update(BaseTask task);
    }
}
