using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using System.Configuration;

namespace quanlynhasach.Services
{
    public class HoaDonService
    {
        private readonly string connectionString = ConfigurationManager.ConnectionStrings["MyBookstoreConn"].ConnectionString;
        public bool HuyHoaDon(int maHD)
        {
            try
            {
                using (MySqlConnection conn = new MySqlConnection(connectionString))
                {
                    conn.Open();
                    using (MySqlCommand cmd = new MySqlCommand("sp_HuyHoaDon", conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("p_MaHD", maHD);

                        int result = cmd.ExecuteNonQuery();
                        return true; // Procedure chạy thành công
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi khi hủy hóa đơn trên DB: " + ex.Message);
            }
        }
    }
}
