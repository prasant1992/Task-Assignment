using TaskAssignment.Domain.Entity;
using TaskAssignment.InMemory.Db.Repository;

namespace TaskAssignment.Tests
{
    public class TaskItemRepositoryTests
    {
        [Test]
        public void Add_ShallReturnNewItemId_WhenCreatingNewEntity()
        {
            TaskItem input = new TaskItem
            {
                Title = "Test Item",
                Description = "This is a test item",
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            var repository = new TaskItemRepository();
            var result = repository.Add(input).Result;
            Assert.That(result.Id, Is.GreaterThan(0));
        }

        [Test]
        public void Add_ShallReturnNull_WhenCreatingUsingExistingEntity()
        {
            TaskItem item1 = new TaskItem
            {
                Id = 1,
                Title = "Test Item",
                Description = "This is a test item",
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            TaskItem item2 = new TaskItem
            {
                Id = 1,
                Title = "Test Item",
                Description = "This is a test item",
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            var repository = new TaskItemRepository();
            var result = repository.Add(item1).Result;
            var result2 = repository.Add(item2).Result;
            Assert.That(result2, Is.Null);
        }

        [Test]
        public void Delete_ShallReturnOne_WhenDeletingExistingEntity()
        {
            TaskItem item1 = new TaskItem
            {
                Title = "Test Item",
                Description = "This is a test item",
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };
            var repository = new TaskItemRepository();
            var result = repository.Add(item1).Result;
            var deleteResult = repository.Delete(result.Id).Result;
            Assert.That(deleteResult, Is.EqualTo(1));
        }

        [Test]
        public void Delete_ShallReturnZero_WhenDeletingNonExistingEntity()
        {
            TaskItem item1 = new TaskItem
            {
                Id = 1,
                Title = "Test Item",
                Description = "This is a test item",
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };
            var repository = new TaskItemRepository();
            var deleteResult = repository.Delete(1).Result;
            Assert.That(deleteResult, Is.EqualTo(0));
        }

        [Test]
        public void GetAll_ShallReturnAllItems_WhenItemsExist()
        {
            TaskItem item1 = new TaskItem
            {
                Title = "Test Item 1",
                Description = "This is a test item 1",
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };
            TaskItem item2 = new TaskItem
            {
                Title = "Test Item 2",
                Description = "This is a test item 2",
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };
            var repository = new TaskItemRepository();
            var result1 = repository.Add(item1).Result;
            var result2 = repository.Add(item2).Result;
            var allItems = repository.GetAll().Result;
            Assert.That(allItems.Count(), Is.EqualTo(2));
        }

        [Test]
        public void GetAll_ShallReturnOne_WhenAddingThenRemovingOne()
        {
            TaskItem item1 = new TaskItem
            {
                Title = "Test Item 1",
                Description = "This is a test item 1",
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };
            TaskItem item2 = new TaskItem
            {
                Title = "Test Item 2",
                Description = "This is a test item 2",
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };
            var repository = new TaskItemRepository();
            var result1 = repository.Add(item1).Result;
            var result2 = repository.Add(item2).Result;
            var deleteResult = repository.Delete(result1.Id).Result;
            var allItems = repository.GetAll().Result;
            Assert.That(allItems.Count(), Is.EqualTo(1));
        }
    }
}
