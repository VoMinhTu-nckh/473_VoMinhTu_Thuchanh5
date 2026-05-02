using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _473_VoMinhTu_Thuchanh5
{
    internal class HocSinhBUS
    {
        private HocSinhDAO data = new HocSinhDAO();
        public HocSinhDTO info { get; set; }
        public DataTable getDSHocSinh()
        {
            return data.getDSHocSinh();
        }
        public DataTable getDSHocSinh(string maMalop)
        {
            return data.getDSHocSinh(maMalop);
        }
        public bool insert()
        {
            try
            {
                data.insert(info.MaHS, info.TenHS, info.NgaySinh,info.DiaChi, info.DTB, info.MaLop);
                return true;
            }
            catch (System.Exception ex)
            {
                MessageBox.Show("Lỗi thêm dữ liệu: " + ex.Message);
                return false;
            }
        }
        public bool update()
        {
            try
            {
                data.update(info.MaHS, info.TenHS, info.NgaySinh,info.DiaChi, info.DTB, info.MaLop);
                return true;
            }
            catch (System.Exception ex)
            {
                MessageBox.Show("Lỗi sửa dữ liệu: " + ex.Message);
                return false;
            }
        }
        public bool delete()
        {
            try
            {
                data.delete(info.MaHS);
                return true;
            }
            catch (System.Exception ex)
            {
                MessageBox.Show("Lỗi xóa dữ liệu: " + ex.Message);
                return false;
            }
        }
    }
}
