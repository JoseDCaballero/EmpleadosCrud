using Microsoft.AspNetCore.Mvc;

namespace EmpleadosCrud.Controllers;

/// <summary>
/// Solo devuelve la vista. Listar, crear, editar y eliminar lo hace
/// wwwroot/js/empleados.js llamando a la API /api/empleados.
/// </summary>
public class EmpleadosController : Controller
{
    public IActionResult Index() => View();
}
