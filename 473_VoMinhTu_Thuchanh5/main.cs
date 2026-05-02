using _473_VoMinhTu_Thuchanh5;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _473_VoMinhTu_Thuchanh5
{
    public partial class main : Form
    {
        HocSinhBUS hsBus;
        HocSinhDTO hsInfo;
        bool check = false;
        public main()
        {
            InitializeComponent();
        }
        private void getData()
        {
            hsInfo.MaHS = txtMaHS.Text;
            hsInfo.TenHS = txtTenHS.Text;
            hsInfo.NgaySinh = dtpNgaySinh.Value;
            hsInfo.DiaChi = txtDiaChi.Text;
            float.TryParse(txtDiemTB.Text, out float dtb);
            hsInfo.DTB = dtb;
            hsInfo.MaLop = (string)cmbLop.SelectedValue;
            hsBus.info = hsInfo;
        }
        private void DinhDangLuoi()
        {
            dgvHocSinh.ReadOnly = true;
            dgvHocSinh.Columns[0].HeaderText = "Mã HS";
            dgvHocSinh.Columns[0].Width = 70;
            dgvHocSinh.Columns[1].HeaderText = "Tên HS";
            dgvHocSinh.Columns[1].Width = 100;
            dgvHocSinh.Columns[2].HeaderText = "Ngày sinh";
            dgvHocSinh.Columns[2].Width = 90;
            dgvHocSinh.Columns[3].HeaderText = "Địa chỉ";
            dgvHocSinh.Columns[3].Width = 150;
            dgvHocSinh.Columns[4].HeaderText = "Điểm TB";
            dgvHocSinh.Columns[4].Width = 80;
            dgvHocSinh.Columns[5].HeaderText = "Lớp";
            dgvHocSinh.Columns[5].Width = 80;
        }
        private void BtnThoat_Click(object sender, EventArgs e)
        {
            var res = MessageBox.Show("Bạn có muốn thoát không?", "question", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (res == DialogResult.Yes)
            {
                this.Close();
            }
        }

        private void main_Load(object sender, EventArgs e)
        {
            DataProvider.connectionString = "Data Source=LAPTOP-OR69R0KC\\VMTU;Initial Catalog=QLHOCSINH;User ID=sa;Password=sa;";
            DataProvider provider = new DataProvider();
            provider.connect();
            hsBus = new HocSinhBUS();
            hsInfo = new HocSinhDTO();
            LopBUS lop = new LopBUS();
            DataTable dsLop = lop.getDSLop();
            cmbLop.DataSource = dsLop;
            cmbLop.DisplayMember = dsLop.Columns[1].ColumnName;
            cmbLop.ValueMember = dsLop.Columns[0].ColumnName;
            dgvHocSinh.DataSource = hsBus.getDSHocSinh();

            DinhDangLuoi();
            txtDiemTB.ReadOnly = true;
            txtDiaChi.ReadOnly = true;
            cmbLop.Enabled = false;
        }

        private void btnNew_Click(object sender, EventArgs e)
        {
            check = true;
            txtMaHS.Clear();
            txtTenHS.Clear();
            txtDiaChi.Clear();
            txtDiemTB.Clear();
            txtDiaChi.ReadOnly = false;
            txtDiemTB.ReadOnly = false;
            cmbLop.Enabled = true;
            cmbLop.SelectedIndex = 0;
            dtpNgaySinh.Value = DateTime.Now;
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            txtDiaChi.ReadOnly = false;
            txtDiemTB.ReadOnly = false;
            cmbLop.Enabled = true;
            cmbLop.SelectedIndex = 0;
        }
        private void cmbLop_SelectedIndexChanged(object sender, EventArgs e)
        {
            string maLop = cmbLop.SelectedValue?.ToString();
            if (!string.IsNullOrEmpty(maLop))
            {
                dgvHocSinh.DataSource = hsBus.getDSHocSinh(maLop);
                DinhDangLuoi();
            }
        }
        private void dgvHocSinh_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            DataGridViewSelectedCellCollection cell = dgvHocSinh.SelectedCells;
            if (cell.Count > 0)
            {
                check = false;
                DataGridViewRow row = dgvHocSinh.Rows[e.RowIndex];
                txtMaHS.Text = row.Cells["MaHS"].Value.ToString();
                txtTenHS.Text = row.Cells["TenHS"].Value.ToString();
                if (row.Cells["NgaySinh"].Value.ToString().Length > 0)
                    dtpNgaySinh.Value = DateTime.Parse(row.Cells["NgaySinh"].Value.ToString());
                txtDiaChi.Text = row.Cells["DiaChi"].Value.ToString();
                cmbLop.Text = row.Cells["TenLop"].Value.ToString();
                txtDiemTB.Text = row.Cells["DTB"].Value.ToString();
            }
        }
        private void btnLuu_Click(object sender, EventArgs e)
        {
            if (check == false)
            {
                getData();
                if (hsBus.update() == true)
                {
                    dgvHocSinh.DataSource = hsBus.getDSHocSinh();
                    MessageBox.Show("Sửa thành công");
                }
            }
            else
            {
                getData();
                if (hsBus.insert() == true)
                {
                    dgvHocSinh.DataSource = hsBus.getDSHocSinh();
                    MessageBox.Show("Thêm thành công");
                }
            }
            main_Load(sender, e);
        }
        private void btnXoa_Click(object sender, EventArgs e)
        {
            getData();
            if (hsBus.delete() == true)
            {
                dgvHocSinh.DataSource = hsBus.getDSHocSinh();
                MessageBox.Show("Xóa thành công");
            }
            main_Load(sender, e);
        }
    }
}
