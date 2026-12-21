using EmpleadosCrud.Models;
using MySqlConnector;

namespace EmpleadosCrud.Data;

/// <summary>
/// Acceso a la tabla Empleados (MySQL / TiDB) con ADO.NET. Todas las consultas son parametrizadas.
/// </summary>
public class EmpleadoRepository(string connectionString) : IEmpleadoRepository
{
    private const string Columnas = "Id, Nombre, Telefono, Puesto, FechaIngreso";

    public async Task<IReadOnlyList<Empleado>> GetAllAsync()
    {
        await using var connection = await OpenAsync();
        await using var command = new MySqlCommand($"SELECT {Columnas} FROM Empleados ORDER BY Id;", connection);
        await using var reader = await command.ExecuteReaderAsync();

        var empleados = new List<Empleado>();
        while (await reader.ReadAsync())
        {
            empleados.Add(Map(reader));
        }
        return empleados;
    }

    public async Task<Empleado?> GetByIdAsync(int id)
    {
        await using var connection = await OpenAsync();
        await using var command = new MySqlCommand($"SELECT {Columnas} FROM Empleados WHERE Id = @Id;", connection);
        command.Parameters.Add("@Id", MySqlDbType.Int32).Value = id;

        await using var reader = await command.ExecuteReaderAsync();
        return await reader.ReadAsync() ? Map(reader) : null;
    }

    public async Task<int> AddAsync(Empleado empleado)
    {
        const string sql = """
            INSERT INTO Empleados (Nombre, Telefono, Puesto, FechaIngreso)
            VALUES (@Nombre, @Telefono, @Puesto, @FechaIngreso);
            """;

        await using var connection = await OpenAsync();
        await using var command = new MySqlCommand(sql, connection);
        AgregarDatos(command, empleado);

        await command.ExecuteNonQueryAsync();
        return (int)command.LastInsertedId;
    }

    public async Task<bool> UpdateAsync(Empleado empleado)
    {
        const string sql = """
            UPDATE Empleados
            SET Nombre = @Nombre, Telefono = @Telefono, Puesto = @Puesto, FechaIngreso = @FechaIngreso
            WHERE Id = @Id;
            """;

        await using var connection = await OpenAsync();
        await using var command = new MySqlCommand(sql, connection);
        AgregarDatos(command, empleado);
        command.Parameters.Add("@Id", MySqlDbType.Int32).Value = empleado.Id;

        return await command.ExecuteNonQueryAsync() > 0;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        await using var connection = await OpenAsync();
        await using var command = new MySqlCommand("DELETE FROM Empleados WHERE Id = @Id;", connection);
        command.Parameters.Add("@Id", MySqlDbType.Int32).Value = id;

        return await command.ExecuteNonQueryAsync() > 0;
    }

    private async Task<MySqlConnection> OpenAsync()
    {
        var connection = new MySqlConnection(connectionString);
        await connection.OpenAsync();
        return connection;
    }

    private static void AgregarDatos(MySqlCommand command, Empleado empleado)
    {
        command.Parameters.Add("@Nombre", MySqlDbType.VarChar, 120).Value = empleado.Nombre;
        command.Parameters.Add("@Telefono", MySqlDbType.VarChar, 20).Value = empleado.Telefono;
        command.Parameters.Add("@Puesto", MySqlDbType.VarChar, 80).Value = empleado.Puesto;
        command.Parameters.Add("@FechaIngreso", MySqlDbType.Date).Value = empleado.FechaIngreso!.Value.ToDateTime(TimeOnly.MinValue);
    }

    private static Empleado Map(MySqlDataReader reader) => new()
    {
        Id = reader.GetInt32(0),
        Nombre = reader.GetString(1),
        Telefono = reader.GetString(2),
        Puesto = reader.GetString(3),
        FechaIngreso = DateOnly.FromDateTime(reader.GetDateTime(4))
    };
}
