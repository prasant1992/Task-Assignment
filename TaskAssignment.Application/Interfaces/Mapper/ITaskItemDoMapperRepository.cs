using TaskAssignment.Application.Dtos;
using TaskAssignment.Domain.Entity;

namespace TaskAssignment.Application.Interfaces.Mapper
{
    public interface ITaskItemDoMapperRepository
    {
        TaskItem TaskItemDtoToTaskItem(TaskItemDto dto);
        TaskItemDto TaskItemToTaskItemDto(TaskItem item);
    }
}
