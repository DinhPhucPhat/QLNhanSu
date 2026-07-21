using System.Data;
using System.Data.SqlClient;

namespace QLNhanSu.DAL
{
    public class Database
    {
        public static string ConnectionString =
            @"Server=.\SQLEXPRESS;
              Database=QLNhanSu;
              Trusted_Connection=True;
              TrustServerCertificate=True;";

        SqlConnection conn;

        public Database()
        {
            conn = new SqlConnection(ConnectionString);
        }

        public DataTable Execute(string sql, SqlParameter[] para = null)
        {
            DataTable dt = new DataTable();

            if (conn.State == ConnectionState.Closed)
                conn.Open();

            SqlCommand cmd = new SqlCommand(sql, conn);

            if (para != null)
                cmd.Parameters.AddRange(para);

            SqlDataAdapter da = new SqlDataAdapter(cmd);

            da.Fill(dt);

            conn.Close();

            return dt;
        }

        public int ExecuteNonQuery(string sql, SqlParameter[] para = null)
        {
            if (conn.State == ConnectionState.Closed)
                conn.Open();

            SqlCommand cmd = new SqlCommand(sql, conn);

            if (para != null)
                cmd.Parameters.AddRange(para);

            int kq = cmd.ExecuteNonQuery();

            conn.Close();

            return kq;
        }
    }
}