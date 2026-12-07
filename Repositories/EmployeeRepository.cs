using EmployeeCrudApi.DTOs;
using EmployeeCrudApi.Models;
using MySqlConnector;

namespace EmployeeCrudApi.Repositories;

public class EmployeeRepository(IConfiguration config)
{
    private readonly string _connectionString = config.GetConnectionString("Default")!;

    public async Task<List<Employee>> GetAllAsync()
    {
        var employees = new List<Employee>();

        await using var connection = new MySqlConnection(_connectionString);
        await using var command = new MySqlCommand(
            "SELECT id, full_name, email, department, position, salary FROM employees ORDER BY id",
            connection);

        await connection.OpenAsync();
        await using var reader = await command.ExecuteReaderAsync();

        while (await reader.ReadAsync())
            employees.Add(MapEmployee(reader));

        return employees;
    }

    public async Task<Employee?> GetByIdAsync(int id)
    {
        await using var connection = new MySqlConnection(_connectionString);
        await using var command = new MySqlCommand(
            "SELECT id, full_name, email, department, position, salary FROM employees WHERE id = @id",
            connection);
        command.Parameters.AddWithValue("@id", id);

        await connection.OpenAsync();
        await using var reader = await command.ExecuteReaderAsync();

        if (!await reader.ReadAsync())
            return null;

        return MapEmployee(reader);
    }

    public async Task<Employee> CreateAsync(EmployeeRequest request)
    {
        await using var connection = new MySqlConnection(_connectionString);
        await using var command = new MySqlCommand(
            "INSERT INTO employees (full_name, email, department, position, salary) VALUES (@fullName, @email, @department, @position, @salary); SELECT LAST_INSERT_ID();",
            connection);
        command.Parameters.AddWithValue("@fullName", request.FullName);
        command.Parameters.AddWithValue("@email", request.Email);
        command.Parameters.AddWithValue("@department", request.Department);
        command.Parameters.AddWithValue("@position", request.Position);
        command.Parameters.AddWithValue("@salary", request.Salary);

        await connection.OpenAsync();
        var id = Convert.ToInt32(await command.ExecuteScalarAsync());

        return new Employee
        {
            Id = id,
            FullName = request.FullName,
            Email = request.Email,
            Department = request.Department,
            Position = request.Position,
            Salary = request.Salary
        };
    }

    public async Task<bool> UpdateAsync(int id, EmployeeRequest request)
    {
        await using var connection = new MySqlConnection(_connectionString);
        await using var command = new MySqlCommand(
            "UPDATE employees SET full_name = @fullName, email = @email, department = @department, position = @position, salary = @salary WHERE id = @id",
            connection);
        command.Parameters.AddWithValue("@id", id);
        command.Parameters.AddWithValue("@fullName", request.FullName);
        command.Parameters.AddWithValue("@email", request.Email);
        command.Parameters.AddWithValue("@department", request.Department);
        command.Parameters.AddWithValue("@position", request.Position);
        command.Parameters.AddWithValue("@salary", request.Salary);

        await connection.OpenAsync();
        return await command.ExecuteNonQueryAsync() > 0;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        await using var connection = new MySqlConnection(_connectionString);
        await using var command = new MySqlCommand(
            "DELETE FROM employees WHERE id = @id",
            connection);
        command.Parameters.AddWithValue("@id", id);

        await connection.OpenAsync();
        return await command.ExecuteNonQueryAsync() > 0;
    }

    private static Employee MapEmployee(MySqlDataReader reader) => new()
    {
        Id = reader.GetInt32("id"),
        FullName = reader.GetString("full_name"),
        Email = reader.GetString("email"),
        Department = reader.GetString("department"),
        Position = reader.GetString("position"),
        Salary = reader.GetDecimal("salary")
    };
}
