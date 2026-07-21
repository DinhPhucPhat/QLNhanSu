using System.Data;
using QLNhanSu.DAL;
using QLNhanSu.DTO;

namespace QLNhanSu.BUS
{
    public class ChamCongBUS
    {
        ChamCongDAL dal = new ChamCongDAL();

        public DataTable GetChamCong()
        {
            return dal.GetChamCong();
        }

        public int Them(ChamCongDTO cc)
        {
            return dal.Them(cc);
        }

        public int Sua(ChamCongDTO cc)
        {
            return dal.Sua(cc);
        }

        public int Xoa(int ma)
        {
            return dal.Xoa(ma);
        }
    }
}