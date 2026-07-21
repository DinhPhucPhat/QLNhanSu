using System.Data;
using System.Data.SqlClient;
using QLNhanSu.DTO;

namespace QLNhanSu.DAL
{
    public class NhanVienDAL
    {
        Database db = new Database();

        //Lấy danh sách nhân viên
        public DataTable GetNhanVien()
        {
            string sql = @"
                SELECT nv.MaNV,
                       nv.HoTen,
                       nv.NgaySinh,
                       nv.GioiTinh,
                       nv.DiaChi,
                       nv.SDT,
                       nv.Email,
                       nv.NgayVaoLam,
                       nv.LuongCoBan,
                       nv.MaPhong,
                       nv.MaChucVu,
                       pb.TenPhong,
                       cv.TenChucVu
                FROM NhanVien nv
                LEFT JOIN PhongBan pb ON nv.MaPhong = pb.MaPhong
                LEFT JOIN ChucVu cv ON nv.MaChucVu = cv.MaChucVu";

            return db.Execute(sql);
        }

        //Thêm nhân viên
        public int Them(NhanVienDTO nv)
        {
            string sql = @"
                INSERT INTO NhanVien
                (
                    HoTen,
                    NgaySinh,
                    GioiTinh,
                    DiaChi,
                    SDT,
                    Email,
                    NgayVaoLam,
                    LuongCoBan,
                    MaPhong,
                    MaChucVu
                )
                VALUES
                (
                    @HoTen,
                    @NgaySinh,
                    @GioiTinh,
                    @DiaChi,
                    @SDT,
                    @Email,
                    @NgayVaoLam,
                    @LuongCoBan,
                    @MaPhong,
                    @MaChucVu
                )";

            SqlParameter[] para =
            {
                new SqlParameter("@HoTen", nv.HoTen),
                new SqlParameter("@NgaySinh", nv.NgaySinh),
                new SqlParameter("@GioiTinh", nv.GioiTinh),
                new SqlParameter("@DiaChi", nv.DiaChi),
                new SqlParameter("@SDT", nv.SDT),
                new SqlParameter("@Email", nv.Email),
                new SqlParameter("@NgayVaoLam", nv.NgayVaoLam),
                new SqlParameter("@LuongCoBan", nv.LuongCoBan),
                new SqlParameter("@MaPhong", nv.MaPhong),
                new SqlParameter("@MaChucVu", nv.MaChucVu)
            };

            return db.ExecuteNonQuery(sql, para);
        }

        //Sửa nhân viên
        public int Sua(NhanVienDTO nv)
        {
            string sql = @"
                UPDATE NhanVien
                SET
                    HoTen = @HoTen,
                    NgaySinh = @NgaySinh,
                    GioiTinh = @GioiTinh,
                    DiaChi = @DiaChi,
                    SDT = @SDT,
                    Email = @Email,
                    NgayVaoLam = @NgayVaoLam,
                    LuongCoBan = @LuongCoBan,
                    MaPhong = @MaPhong,
                    MaChucVu = @MaChucVu
                WHERE MaNV = @MaNV";

            SqlParameter[] para =
            {
                new SqlParameter("@MaNV", nv.MaNV),
                new SqlParameter("@HoTen", nv.HoTen),
                new SqlParameter("@NgaySinh", nv.NgaySinh),
                new SqlParameter("@GioiTinh", nv.GioiTinh),
                new SqlParameter("@DiaChi", nv.DiaChi),
                new SqlParameter("@SDT", nv.SDT),
                new SqlParameter("@Email", nv.Email),
                new SqlParameter("@NgayVaoLam", nv.NgayVaoLam),
                new SqlParameter("@LuongCoBan", nv.LuongCoBan),
                new SqlParameter("@MaPhong", nv.MaPhong),
                new SqlParameter("@MaChucVu", nv.MaChucVu)
            };

            return db.ExecuteNonQuery(sql, para);
        }

        //Xóa nhân viên
        public int Xoa(int maNV)
        {
            string sql = "DELETE FROM NhanVien WHERE MaNV = @MaNV";

            SqlParameter[] para =
            {
                new SqlParameter("@MaNV", maNV)
            };

            return db.ExecuteNonQuery(sql, para);
        }
    }
}