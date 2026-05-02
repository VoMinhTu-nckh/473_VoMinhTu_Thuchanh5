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
    public partial class controllerfrm : Form
    {
        public controllerfrm()
        {
            InitializeComponent();
        }
        private void btnQLHocSinh_Click(object sender, EventArgs e)
        {
            pnlShow.Controls.Clear();
            main frm = new main();
            frm.TopLevel = false;
            frm.FormBorderStyle = FormBorderStyle.None;
            frm.Dock = DockStyle.Fill;
            pnlShow.Controls.Add(frm);
            pnlShow.Tag = frm;
            frm.Show();
        }

        private void btnNhap_Click(object sender, EventArgs e)
        {
            pnlShow.Controls.Clear();
            frmNhap frm = new frmNhap();
            frm.TopLevel = false;
            frm.FormBorderStyle = FormBorderStyle.None;
            frm.Dock = DockStyle.Fill;
            pnlShow.Controls.Add(frm);
            pnlShow.Tag = frm;
            frm.Show();
        }

        private void btnTracuu_Click(object sender, EventArgs e)
        {
            pnlShow.Controls.Clear();
            frmTraCuu frm = new frmTraCuu();
            frm.TopLevel = false;
            frm.FormBorderStyle = FormBorderStyle.None;
            frm.Dock = DockStyle.Fill;
            pnlShow.Controls.Add(frm);
            pnlShow.Tag = frm;
            frm.Show();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            var res= MessageBox.Show("Bạn có muốn thoát không?", "question", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (res == DialogResult.Yes)
            {
                Application.Exit();
            }
        }
    }
}
