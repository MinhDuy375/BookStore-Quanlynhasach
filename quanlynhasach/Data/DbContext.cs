using System.Configuration;
using MySql.Data.MySqlClient;

public static class DbContext
{
    private static string connString = ConfigurationManager.ConnectionStrings["MyBookstoreConn"].ConnectionString;

    public static MySqlConnection GetConnection()
    {
        return new MySqlConnection(connString);
    }
}
