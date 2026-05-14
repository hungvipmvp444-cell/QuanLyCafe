using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;

namespace QuanLyCafe
{
    public static class DatabaseHelper
    {
        // Quan trọng: sửa Data Source phù hợp với SQL Server của bạn
        // Ví dụ: @".\SQLEXPRESS" hoặc @"localhost"
        public static string ConnectionString = @"Data Source=DESKTOP-NOVSPVA\SQLEXPRESS;Initial Catalog=QuanLyCafe;Integrated Security=True;";

        public static SqlConnection GetConnection()
        {
            return new SqlConnection(ConnectionString);
        }
    }
}
