using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project.Application.DTOs;

public record TaskDto
(
    Guid Id,
    string Title,
    string Description,
    bool IsCompleted,
    DateTime CreatedAt
);

public record CreateTaskRequest
(
    string Title,
    string Description
);
