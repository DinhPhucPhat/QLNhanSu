using System;

namespace QLNhanSu.DTO
{
    public class NhanVienDTO
    {
        public int MaNV { get; set; }

        public string HoTen { get; set; }

        public DateTime NgaySinh { get; set; }

        public string GioiTinh { get; set; }

        public string DiaChi { get; set; }

        public string SDT { get; set; }

        public string Email { get; set; }

        public DateTime NgayVaoLam { get; set; }

        public decimal LuongCoBan { get; set; }

        public int MaPhong { get; set; }

        public int MaChucVu { get; set; }
    }
}