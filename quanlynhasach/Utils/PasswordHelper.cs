using System.Security.Cryptography;
using System.Text;

namespace QuanLyNhaSach.Utils
{
    public static class PasswordHelper
    {
        public static string HashPassword(string password)
        {
            MD5 md5 = MD5.Create();
            byte[] inputBytes = Encoding.ASCII.GetBytes(password);
            byte[] hashBytes = md5.ComputeHash(inputBytes);

            StringBuilder sb = new StringBuilder();
            for (int i = 0; i < hashBytes.Length; i++)
            {
                sb.Append(hashBytes[i].ToString("X2"));
            }
            return sb.ToString(); // Trả về chuỗi đã mã hóa
        }
    }
}