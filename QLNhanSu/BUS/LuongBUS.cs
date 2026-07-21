using System.Data;
using QLNhanSu.DAL;
using QLNhanSu.DTO;

namespace QLNhanSu.BUS
{
    public class LuongBUS
    {
        LuongDAL dal = new LuongDAL();

        public DataTable GetLuong()
        {
            return dal.GetLuong();
        }

        public int Them(LuongDTO l)
        {
            return dal.Them(l);
        }

        public int Sua(LuongDTO l)
        {
            return dal.Sua(l);
        }

        public int Xoa(int ma)
        {
            return dal.Xoa(ma);
        }
    }
}