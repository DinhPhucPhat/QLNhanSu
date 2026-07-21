using System.Data;
using System.Data.SqlClient;
using QLNhanSu.DTO;

namespace QLNhanSu.DAL
{
    public class ChucVuDAL
    {
        Database db = new Database();

        public DataTable GetChucVu()
        {
            string sql = "SELECT * FROM ChucVu";
            return db.Execute(sql);
        }

        public int Them(ChucVuDTO cv)
        {
            string sql = @"INSERT INTO ChucVu(TenChucVu, PhuCap)
                           VALUES(@TenChucVu,@PhuCap)";

            SqlParameter[] para =
            {
                new SqlParameter("@TenChucVu",cv.TenChucVu),
                new SqlParameter("@PhuCap",cv.PhuCap)
            };

            return db.ExecuteNonQuery(sql, para);
        }

        public int Sua(ChucVuDTO cv)
        {
            string sql = @"UPDATE ChucVu
                           SET TenChucVu=@TenChucVu,
                               PhuCap=@PhuCap
                           WHERE MaChucVu=@MaChucVu";

            SqlParameter[] para =
            {
                new SqlParameter("@TenChucVu",cv.TenChucVu),
                new SqlParameter("@PhuCap",cv.PhuCap),
                new SqlParameter("@MaChucVu",cv.MaChucVu)
            };

            return db.ExecuteNonQuery(sql, para);
        }

        public int Xoa(int ma)
        {
            string sql = "DELETE FROM ChucVu WHERE MaChucVu=@Ma";

            SqlParameter[] para =
            {
                new SqlParameter("@Ma",ma)
            };

            return db.ExecuteNonQuery(sql, para);
        }
    }
}