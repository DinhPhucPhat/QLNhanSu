using System.Data;
using System.Data.SqlClient;
using QLNhanSu.DTO;

namespace QLNhanSu.DAL
{
    public class LuongDAL
    {
        Database db = new Database();

        public DataTable GetLuong()
        {
            string sql = @"SELECT l.MaLuong,
                                  l.MaNV,
                                  nv.HoTen,
                                  l.Thang,
                                  l.Nam,
                                  l.LuongCoBan,
                                  l.PhuCap,
                                  l.Thuong,
                                  l.KhauTru,
                                  l.TongLuong
                           FROM Luong l
                           LEFT JOIN NhanVien nv ON l.MaNV = nv.MaNV";

            return db.Execute(sql);
        }

        public int Them(LuongDTO l)
        {
            string sql = @"INSERT INTO Luong
            (
                MaNV,
                Thang,
                Nam,
                LuongCoBan,
                PhuCap,
                Thuong,
                KhauTru,
                TongLuong
            )
            VALUES
            (
                @MaNV,
                @Thang,
                @Nam,
                @LuongCoBan,
                @PhuCap,
                @Thuong,
                @KhauTru,
                @TongLuong
            )";

            SqlParameter[] para =
            {
                new SqlParameter("@MaNV",l.MaNV),
                new SqlParameter("@Thang",l.Thang),
                new SqlParameter("@Nam",l.Nam),
                new SqlParameter("@LuongCoBan",l.LuongCoBan),
                new SqlParameter("@PhuCap",l.PhuCap),
                new SqlParameter("@Thuong",l.Thuong),
                new SqlParameter("@KhauTru",l.KhauTru),
                new SqlParameter("@TongLuong",l.TongLuong)
            };

            return db.ExecuteNonQuery(sql, para);
        }

        public int Sua(LuongDTO l)
        {
            string sql = @"UPDATE Luong
                    SET MaNV=@MaNV,
                        Thang=@Thang,
                        Nam=@Nam,
                        LuongCoBan=@LuongCoBan,
                        PhuCap=@PhuCap,
                        Thuong=@Thuong,
                        KhauTru=@KhauTru,
                        TongLuong=@TongLuong
                    WHERE MaLuong=@MaLuong";

            SqlParameter[] para =
            {
                new SqlParameter("@MaNV",l.MaNV),
                new SqlParameter("@Thang",l.Thang),
                new SqlParameter("@Nam",l.Nam),
                new SqlParameter("@LuongCoBan",l.LuongCoBan),
                new SqlParameter("@PhuCap",l.PhuCap),
                new SqlParameter("@Thuong",l.Thuong),
                new SqlParameter("@KhauTru",l.KhauTru),
                new SqlParameter("@TongLuong",l.TongLuong),
                new SqlParameter("@MaLuong",l.MaLuong)
            };

            return db.ExecuteNonQuery(sql, para);
        }

        public int Xoa(int ma)
        {
            string sql = "DELETE FROM Luong WHERE MaLuong=@Ma";

            SqlParameter[] para =
            {
                new SqlParameter("@Ma",ma)
            };

            return db.ExecuteNonQuery(sql, para);
        }
    }
}