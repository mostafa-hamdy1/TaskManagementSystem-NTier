# TaskManagement

TaskManagement is a simple .NET 8 task management system. It uses ASP.NET Core MVC, Entity Framework Core, SQL Server LocalDB, and a Repository Pattern.

## Project overview

The application lets users create, view, edit, and delete tasks. A task has a title, description, completion status, creation date, and optional due date.

The default page is the task list at `/Tasks/Index`.

## Project layers

The solution is split into three projects:

- **TaskManagement.Core**: Contains the `TaskItem` entity and the `ITaskRepository` interface. It contains the main business types and does not depend on the other projects.
- **TaskManagement.Infrastruc**: Contains `AppDbContext`, EF Core configuration, and `TaskRepository`. It uses SQL Server and references Core because it implements the Core repository interface.
- **TaskManagement.Web**: Contains the MVC controller and views. It references Core and Infrastructure because it uses the task entity, repository interface, and Infrastructure service registration.

This separation keeps the data-access code out of the Web project and makes each layer easier to understand and change.

Dependency direction:

```text
TaskManagement.Web -> TaskManagement.Infrastruc -> TaskManagement.Core
TaskManagement.Web -> TaskManagement.Core
```

## Repository Pattern

`ITaskRepository` in Core defines the operations needed by the application:

- Get all tasks
- Get a task by id
- Add a task
- Update a task
- Delete a task
- Filter tasks by completion status
- Sort tasks by due date

`TaskRepository` in Infrastructure implements this interface. It uses `AppDbContext` to read and save data in the SQL Server database. Read-only queries use `AsNoTracking()`.

The `AddInfrastructure` extension method registers the database context and repository:

```csharp
services.AddScoped<ITaskRepository, TaskRepository>();
```

`Program.cs` calls this method with the `DefaultConnection` connection string. `TasksController` receives `ITaskRepository` through constructor injection, so the controller does not access the database directly.

## CRUD flow

All operations start in `TasksController` and then call `ITaskRepository`.

- **Create**: The Create form posts a `TaskItem` to the controller. After validation, the controller calls `Add`. The repository adds the entity to `AppDbContext` and calls `SaveChanges()`.
- **Read all**: `Index` calls `GetAll`. The repository queries `AppDbContext.Tasks` and returns the list to the Index view.
- **Read by id**: `Details`, `Edit`, and `Delete` call `GetById`. The repository finds the task by id. The controller returns `NotFound()` when it does not exist.
- **Update**: The Edit form posts the task with its hidden id. After validation, the controller calls `Update`. The repository calls `Update(task)` and then `SaveChanges()`.
- **Delete**: The Delete page confirms the task id. The controller calls `Delete`. The repository finds the task, calls `Remove`, and then calls `SaveChanges()`.

## Filter and sort features

The Index page has a GET form with these options:

- **All**: Shows every task.
- **Completed**: Calls `GetByStatus(true)`.
- **Pending**: Calls `GetByStatus(false)`.
- **Sort by Due Date**: Calls `GetAllSortedByDueDate` when no status filter is selected. Tasks with a due date appear first, and tasks without a due date appear last.

When a status filter and sorting are both selected, the controller filters first and then sorts the filtered tasks by due date.

## How to run

1. Make sure SQL Server LocalDB is installed and running.
2. Check the connection string in `TaskManagement.Web/appsettings.json`:

   ```text
   Server=(localdb)\\mssqllocaldb;Database=TaskManagementDb;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True
   ```

3. The solution currently does not contain migrations. In Visual Studio Package Manager Console, create the first migration if needed:

   ```powershell
   Add-Migration InitialCreate -Project TaskManagement.Infrastructure -StartupProject TaskManagement.Web
   ```

4. Create or update the database:

   ```powershell
   Update-Database -Project TaskManagement.Infrastructure -StartupProject TaskManagement.Web
   ```

5. Run the `TaskManagement.Web` project from Visual Studio or with:

   ```powershell
   dotnet run --project TaskManagement.Web
   ```

6. Open the HTTPS URL shown in the terminal. The application opens on the Tasks page.
