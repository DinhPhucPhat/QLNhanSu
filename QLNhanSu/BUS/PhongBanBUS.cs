using System.Data;
using QLNhanSu.DAL;
using QLNhanSu.DTO;

namespace QLNhanSu.BUS
{
    public class PhongBanBUS
    {
        private PhongBanDAL dal =
            new PhongBanDAL();

        public DataTable GetPhongBan()
        {
            return dal.GetPhongBan();
        }

        public int Them(PhongBanDTO pb)
        {
            return dal.Them(pb);
        }

        public int Sua(PhongBanDTO pb)
        {
            return dal.Sua(pb);
        }

        public int Xoa(int maPhong)
        {
            return dal.Xoa(maPhong);
        }
    }
}