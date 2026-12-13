using Microsoft.Data.SqlClient;

namespace MarriageEvent_ADBMS_Project;

internal static class Db
{
    internal const string ConnectionString = @"Data Source=DESKTOP-1OEO1B4\SQLEXPRESS;Initial Catalog=MarriageEvent;Integrated Security=True;TrustServerCertificate=True;";
    internal static SqlConnection Open()
    {
        var connection = new SqlConnection(ConnectionString);
        connection.Open();
        return connection;
    }
    internal static void EnsureLogin()
    {
        using var connection = Open();
        using var command = new SqlCommand("IF NOT EXISTS (SELECT 1 FROM dbo.[users]) INSERT INTO dbo.[users](user_id,username,[password],[role]) VALUES (1,'admin','admin123','Admin')", connection);
        command.ExecuteNonQuery();
    }
}
