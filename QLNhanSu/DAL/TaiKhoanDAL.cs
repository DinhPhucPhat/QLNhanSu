using System.Data;
using System.Data.SqlClient;
using QLNhanSu.DTO;

namespace QLNhanSu.DAL
{
    public class TaiKhoanDAL
    {
        Database db = new Database();

        // ================= LẤY DANH SÁCH =================

        public DataTable GetTaiKhoan()
        {
            string sql = @"
                SELECT 
                    TenDangNhap,
                    MatKhau,
                    VaiTro,
                    MaNV
                FROM TaiKhoan";

            return db.Execute(sql);
        }

        // ================= THÊM =================

        public int Them(TaiKhoanDTO tk)
        {
            string sql = @"
                INSERT INTO TaiKhoan
                (
                    TenDangNhap,
                    MatKhau,
                    VaiTro,
                    MaNV
                )
                VALUES
                (
                    @TenDangNhap,
                    @MatKhau,
                    @VaiTro,
                    @MaNV
                )";

            SqlParameter[] para =
            {
                new SqlParameter("@TenDangNhap", tk.TenDangNhap),
                new SqlParameter("@MatKhau", tk.MatKhau),
                new SqlParameter("@VaiTro", tk.VaiTro),
                new SqlParameter(
                    "@MaNV",
                    (object)tk.MaNV ?? System.DBNull.Value)
            };

            return db.ExecuteNonQuery(sql, para);
        }

        // ================= SỬA =================

        public int Sua(TaiKhoanDTO tk)
        {
            string sql = @"
                UPDATE TaiKhoan
                SET
                    MatKhau = @MatKhau,
                    VaiTro = @VaiTro,
                    MaNV = @MaNV
                WHERE TenDangNhap = @TenDangNhap";

            SqlParameter[] para =
            {
                new SqlParameter("@MatKhau", tk.MatKhau),
                new SqlParameter("@VaiTro", tk.VaiTro),
                new SqlParameter(
                    "@MaNV",
                    (object)tk.MaNV ?? System.DBNull.Value),
                new SqlParameter(
                    "@TenDangNhap",
                    tk.TenDangNhap)
            };

            return db.ExecuteNonQuery(sql, para);
        }

        // ================= XÓA =================

        public int Xoa(string tenDangNhap)
        {
            string sql = @"
                DELETE FROM TaiKhoan
                WHERE TenDangNhap = @TenDangNhap";

            SqlParameter[] para =
            {
                new SqlParameter(
                    "@TenDangNhap",
                    tenDangNhap)
            };

            return db.ExecuteNonQuery(sql, para);
        }

        // ================= ĐĂNG NHẬP =================

        public bool DangNhap(
            string tenDangNhap,
            string matKhau)
        {
            string sql = @"
                SELECT COUNT(*)
                FROM TaiKhoan
                WHERE TenDangNhap = @TenDangNhap
                AND MatKhau = @MatKhau";

            SqlParameter[] para =
            {
                new SqlParameter(
                    "@TenDangNhap",
                    tenDangNhap),

                new SqlParameter(
                    "@MatKhau",
                    matKhau)
            };

            DataTable dt = db.Execute(sql, para);

            if (dt.Rows.Count > 0)
            {
                int count =
                    System.Convert.ToInt32(
                        dt.Rows[0][0]);

                return count > 0;
            }

            return false;
        }

        // ================= LẤY VAI TRÒ =================

        public string GetVaiTro(
            string tenDangNhap,
            string matKhau)
        {
            string sql = @"
                SELECT VaiTro
                FROM TaiKhoan
                WHERE TenDangNhap = @TenDangNhap
                AND MatKhau = @MatKhau";

            SqlParameter[] para =
            {
                new SqlParameter(
                    "@TenDangNhap",
                    tenDangNhap),

                new SqlParameter(
                    "@MatKhau",
                    matKhau)
            };

            DataTable dt = db.Execute(sql, para);

            if (dt.Rows.Count > 0)
            {
                return dt.Rows[0]["VaiTro"]
                    .ToString();
            }

            return "";
        }
    }
}