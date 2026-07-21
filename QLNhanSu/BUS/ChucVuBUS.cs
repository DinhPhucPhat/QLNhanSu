using System.Data;
using QLNhanSu.DAL;
using QLNhanSu.DTO;

namespace QLNhanSu.BUS
{
    public class ChucVuBUS
    {
        ChucVuDAL dal = new ChucVuDAL();

        public DataTable GetChucVu()
        {
            return dal.GetChucVu();
        }

        public int Them(ChucVuDTO cv)
        {
            return dal.Them(cv);
        }

        public int Sua(ChucVuDTO cv)
        {
            return dal.Sua(cv);
        }

        public int Xoa(int ma)
        {
            return dal.Xoa(ma);
        }
    }
}