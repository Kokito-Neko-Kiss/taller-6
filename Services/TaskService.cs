using CrudWebApi.Models;
using CrudWebApi.Dtos;
using CrudWebApi.Exceptions;

namespace CrudWebApi.Services;

public class TaskService
{
    private readonly List<TodoTask> _tasks = new() {
        new() { Id = 1, Title = "Preparar presentación de Base de Datos", Description = "Organizar las diapositivas", DueDate = DateTime.Parse("2026-06-09"), Status = "Completado", Priority = "Baja" }
    };
    private int _nextId = 2;

    public List<TodoTask> GetAll(string? priority)
    {
        if (!string.IsNullOrWhiteSpace(priority))
            return _tasks.Where(t => t.Priority.Equals(priority, StringComparison.OrdinalIgnoreCase)).ToList();
        return _tasks;
    }

    public TodoTask GetById(int id)
    {
        var task = _tasks.FirstOrDefault(t => t.Id == id);
        if (task is null) throw new NotFoundException($"Tarea con ID {id} no encontrada.");
        return task;
    }

    public TodoTask Create(CreateTaskDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Title)) throw new BadRequestException("El título es obligatorio.");
        
        // === NUEVA VALIDACIÓN PARA EL 409 CONFLICT ===
        bool titleExists = _tasks.Any(t => t.Title.Equals(dto.Title, StringComparison.OrdinalIgnoreCase));
        if (titleExists)
        {
            throw new ConflictException($"Ya existe una tarea registrada con el título '{dto.Title}'.");
        }
        // ===========================================

        var newTask = new TodoTask {
            Id = _nextId++,
            Title = dto.Title,
            Description = dto.Description,
            DueDate = dto.DueDate,
            Status = "Pendiente",
            Priority = dto.Priority
        };
        _tasks.Add(newTask);
        return newTask;
    }

    public TodoTask Update(int id, UpdateTaskDto dto)
    {
        var task = GetById(id);
        if (string.IsNullOrWhiteSpace(dto.Title)) throw new BadRequestException("El título es requerido.");
        
        task.Title = dto.Title;
        task.Description = dto.Description;
        task.DueDate = dto.DueDate;
        task.Status = dto.Status;
        task.Priority = dto.Priority;
        return task;
    }

    public TodoTask Patch(int id, PatchTaskDto dto)
    {
        var task = GetById(id);
        if (dto.Title is not null) task.Title = dto.Title;
        if (dto.Status is not null) task.Status = dto.Status;
        return task;
    }

    public void Delete(int id)
    {
        var task = GetById(id);
        _tasks.Remove(task);
    }
}