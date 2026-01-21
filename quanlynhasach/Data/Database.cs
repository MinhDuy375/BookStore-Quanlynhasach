using System.Data;
using MySql.Data.MySqlClient;

namespace QuanLyNhaSach.Data
{
    public static class Database
    {
        public static DataTable Query(string sql, params MySqlParameter[] parameters)
        {
            using (var conn = DbContext.GetConnection())
            {
                DataTable dt = new DataTable();
                MySqlCommand cmd = new MySqlCommand(sql, conn);
                if (parameters != null) cmd.Parameters.AddRange(parameters);
                MySqlDataAdapter da = new MySqlDataAdapter(cmd);
                da.Fill(dt);
                return dt;
            }
        }

        public static int Execute(string sql, params MySqlParameter[] parameters)
        {
            using (var conn = DbContext.GetConnection())
            {
                conn.Open();
                MySqlCommand cmd = new MySqlCommand(sql, conn);
                if (parameters != null) cmd.Parameters.AddRange(parameters);
                return cmd.ExecuteNonQuery();
            }
        }
    }
}