using System.Data;
using System.Data.SqlClient;
using QLNhanSu.DTO;

namespace QLNhanSu.DAL
{
    public class ChamCongDAL
    {
        Database db = new Database();

        public DataTable GetChamCong()
        {
            string sql = @"SELECT cc.MaChamCong,
                                  cc.MaNV,
                                  nv.HoTen,
                                  cc.Ngay,
                                  cc.GioVao,
                                  cc.GioRa,
                                  cc.TrangThai
                           FROM ChamCong cc
                           LEFT JOIN NhanVien nv ON cc.MaNV = nv.MaNV";

            return db.Execute(sql);
        }

        public int Them(ChamCongDTO cc)
        {
            string sql = @"INSERT INTO ChamCong
                           (MaNV,Ngay,GioVao,GioRa,TrangThai)
                           VALUES
                           (@MaNV,@Ngay,@GioVao,@GioRa,@TrangThai)";

            SqlParameter[] para =
            {
                new SqlParameter("@MaNV",cc.MaNV),
                new SqlParameter("@Ngay",cc.Ngay),
                new SqlParameter("@GioVao",cc.GioVao),
                new SqlParameter("@GioRa",cc.GioRa),
                new SqlParameter("@TrangThai",cc.TrangThai)
            };

            return db.ExecuteNonQuery(sql, para);
        }

        public int Sua(ChamCongDTO cc)
        {
            string sql = @"UPDATE ChamCong
                           SET MaNV=@MaNV,
                               Ngay=@Ngay,
                               GioVao=@GioVao,
                               GioRa=@GioRa,
                               TrangThai=@TrangThai
                           WHERE MaChamCong=@MaChamCong";

            SqlParameter[] para =
            {
                new SqlParameter("@MaNV",cc.MaNV),
                new SqlParameter("@Ngay",cc.Ngay),
                new SqlParameter("@GioVao",cc.GioVao),
                new SqlParameter("@GioRa",cc.GioRa),
                new SqlParameter("@TrangThai",cc.TrangThai),
                new SqlParameter("@MaChamCong",cc.MaChamCong)
            };

            return db.ExecuteNonQuery(sql, para);
        }

        public int Xoa(int ma)
        {
            string sql = "DELETE FROM ChamCong WHERE MaChamCong=@Ma";

            SqlParameter[] para =
            {
                new SqlParameter("@Ma",ma)
            };

            return db.ExecuteNonQuery(sql, para);
        }
    }
}