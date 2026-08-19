using CrudWebApi.Dtos;
using CrudWebApi.Exceptions;
using CrudWebApi.Services;

var builder = WebApplication.CreateBuilder(args);

// 1. Registrar el servicio en el contenedor de dependencias
builder.Services.AddSingleton<TaskService>();

var app = builder.Build();

// 2. Registrar el Middleware de excepciones (¡Debe ir aquí al inicio del pipeline!)
app.UseMiddleware<GlobalExceptionMiddleware>();

app.UseHttpsRedirection();

var api = app.MapGroup("/api/v1");

// === Endpoints Simplificados ===

api.MapGet("/tareas", (TaskService service, string? priority) => 
    Results.Ok(service.GetAll(priority)));

api.MapGet("/tarea/{id:int}", (TaskService service, int id) => 
    Results.Ok(service.GetById(id)));

api.MapPost("/tarea", (TaskService service, CreateTaskDto taskDto) => 
    Results.Created($"/api/v1/tarea/", service.Create(taskDto)));

api.MapPut("/tarea/{id:int}", (TaskService service, int id, UpdateTaskDto dto) => 
    Results.Ok(service.Update(id, dto)));

api.MapPatch("/tarea/{id:int}", (TaskService service, int id, PatchTaskDto dto) => 
    Results.Ok(service.Patch(id, dto)));

api.MapDelete("/tarea/{id:int}", (TaskService service, int id) => {
    service.Delete(id);
    return Results.Ok(new { Message = "Tarea eliminada exitosamente." });
});

app.Run();