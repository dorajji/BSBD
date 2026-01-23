using Microsoft.Data.SqlClient;
using BSBD;

public static class DynamicDatabaseHelper
{
    private const string ServerName = @"XdHeroes\MSSQLSERVER02";
    private const string DatabaseName = "datebook";

    public static string BuildConnectionString(string login, string password)
    {
        AppSession.ConnectionString = $@"Server={ServerName};Database={DatabaseName};User Id={login};Password={password};Encrypt=False;";
        return AppSession.ConnectionString;
    }

    public static bool TestConnection(string login, string password, out string errorMessage)
    {
        errorMessage = string.Empty;
        string connectionString = BuildConnectionString(login, password);

        try
        {
            using var connection = new SqlConnection(connectionString);
            connection.Open();
            return true;
        }
        catch (SqlException sqlEx)
        {
            errorMessage = $"Ошибка SQL: {sqlEx.Message} (Код: {sqlEx.Number})";
            return false;
        }
        catch (Exception ex)
        {
            errorMessage = $"Ошибка подключения: {ex.Message}";
            return false;
        }
    }

    public static SqlConnection CreateConnection(string login, string password)
    {
        var conn = new SqlConnection(BuildConnectionString(login, password));
        conn.Open();
        return conn;
    }
}