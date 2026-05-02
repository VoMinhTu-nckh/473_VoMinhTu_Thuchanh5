using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
namespace _473_VoMinhTu_Thuchanh5
{
    internal class LopBUS
    {
        private LopDAO data = new LopDAO();
        private LopDTO info { get; set; }
        public DataTable getDSLop()
        {
            return data.getDSLop();
        }
        public bool insert()
        {
            try
            {
                data.insert(info.MaLop, info.TenLop, info.SiSo);
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi thêm dữ liệu: " + ex.Message);
                return false;
            }
        }
        public bool update()
        {
            try
            {
                data.update(info.MaLop, info.TenLop, info.SiSo);
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi cập nhật dữ liệu: " + ex.Message);
                return false;
            }
        }
        public bool delete()
        {
            try
            {
                data.delete(info.MaLop);
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi Xóa dữ liệu: " + ex.Message);
                return false;
            }
        }
    }
}