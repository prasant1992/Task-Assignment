using Microsoft.Extensions.Logging;
using TaskAssignment.Application.Dtos;
using TaskAssignment.Application.Interfaces;
using TaskAssignment.Application.Interfaces.Mapper;
using TaskAssignment.Domain.Entity;

namespace TaskAssignment.Application
{
    public class TaskServices
    {
        private readonly ITaskItemRepository _toDoItemRepository;
        private readonly ITaskItemDoMapperRepository _toItemDoMapperRepository;
        private readonly ILogger<TaskServices> _logger;

        public TaskServices(ITaskItemRepository toDoItemRepository, ILogger<TaskServices> logger, ITaskItemDoMapperRepository toItemDoMapperRepository)
        {
            _toDoItemRepository = toDoItemRepository;
            _logger = logger;
            _toItemDoMapperRepository = toItemDoMapperRepository;
        }

        public async Task<IEnumerable<TaskItem>> GetAllToDoItems()
        {
            try
            {
                return await _toDoItemRepository.GetAll();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving all ToDo items");
            }
           return Enumerable.Empty<TaskItem>();
        }

      
        public async Task<TaskItem?> AddToDoItem(TaskItemDto item)
        {           
            try
            {
                return await _toDoItemRepository.Add(_toItemDoMapperRepository.TaskItemDtoToTaskItem(item));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error adding item to list");
            }
            return null;
        }

        public async Task<bool> DeleteToDoItem(int id)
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
    }
}
