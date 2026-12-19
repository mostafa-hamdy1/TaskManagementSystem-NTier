using Microsoft.EntityFrameworkCore;
using TaskManagement.Core.Entities;
using TaskManagement.Core.Interfaces;
using TaskManagement.Infrastructure.Data;

namespace TaskManagement.Infrastructure.Repositories;

public class TaskRepository : ITaskRepository
{
    private readonly AppDbContext _context;

    public TaskRepository(AppDbContext context)
    {
        _context = context;
    }

    public IEnumerable<TaskItem> GetAll()
    {
        return _context.Tasks.AsNoTracking().ToList();
    }

    public IEnumerable<TaskItem> GetByStatus(bool isCompleted)
    {
        return _context.Tasks
            .AsNoTracking()
            .Where(task => task.IsCompleted == isCompleted)
            .ToList();
    }

    public IEnumerable<TaskItem> GetAllSortedByDueDate()
    {
        return _context.Tasks
            .AsNoTracking()
            .OrderBy(task => task.DueDate.HasValue ? 0 : 1)
            .ThenBy(task => task.DueDate)
            .ToList();
    }

    public TaskItem? GetById(int id)
    {
        return _context.Tasks.AsNoTracking().FirstOrDefault(task => task.Id == id);
    }

    public void Add(TaskItem task)
    {
        _context.Tasks.Add(task);
        _context.SaveChanges();
    }

    public void Update(TaskItem task)
    {
        _context.Tasks.Update(task);
        _context.SaveChanges();
    }

    public void Delete(int id)
    {
        var task = GetById(id);
        if (task is null)
        {
            return;
        }

        _context.Tasks.Remove(task);
        _context.SaveChanges();
    }
}
