using _473_VoMinhTu_Thuchanh5.DAO;
using _473_VoMinhTu_Thuchanh5.DTO;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _473_VoMinhTu_Thuchanh5.BUS
{
    internal class LaptopBUS
    {
        private LaptopDAO data = new LaptopDAO();
        public LaptopDTO info { get; set; }
        public LaptopBUS()
        {
            DataProvider.connectionString = "Data Source=LAPTOP-OR69R0KC\\VMTU;Initial Catalog=LAPTOPS;User ID=sa;Password=sa;";
            DataProvider provider = new DataProvider();
            provider.connect();
        }

        public DataTable getDSLaptop()
        {
            return data.getDSLaptop();
        }
        public DataTable getDSLaptop(string hang)
        {
            return data.getDSLaptop(hang);
        }
        public DataTable getDSLaptop(string hang, string dongSP)
        {
            return data.getDSLaptop(hang, dongSP);
        }
        public bool insert()
        {
            if (string.IsNullOrWhiteSpace(info.TenSP))
            {
                MessageBox.Show("Tên sản phẩm không được trống!", "Lỗi",MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            if (info.Gia < 0)
            {
                MessageBox.Show("Giá không hợp lệ!", "Lỗi",MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            if (info.Hang == "HP" &&info.DongSP != "X" && info.DongSP != "M")
            {
                MessageBox.Show("HP chỉ có dòng X hoặc M!", "Lỗi",MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            if (info.Hang == "Dell" &&info.DongSP != "N" && info.DongSP != "F")
            {
                MessageBox.Show("Dell chỉ có dòng N hoặc F!", "Lỗi",MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            try
            {
                data.insert(info.Hang, info.DongSP, info.TenSP,info.TSKT, info.Gia);
                return true;
            }
            catch (System.Exception ex)
            {
                MessageBox.Show("Lỗi thêm: " + ex.Message);
                return false;
            }
        }
    }
}
