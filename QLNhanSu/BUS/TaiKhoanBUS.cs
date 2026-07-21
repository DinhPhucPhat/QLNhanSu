using System.Data;
using QLNhanSu.DAL;
using QLNhanSu.DTO;

namespace QLNhanSu.BUS
{
    public class TaiKhoanBUS
    {
        private TaiKhoanDAL dal = new TaiKhoanDAL();

        public DataTable GetTaiKhoan()
        {
            return dal.GetTaiKhoan();
        }

        public int Them(TaiKhoanDTO tk)
        {
            return dal.Them(tk);
        }

        public int Sua(TaiKhoanDTO tk)
        {
            return dal.Sua(tk);
        }

        public int Xoa(string tenDangNhap)
        {
            return dal.Xoa(tenDangNhap);
        }

        public bool DangNhap(
            string tenDangNhap,
            string matKhau)
        {
            return dal.DangNhap(
                tenDangNhap,
                matKhau);
        }

        public string GetVaiTro(
            string tenDangNhap,
            string matKhau)
        {
            return dal.GetVaiTro(
                tenDangNhap,
                matKhau);
        }
    }
}