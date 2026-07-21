using System.Data;
using System.Data.SqlClient;

namespace QLNhanSu.DAL
{
    public class LoginDAL
    {
        public DataTable DangNhap(string tenDangNhap, string matKhau)
        {
            string sql = @"
                SELECT 
                    TenDangNhap,
                    VaiTro,
                    MaNV
                FROM TaiKhoan
                WHERE TenDangNhap = @TenDangNhap
                AND MatKhau = @MatKhau";

            SqlParameter[] parameters =
            {
                new SqlParameter("@TenDangNhap", tenDangNhap),
                new SqlParameter("@MatKhau", matKhau)
            };

            Database db = new Database();

            return db.Execute(sql, parameters);
        }
    }
}