namespace cafe_demo.Services;

using Npgsql;
using System.Data;

public class DatabaseService
{
    private readonly string _connectionString;

    public DatabaseService(string connectionString)
    {
        _connectionString = connectionString;
    }

    public DataTable GetData(string query)
    {
        using var conn = new NpgsqlConnection(_connectionString);
        conn.Open();
        using var cmd = new NpgsqlCommand(query, conn);
        using var adapter = new NpgsqlDataAdapter(cmd);
        var dataTable = new DataTable();
        adapter.Fill(dataTable);
        return dataTable;
    }
}
