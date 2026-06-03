using TaskAssignment.Domain.Entity;

namespace TaskAssignment.Application.Interfaces
{
    public interface ITaskItemRepository
    {
        Task<IEnumerable<TaskItem>> GetAll();
        Task<TaskItem?> Add(TaskItem item);
        Task<int> Delete(int id);
        Task<TaskItem> Update(TaskItem item);
    }
}
