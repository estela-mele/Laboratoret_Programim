using Microsoft.Data.SqlClient;

Console.WriteLine("=== Aplikacioni StudentDB ===");
Console.WriteLine($"Versioni i Runtime: {Environment.Version}");
string connectionString = @"Server=.\SQLEXPRESS;Database=StudentDB;Integrated Security=True;Encrypt=True;TrustServerCertificate=True;";

try
{
    using SqlConnection connection = new SqlConnection(connectionString);
    connection.Open();
    string query = "SELECT COUNT(*) FROM Studentet";
    using SqlCommand command = new SqlCommand(query, connection);
    object? result = command.ExecuteScalar();
    int studentCount = Convert.ToInt32(result);
    Console.WriteLine($"Numri i studentëve: {studentCount}");
}
catch (SqlException ex)
{
    Console.WriteLine("Ndodhi një error gjatë lidhjes me databazën:");
    Console.WriteLine(ex.Message);
}
catch (Exception ex)
{
    Console.WriteLine("Ndodhi një error i papritur:");
    Console.WriteLine(ex.Message);
}

Console.WriteLine("\nShtyp në tastier diçka për të dalë...");
Console.ReadKey();