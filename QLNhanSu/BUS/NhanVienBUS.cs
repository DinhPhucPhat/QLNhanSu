using System.Data;
using QLNhanSu.DAL;
using QLNhanSu.DTO;

namespace QLNhanSu.BUS
{
    public class NhanVienBUS
    {
        NhanVienDAL dal = new NhanVienDAL();

        public DataTable GetNhanVien()
        {
            return dal.GetNhanVien();
        }

        public int Them(NhanVienDTO nv)
        {
            return dal.Them(nv);
        }

        public int Sua(NhanVienDTO nv)
        {
            return dal.Sua(nv);
        }

        public int Xoa(int maNV)
        {
            return dal.Xoa(maNV);
        }
    }
}