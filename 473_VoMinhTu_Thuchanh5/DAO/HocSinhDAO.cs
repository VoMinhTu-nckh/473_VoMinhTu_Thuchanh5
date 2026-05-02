using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _473_VoMinhTu_Thuchanh5
{
    internal class HocSinhDAO
    {
        private DataProvider _provider = new DataProvider();
        public DataTable getDSHocSinh()
        {
            string sql = @"SELECT h.MaHS, h.TenHS, h.NgaySinh, h.DiaChi, h.DTB, l.TenLop FROM HOCSINH h, LOP l WHERE h.MaLop = l.MaLop";
            return _provider.executeQuery(sql);
        }
        public DataTable getDSHocSinh(string maMalop)
        {
            string sql = "SELECT h.MaHS, h.TenHS, h.NgaySinh, " +"h.DiaChi, h.DTB, l.TenLop " +"FROM HOCSINH h, LOP l " +"WHERE h.MaLop = l.MaLop AND h.MaLop = '" + maMalop + "'";
            return _provider.executeQuery(sql);
        }
        public void insert(string maHS, string tenHS, DateTime ngaySinh,string diaChi, float dtb, string maLop)
        {
            string sql = "INSERT INTO HOCSINH VALUES('" + maHS + "', N'" +tenHS + "', '" + ngaySinh.ToString("yyyy-MM-dd") +"', N'" + diaChi + "', " + dtb + ", '" + maLop + "')";
            _provider.executeNonQuery(sql);
        }
        public void update(string maHS, string tenHS, DateTime ngaySinh,string diaChi, float dtb, string maLop)
        {
            string sql = "UPDATE HOCSINH SET TenHS=N'" + tenHS +"', NgaySinh='" + ngaySinh.ToString("yyyy-MM-dd") +"', DiaChi=N'" + diaChi + "', DTB=" + dtb +", MaLop='" + maLop + "' WHERE MaHS='" + maHS + "'";
            _provider.executeNonQuery(sql);
        }
        public void delete(string maHS)
        {
            string sql = "DELETE FROM HOCSINH WHERE MaHS='" + maHS + "'";
            _provider.executeNonQuery(sql);
        }
    }
}