using System.Data;
using System.Data.SqlClient;
using QLNhanSu.DTO;

namespace QLNhanSu.DAL
{
    public class PhongBanDAL
    {
        private Database db = new Database();

        public DataTable GetPhongBan()
        {
            string sql = "SELECT * FROM PhongBan";
            return db.Execute(sql);
        }

        public int Them(PhongBanDTO pb)
        {
            string sql = @"
                INSERT INTO PhongBan
                (
                    TenPhong,
                    MoTa
                )
                VALUES
                (
                    @TenPhong,
                    @MoTa
                )";

            SqlParameter[] para =
            {
                new SqlParameter("@TenPhong", pb.TenPhong),
                new SqlParameter("@MoTa", pb.MoTa)
            };

            return db.ExecuteNonQuery(sql, para);
        }

        public int Sua(PhongBanDTO pb)
        {
            string sql = @"
                UPDATE PhongBan
                SET
                    TenPhong = @TenPhong,
                    MoTa = @MoTa
                WHERE MaPhong = @MaPhong";

            SqlParameter[] para =
            {
                new SqlParameter("@TenPhong", pb.TenPhong),
                new SqlParameter("@MoTa", pb.MoTa),
                new SqlParameter("@MaPhong", pb.MaPhong)
            };

            return db.ExecuteNonQuery(sql, para);
        }

        public int Xoa(int maPhong)
        {
            string sql =
                "DELETE FROM PhongBan WHERE MaPhong = @MaPhong";

            SqlParameter[] para =
            {
                new SqlParameter("@MaPhong", maPhong)
            };

            return db.ExecuteNonQuery(sql, para);
        }
    }
}