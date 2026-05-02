using _473_VoMinhTu_Thuchanh5.BUS;
using _473_VoMinhTu_Thuchanh5.DTO;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _473_VoMinhTu_Thuchanh5
{
    public partial class frmNhap : Form
    {
        public frmNhap()
        {
            InitializeComponent();
        }
        LaptopBUS laptopBUS;
        LaptopDTO laptopInfo;

        private void frmNhap_Load(object sender, EventArgs e)
        {
            laptopBUS = new LaptopBUS();
            laptopInfo = new LaptopDTO();
            cboHang.SelectedIndex = 0;
        }
        private void getData()
        {
            laptopInfo.Hang = cboHang.Text;
            laptopInfo.DongSP = txtDongSP.Text.Trim().ToUpper();
            laptopInfo.TenSP = txtTenSP.Text.Trim();
            laptopInfo.TSKT = txtTSKT.Text.Trim();
            float gia;
            string giaText = txtGia.Text.Replace(",", ".");
            if (float.TryParse(giaText,
                System.Globalization.NumberStyles.Float,
                System.Globalization.CultureInfo.InvariantCulture,
                out gia))
            {
                laptopInfo.Gia = gia;
            }
            else
            {
                MessageBox.Show("Giá không hợp lệ!", "Lỗi",MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtGia.Focus();
                return;
            }

            laptopBUS.info = laptopInfo;
        }
        private void btnThem_Click(object sender, EventArgs e)
        {
            txtDongSP.Clear();
            txtTenSP.Clear();
            txtTSKT.Clear();
            txtGia.Clear();
            cboHang.SelectedIndex = 0;
            txtDongSP.Focus();
        }

        private void btnGhi_Click(object sender, EventArgs e)
        {
            getData();
            if (laptopBUS.insert())
            {
                MessageBox.Show("Ghi thành công!", "Thông báo",MessageBoxButtons.OK, MessageBoxIcon.Information);
                btnThem_Click(sender, e);
            }
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            var res= MessageBox.Show("Bạn có muốn thoát không?", "question", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if(res == DialogResult.Yes)
            {
                this.Close();
            }
        }

        private void txtDongSP_TextChanged(object sender, EventArgs e)
        {
            string res = txtDongSP.Text;
            if (cboHang.SelectedIndex == 0)
            {
                if (res != "X" && res != "M")
                {
                    errorProvider1.SetError(txtDongSP, "HP chỉ có dòng X hoặc M!");
                }
                else
                {
                    errorProvider1.SetError(txtDongSP, "");
                }
            }
            else if (cboHang.SelectedIndex == 1)
            {
                if (res != "N" && res != "F")
                {
                    errorProvider1.SetError(txtDongSP, "Dell chỉ có dòng N hoặc F!");
                }
                else
                {
                    errorProvider1.SetError(txtDongSP, "");
                }
            }
        }
    }
}
