namespace _473_VoMinhTu_Thuchanh5
{
    partial class controllerfrm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.pnlControl = new System.Windows.Forms.Panel();
            this.btnQLHocSinh = new System.Windows.Forms.Button();
            this.pnlShow = new System.Windows.Forms.Panel();
            this.btnNhap = new System.Windows.Forms.Button();
            this.btnTracuu = new System.Windows.Forms.Button();
            this.btnExit = new System.Windows.Forms.Button();
            this.pnlControl.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlControl
            // 
            this.pnlControl.Controls.Add(this.btnExit);
            this.pnlControl.Controls.Add(this.btnTracuu);
            this.pnlControl.Controls.Add(this.btnNhap);
            this.pnlControl.Controls.Add(this.btnQLHocSinh);
            this.pnlControl.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlControl.Location = new System.Drawing.Point(0, 0);
            this.pnlControl.Name = "pnlControl";
            this.pnlControl.Size = new System.Drawing.Size(154, 551);
            this.pnlControl.TabIndex = 0;
            // 
            // btnQLHocSinh
            // 
            this.btnQLHocSinh.Location = new System.Drawing.Point(24, 115);
            this.btnQLHocSinh.Name = "btnQLHocSinh";
            this.btnQLHocSinh.Size = new System.Drawing.Size(94, 52);
            this.btnQLHocSinh.TabIndex = 0;
            this.btnQLHocSinh.Text = "Quản lý học sinh";
            this.btnQLHocSinh.UseVisualStyleBackColor = true;
            this.btnQLHocSinh.Click += new System.EventHandler(this.btnQLHocSinh_Click);
            // 
            // pnlShow
            // 
            this.pnlShow.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlShow.Location = new System.Drawing.Point(154, 0);
            this.pnlShow.Name = "pnlShow";
            this.pnlShow.Size = new System.Drawing.Size(1033, 551);
            this.pnlShow.TabIndex = 1;
            // 
            // btnNhap
            // 
            this.btnNhap.Location = new System.Drawing.Point(24, 199);
            this.btnNhap.Name = "btnNhap";
            this.btnNhap.Size = new System.Drawing.Size(94, 52);
            this.btnNhap.TabIndex = 1;
            this.btnNhap.Text = "Nhập dữ liệu Laptop";
            this.btnNhap.UseVisualStyleBackColor = true;
            this.btnNhap.Click += new System.EventHandler(this.btnNhap_Click);
            // 
            // btnTracuu
            // 
            this.btnTracuu.Location = new System.Drawing.Point(24, 283);
            this.btnTracuu.Name = "btnTracuu";
            this.btnTracuu.Size = new System.Drawing.Size(94, 52);
            this.btnTracuu.TabIndex = 2;
            this.btnTracuu.Text = "Tra cứu dữ liệu laptop";
            this.btnTracuu.UseVisualStyleBackColor = true;
            this.btnTracuu.Click += new System.EventHandler(this.btnTracuu_Click);
            // 
            // btnExit
            // 
            this.btnExit.Location = new System.Drawing.Point(24, 367);
            this.btnExit.Name = "btnExit";
            this.btnExit.Size = new System.Drawing.Size(94, 52);
            this.btnExit.TabIndex = 3;
            this.btnExit.Text = "Thoát";
            this.btnExit.UseVisualStyleBackColor = true;
            this.btnExit.Click += new System.EventHandler(this.btnExit_Click);
            // 
            // controllerfrm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1187, 551);
            this.Controls.Add(this.pnlShow);
            this.Controls.Add(this.pnlControl);
            this.Name = "controllerfrm";
            this.Text = "controllerfrm";
            this.pnlControl.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlControl;
        private System.Windows.Forms.Button btnQLHocSinh;
        private System.Windows.Forms.Panel pnlShow;
        private System.Windows.Forms.Button btnTracuu;
        private System.Windows.Forms.Button btnNhap;
        private System.Windows.Forms.Button btnExit;
    }
}