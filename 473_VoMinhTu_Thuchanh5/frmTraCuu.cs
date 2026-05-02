using _473_VoMinhTu_Thuchanh5.BUS;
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
    public partial class frmTraCuu : Form
    {
        LaptopBUS laptopBUS = new LaptopBUS();
        public frmTraCuu()
        {
            InitializeComponent();
        }
        private void getData()
        {
            DataTable dt;
            if (cboHang.Text == "Tất cả")
                dt = laptopBUS.getDSLaptop();
            else if (string.IsNullOrEmpty(cboDong.Text))
                dt = laptopBUS.getDSLaptop(cboHang.Text);
            else
                dt = laptopBUS.getDSLaptop(cboHang.Text, cboDong.Text);
            dgvLaptop.DataSource = dt;
            txtSoLuong.Text = dt.Rows.Count.ToString();
            if (dgvLaptop.Columns.Count >= 3)
            {
                dgvLaptop.Columns[0].HeaderText = "Sản phẩm";
                dgvLaptop.Columns[0].Width = 100;
                dgvLaptop.Columns[1].Visible = false;
                dgvLaptop.Columns[2].Visible = false;
                dgvLaptop.Columns[3].HeaderText = "Thông số kỹ thuật";
                dgvLaptop.Columns[3].Width = 350;
                dgvLaptop.Columns[4].HeaderText = "Giá bán";
                dgvLaptop.Columns[4].Width = 100;
            }
        }
        private void frmTraCuu_Load(object sender, EventArgs e)
        {
            cboHang.SelectedIndex = 0;
            getData();
        }

        private void cboHang_SelectedIndexChanged(object sender, EventArgs e)
        {
            cboDong.Items.Clear();
            cboDong.Text = "";
            if (cboHang.Text == "HP")
            {
                cboDong.Items.Add("X");
                cboDong.Items.Add("M");
            }
            else if (cboHang.Text == "Dell")
            {
                cboDong.Items.Add("N");
                cboDong.Items.Add("F");
            }
            getData();
        }
        private void cboDong_SelectedIndexChanged(object sender, EventArgs e)
        {
            getData();
        }
        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
