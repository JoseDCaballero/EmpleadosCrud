using EmpleadosCrud.Models;

namespace EmpleadosCrud.Data;

/// <summary>
/// Operaciones de acceso a datos de la tabla Empleados.
/// </summary>
public interface IEmpleadoRepository
{
    Task<IReadOnlyList<Empleado>> GetAllAsync();

    Task<Empleado?> GetByIdAsync(int id);

    /// <returns>El Id generado por la base de datos.</returns>
    Task<int> AddAsync(Empleado empleado);

    /// <returns>true si se actualizó; false si el registro no existe.</returns>
    Task<bool> UpdateAsync(Empleado empleado);

    /// <returns>true si se eliminó; false si el registro no existe.</returns>
    Task<bool> DeleteAsync(int id);
}
