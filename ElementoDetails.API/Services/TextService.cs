namespace ElementoDetails.API.Services;

using ElementoDetails.API.Services.Interfaces;
using ElementoDetails.Shared.Enums;
using Npgsql;

public class TextService : ITextService
{
    private readonly string connectionString;

    public TextService(IConfiguration configuration)
    {
        connectionString = configuration.GetConnectionString("DefaultConnection");
    }

    public string GetPreviousText(WebText textLocation)
    {
        string query = "SELECT previousText FROM webTexts WHERE textLocation = @textLocation";

        using var connection = new NpgsqlConnection(connectionString);
        using var cmd = new NpgsqlCommand(query, connection);
        cmd.Parameters.AddWithValue("@textLocation", textLocation);

        try
        {
            connection.Open();
            using var reader = cmd.ExecuteReader();

            if (reader.Read())
            {
                string text = reader.GetString(0);
                return text;
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }


        return string.Empty;
    }

    public string GetText(WebText textLocation)
    {
        string query = "SELECT currentText FROM webTexts WHERE textLocation = @textLocation";

        using var connection = new NpgsqlConnection(connectionString);
        using var cmd = new NpgsqlCommand(query, connection);
        cmd.Parameters.AddWithValue("@textLocation", textLocation);

        try
        {
            connection.Open();
            using var reader = cmd.ExecuteReader();

            if (reader.Read())
            {
                string text = reader.GetString(0);
                return text;
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }


        return string.Empty;
    }

    public void SaveText(string text, WebText textLocation)
    {
        throw new NotImplementedException();
    }
}
