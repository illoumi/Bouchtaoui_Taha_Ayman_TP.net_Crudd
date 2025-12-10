using CorrectionTodo.Mappers;
using CorrectionTodo.Models;
using CorrectionTodo.ViewModels.Todo;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;
using CorrectionTodo.Filters;

public class TodosController : Controller
{
    private List<Todo> LoadTodos()
    {
        string json = HttpContext.Session.GetString("todos");

        if (string.IsNullOrEmpty(json))
        {
            return new List<Todo>();
        }

        return JsonSerializer.Deserialize<List<Todo>>(json);
    }

    private void SaveTodos(List<Todo> todos)
    {
        string json = JsonSerializer.Serialize(todos);
        HttpContext.Session.SetString("todos", json);
    }
    [TodoAccessFilter]
    public IActionResult Index()
    {
        var todos = LoadTodos();
        return View(todos);
    }

    public IActionResult Add()
    {
        return View();
    }

    [HttpPost]
    public IActionResult Add(TodoAddVM vm)
    {
        if (!ModelState.IsValid) return View(vm);

        var todos = LoadTodos();

        TodoMapper mapper = new TodoMapper();
        Todo newTodo = mapper.GetTodoFromTodoAddVM(vm);

        todos.Add(newTodo);
        SaveTodos(todos);

        return RedirectToAction(nameof(Index));
    }
    [TodoAccessFilter]
    public IActionResult Delete(int id)
    {
        var todos = LoadTodos();

        if (id < 0 || id >= todos.Count)
        {
            return NotFound();
        }

        todos.RemoveAt(id);
        SaveTodos(todos);

        return RedirectToAction(nameof(Index));
    }
    [TodoAccessFilter]
    public IActionResult Edit(int id)
    {
        var todos = LoadTodos();

        if (id < 0 || id >= todos.Count)
        {
            return NotFound();
        }

        var todo = todos[id];

        TodoEditVM vm = new TodoEditVM
        {
            Id = id,
            Libelle = todo.Libelle,
            Description = todo.Description,
            State = todo.State,
            DateLimite = todo.DateLimite
        };

        return View(vm);
    }

    [HttpPost]
    public IActionResult Edit(TodoEditVM vm)
    {
        if (!ModelState.IsValid) return View(vm);

        var todos = LoadTodos();

        if (vm.Id < 0 || vm.Id >= todos.Count)
        {
            return NotFound();
        }

        Todo todo = todos[vm.Id];

        todo.Libelle = vm.Libelle;
        todo.Description = vm.Description;
        todo.State = vm.State;
        todo.DateLimite = vm.DateLimite;

        SaveTodos(todos);

        return RedirectToAction(nameof(Index));
    }
}
