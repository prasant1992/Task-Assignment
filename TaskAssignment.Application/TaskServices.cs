using Microsoft.Extensions.Logging;
using TaskAssignment.Application.Dtos;
using TaskAssignment.Application.Interfaces;

namespace TaskAssignment.Application
{
    public class TaskServices
    {
        private readonly ITaskItemRepository _toDoItemRepository;
        private readonly ILogger<TaskServices> _logger;

        public TaskServices(ITaskItemRepository toDoItemRepository, ILogger<TaskServices> logger)
        {
            _toDoItemRepository = toDoItemRepository;
            _logger = logger;
        }

        public async Task<IEnumerable<TaskItemDto>> GetAllItems()
        {
            try
            {
                List<TaskItem> items =  (await _toDoItemRepository.GetAll()).ToList();
                return items.Select(i => new TaskItemDto
                {
                    Id = i.Id,
                    Title = i.Title,
                    Description = i.Description,
                    IsCompleted = i.IsCompleted,
                    CreatedAt = i.CreatedAt,
                    UpdatedAt = i.UpdatedAt
                }).ToList();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving all task items");
            }
           return new List<TaskItemDto>();
        }

      
        public async Task<TaskItem?> AddItem(TaskItemDto item)
        {           
            try
            {
                return await _toDoItemRepository.Add(new TaskItem
                {
                    Id = item.Id,
                    Title = item.Title,
                    Description = item.Description,
                    IsCompleted = item.IsCompleted,
                    CreatedAt = item.CreatedAt,
                    UpdatedAt = item.UpdatedAt
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error adding item to list");
            }
            return null;
        }

        public async Task<bool> DeleteItem(int id)
        {
            try
            {
                int totalRemoved = await _toDoItemRepository.Delete(id);
                if (totalRemoved > 0) return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error deleting item:{id}");
            }
            return false;
        }

        public async Task<TaskItem> UpdateItem(TaskItemDto item)
        {
            try
            {
                return await _toDoItemRepository.Update(new TaskItem
                {
                    Id = item.Id,
                    Title = item.Title,
                    Description = item.Description,
                    IsCompleted = item.IsCompleted,
                    CreatedAt = item.CreatedAt,
                    UpdatedAt = item.UpdatedAt
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error updating item:{item.Id}");
            }
            return null;
        }
    }
}
