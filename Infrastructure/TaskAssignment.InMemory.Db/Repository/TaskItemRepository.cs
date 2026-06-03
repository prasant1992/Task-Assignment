using TaskAssignment.Domain.Entity;
using TaskAssignment.Application.Interfaces;
using TaskAssignment.InMemory.Db.Entities;

namespace TaskAssignment.InMemory.Db.Repository
{
    public class TaskItemRepository : ITaskItemRepository
    {
        private readonly List<TaskItemEntity> _items = new();
        public async Task<TaskItem?> Add(TaskItem item)
        {
            if(_items.FirstOrDefault(x => x.Id == item.Id) is not null)
                return null;

            item.Id = GetNextId();
            _items.Add(new TaskItemEntity{
                Id = item.Id,
                Title = item.Title,
                Description = item.Description,
                IsCompleted = item.IsCompleted,
                CreatedAt = item.CreatedAt,
                UpdatedAt = item.UpdatedAt
            });
            return item;
        }

        public async Task<int> Delete(int id)
        {
           return _items.RemoveAll(i => i.Id == id); 
        }

        public async Task<IEnumerable<TaskItem>> GetAll()
        {
            return _items.Select(i => new TaskItem{
                Id = i.Id,
                Title = i.Title,
                Description = i.Description,
                IsCompleted = i.IsCompleted,
                CreatedAt = i.CreatedAt,
                UpdatedAt = i.UpdatedAt
            }).ToList();
        }

        private int GetNextId()
        {
            if (_items.Count == 0) return 1;
            return _items.Max(i => i.Id) + 1;
        }
    }
}
