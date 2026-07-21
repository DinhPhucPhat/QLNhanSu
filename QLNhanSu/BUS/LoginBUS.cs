using System.Data;
using QLNhanSu.DAL;

namespace QLNhanSu.BUS
{
    public class LoginBUS
    {
        private LoginDAL dal = new LoginDAL();

        public DataTable DangNhap(string tenDangNhap, string matKhau)
        {
            return dal.DangNhap(tenDangNhap, matKhau);
        }
    }
}