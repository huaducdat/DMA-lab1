using MySqlConnector;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

// GET: /api/students
app.MapGet("/api/students", async (IConfiguration config) =>
{
    var students = new List<Student>();

    string connectionString =
        config.GetConnectionString("DefaultConnection")!;

    await using var connection =
        new MySqlConnection(connectionString);

    await connection.OpenAsync();

    string sql = "SELECT id, name, email FROM students ORDER BY id";

    await using var command =
        new MySqlCommand(sql, connection);

    await using var reader =
        await command.ExecuteReaderAsync();

    while (await reader.ReadAsync())
    {
        students.Add(new Student
        {
            Id = reader.GetInt32("id"),
            Name = reader.GetString("name"),
            Email = reader.GetString("email")
        });
    }

    return Results.Ok(students);
});

app.Run();

public class Student
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string Email { get; set; } = "";
}