using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Project.Application.DTOs;

namespace Project.Application.Interfaces;

public interface ITaskService
{
    Task<IEnumerable<TaskDto>> GetTasksAsync();

    Task<TaskDto> CreateTaskAsync(CreateTaskRequest request);

    Task CompleteTaskAsync(Guid id);
}