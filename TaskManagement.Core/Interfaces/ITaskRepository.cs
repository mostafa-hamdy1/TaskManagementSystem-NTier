using TaskManagement.Core.Entities;

namespace TaskManagement.Core.Interfaces;

public interface ITaskRepository
{
    IEnumerable<TaskItem> GetAll();

    IEnumerable<TaskItem> GetByStatus(bool isCompleted);

    IEnumerable<TaskItem> GetAllSortedByDueDate();

    TaskItem? GetById(int id);

    void Add(TaskItem task);

    void Update(TaskItem task);

    void Delete(int id);
}
