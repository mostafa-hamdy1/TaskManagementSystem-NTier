using Microsoft.AspNetCore.Mvc;
using TaskManagement.Core.Entities;
using TaskManagement.Core.Interfaces;

namespace TaskManagement.Web.Controllers;

public class TasksController : Controller
{
    private readonly ITaskRepository _taskRepository;

    public TasksController(ITaskRepository taskRepository)
    {
        _taskRepository = taskRepository;
    }

    // /Tasks/Index?isCompleted=&sortByDueDate=false
    public IActionResult Index(bool? isCompleted, bool sortByDueDate = false)
    {
        IEnumerable<TaskItem> tasks;

        if (isCompleted.HasValue)
        {
            tasks = _taskRepository.GetByStatus(isCompleted.Value);
            if (sortByDueDate)
            {
                tasks = tasks
                    .OrderBy(task => task.DueDate.HasValue ? 0 : 1)
                    .ThenBy(task => task.DueDate);
            }
        }
        else if (sortByDueDate)
        {
            tasks = _taskRepository.GetAllSortedByDueDate();
        }
        else
        {
            tasks = _taskRepository.GetAll();
        }

        return View(tasks);
    }

    // /Tasks/Details/5
    public IActionResult Details(int id)
    {
        var task = _taskRepository.GetById(id);
        if (task is null)
        {
            return NotFound();
        }

        return View(task);
    }

    // /Tasks/Create
    [HttpGet]
    public IActionResult Create()
    {
        return View();
    }

    // /Tasks/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create(TaskItem task)
    {
        if (!ModelState.IsValid)
        {
            return View(task);
        }

        _taskRepository.Add(task);
        return RedirectToAction(nameof(Index));
    }

    // /Tasks/Edit/5
    [HttpGet]
    public IActionResult Edit(int id)
    {
        var task = _taskRepository.GetById(id);
        if (task is null)
        {
            return NotFound();
        }

        return View(task);
    }

    // /Tasks/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Edit(TaskItem task)
    {
        if (!ModelState.IsValid)
        {
            return View(task);
        }

        if (_taskRepository.GetById(task.Id) is null)
        {
            return NotFound();
        }

        _taskRepository.Update(task);
        return RedirectToAction(nameof(Index));
    }

    // /Tasks/Delete/5
    [HttpGet]
    public IActionResult Delete(int id)
    {
        var task = _taskRepository.GetById(id);
        if (task is null)
        {
            return NotFound();
        }

        return View(task);
    }

    // /Tasks/DeleteConfirmed/5
    [HttpPost, ActionName("DeleteConfirmed")]
    [ValidateAntiForgeryToken]
    public IActionResult DeleteConfirmed(int id)
    {
        if (_taskRepository.GetById(id) is null)
        {
            return NotFound();
        }

        _taskRepository.Delete(id);
        return RedirectToAction(nameof(Index));
    }
}