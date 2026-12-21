using EmpleadosCrud.Data;
using EmpleadosCrud.Models;
using Microsoft.AspNetCore.Mvc;

namespace EmpleadosCrud.Controllers;

/// <summary>
/// API REST que consume wwwroot/js/empleados.js.
/// Datos inválidos → 400 (automático por [ApiController]); Id inexistente → 404.
/// </summary>
[ApiController]
[Route("api/empleados")]
public class EmpleadosApiController(IEmpleadoRepository repository) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<Empleado>>> GetAll() =>
        Ok(await repository.GetAllAsync());

    [HttpGet("{id:int}")]
    public async Task<ActionResult<Empleado>> GetById(int id)
    {
        var empleado = await repository.GetByIdAsync(id);
        return empleado is null ? NoEncontrado(id) : Ok(empleado);
    }

    [HttpPost]
    public async Task<ActionResult<Empleado>> Create(Empleado empleado)
    {
        Normalizar(empleado);
        empleado.Id = await repository.AddAsync(empleado);
        return CreatedAtAction(nameof(GetById), new { id = empleado.Id }, empleado);
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<Empleado>> Update(int id, Empleado empleado)
    {
        empleado.Id = id;
        Normalizar(empleado);
        return await repository.UpdateAsync(empleado) ? Ok(empleado) : NoEncontrado(id);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id) =>
        await repository.DeleteAsync(id) ? NoContent() : NoEncontrado(id);

    /// <summary>Quita espacios sobrantes al inicio y al final antes de guardar.</summary>
    private static void Normalizar(Empleado empleado)
    {
        empleado.Nombre = empleado.Nombre.Trim();
        empleado.Telefono = empleado.Telefono.Trim();
        empleado.Puesto = empleado.Puesto.Trim();
    }

    private ObjectResult NoEncontrado(int id) =>
        Problem(statusCode: StatusCodes.Status404NotFound,
                title: "Recurso no encontrado",
                detail: $"No se encontró el empleado con Id {id}.");
}
