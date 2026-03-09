namespace Shop
{
    partial class DashBoard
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
            panelMenu = new Panel();
            btnProduct = new Button();
            btnThoat = new Button();
            btnBaoCao = new Button();
            btnNhapHang = new Button();
            btnBanHang = new Button();
            panelLogo = new Panel();
            lblLogo = new Label();
            btnLichSu = new Button();
            panelTitleBar = new Panel();
            lblTitle = new Label();
            panelDesktop = new Panel();
            lblWelcome = new Label();
            panelMenu.SuspendLayout();
            panelLogo.SuspendLayout();
            panelTitleBar.SuspendLayout();
            panelDesktop.SuspendLayout();
            SuspendLayout();
            // 
            // panelMenu
            // 
            panelMenu.BackColor = Color.FromArgb(51, 51, 76);
            panelMenu.Controls.Add(btnLichSu);
            panelMenu.Controls.Add(btnProduct);
            panelMenu.Controls.Add(btnThoat);
            panelMenu.Controls.Add(btnBaoCao);
            panelMenu.Controls.Add(btnNhapHang);
            panelMenu.Controls.Add(btnBanHang);
            
            panelMenu.Controls.Add(panelLogo);
            panelMenu.Dock = DockStyle.Left;
            panelMenu.Location = new Point(0, 0);
            panelMenu.Margin = new Padding(5);
            panelMenu.Name = "panelMenu";
            panelMenu.Size = new Size(358, 930);
            panelMenu.TabIndex = 0;
            // 
            // btnProduct
            // 
            btnProduct.Dock = DockStyle.Top;
            btnProduct.FlatAppearance.BorderSize = 0;
            btnProduct.FlatStyle = FlatStyle.Flat;
            btnProduct.Font = new Font("Segoe UI", 10F);
            btnProduct.ForeColor = Color.Gainsboro;
            btnProduct.Location = new Point(0, 377);
            btnProduct.Margin = new Padding(5);
            btnProduct.Name = "btnProduct";
            btnProduct.Padding = new Padding(20, 0, 0, 0);
            btnProduct.Size = new Size(358, 86);
            btnProduct.TabIndex = 7;
            btnProduct.Text = "Sản Phẩm";
            btnProduct.TextAlign = ContentAlignment.MiddleLeft;
            btnProduct.UseVisualStyleBackColor = true;
            btnProduct.Click += btnProduct_Click;
            // 
            // btnThoat
            // 
            btnThoat.Dock = DockStyle.Bottom;
            btnThoat.FlatAppearance.BorderSize = 0;
            btnThoat.FlatStyle = FlatStyle.Flat;
            btnThoat.Font = new Font("Segoe UI", 10F);
            btnThoat.ForeColor = Color.Gainsboro;
            btnThoat.Location = new Point(0, 834);
            btnThoat.Margin = new Padding(5);
            btnThoat.Name = "btnThoat";
            btnThoat.Padding = new Padding(20, 0, 0, 0);
            btnThoat.Size = new Size(358, 96);
            btnThoat.TabIndex = 6;
            btnThoat.Text = "Thoát";
            btnThoat.TextAlign = ContentAlignment.MiddleLeft;
            btnThoat.UseVisualStyleBackColor = true;
            btnThoat.Click += btnThoat_Click;
            // 
            // btnBaoCao
            // 
            btnBaoCao.Dock = DockStyle.Top;
            btnBaoCao.FlatAppearance.BorderSize = 0;
            btnBaoCao.FlatStyle = FlatStyle.Flat;
            btnBaoCao.Font = new Font("Segoe UI", 10F);
            btnBaoCao.ForeColor = Color.Gainsboro;
            btnBaoCao.Location = new Point(0, 291);
            btnBaoCao.Margin = new Padding(5);
            btnBaoCao.Name = "btnBaoCao";
            btnBaoCao.Padding = new Padding(20, 0, 0, 0);
            btnBaoCao.Size = new Size(358, 86);
            btnBaoCao.TabIndex = 4;
            btnBaoCao.Text = "Báo Cáo Doanh Thu";
            btnBaoCao.TextAlign = ContentAlignment.MiddleLeft;
            btnBaoCao.UseVisualStyleBackColor = true;
            btnBaoCao.Click += btnBaoCao_Click;
            // 
            // btnNhapHang
            // 
            btnNhapHang.Dock = DockStyle.Top;
            btnNhapHang.FlatAppearance.BorderSize = 0;
            btnNhapHang.FlatStyle = FlatStyle.Flat;
            btnNhapHang.Font = new Font("Segoe UI", 10F);
            btnNhapHang.ForeColor = Color.Gainsboro;
            btnNhapHang.Location = new Point(0, 205);
            btnNhapHang.Margin = new Padding(5);
            btnNhapHang.Name = "btnNhapHang";
            btnNhapHang.Padding = new Padding(20, 0, 0, 0);
            btnNhapHang.Size = new Size(358, 86);
            btnNhapHang.TabIndex = 2;
            btnNhapHang.Text = "Nhập Hàng";
            btnNhapHang.TextAlign = ContentAlignment.MiddleLeft;
            btnNhapHang.UseVisualStyleBackColor = true;
            btnNhapHang.Click += btnNhapHang_Click;
            // 
            // btnBanHang
            // 
            btnBanHang.Dock = DockStyle.Top;
            btnBanHang.FlatAppearance.BorderSize = 0;
            btnBanHang.FlatStyle = FlatStyle.Flat;
            btnBanHang.Font = new Font("Segoe UI", 10F);
            btnBanHang.ForeColor = Color.Gainsboro;
            btnBanHang.Location = new Point(0, 128);
            btnBanHang.Margin = new Padding(5);
            btnBanHang.Name = "btnBanHang";
            btnBanHang.Padding = new Padding(20, 0, 0, 0);
            btnBanHang.Size = new Size(358, 77);
            btnBanHang.TabIndex = 1;
            btnBanHang.Text = "Bán Hàng";
            btnBanHang.TextAlign = ContentAlignment.MiddleLeft;
            btnBanHang.UseVisualStyleBackColor = true;
            btnBanHang.Click += btnBanHang_Click;
            // 
            // panelLogo
            // 
            panelLogo.BackColor = Color.FromArgb(39, 39, 58);
            panelLogo.Controls.Add(lblLogo);
            panelLogo.Dock = DockStyle.Top;
            panelLogo.Location = new Point(0, 0);
            panelLogo.Margin = new Padding(5);
            panelLogo.Name = "panelLogo";
            panelLogo.Size = new Size(358, 128);
            panelLogo.TabIndex = 0;
            // 
            // lblLogo
            // 
            lblLogo.Dock = DockStyle.Fill;
            lblLogo.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblLogo.ForeColor = Color.White;
            lblLogo.Location = new Point(0, 0);
            lblLogo.Margin = new Padding(5, 0, 5, 0);
            lblLogo.Name = "lblLogo";
            lblLogo.Size = new Size(358, 128);
            lblLogo.TabIndex = 0;
            lblLogo.Text = "TẠP HÓA SỐ";
            lblLogo.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // btnLichSu
            // 
            btnLichSu.Dock = DockStyle.Top;
            btnLichSu.FlatAppearance.BorderSize = 0;
            btnLichSu.FlatStyle = FlatStyle.Flat;
            btnLichSu.Font = new Font("Segoe UI", 10F);
            btnLichSu.ForeColor = Color.Gainsboro;
            btnLichSu.Location = new Point(0, 463);
            btnLichSu.Margin = new Padding(5);
            btnLichSu.Name = "btnLichSu";
            btnLichSu.Padding = new Padding(20, 0, 0, 0);
            btnLichSu.Size = new Size(358, 86);
            btnLichSu.TabIndex = 7;
            btnLichSu.Text = "Lịch Sử";
            btnLichSu.TextAlign = ContentAlignment.MiddleLeft;
            btnLichSu.UseVisualStyleBackColor = true;
            btnLichSu.Click += btnLichSu_Click;
            // 
            // panelTitleBar
            // 
            panelTitleBar.BackColor = Color.FromArgb(0, 150, 136);
            panelTitleBar.Controls.Add(lblTitle);
            panelTitleBar.Dock = DockStyle.Top;
            panelTitleBar.Location = new Point(358, 0);
            panelTitleBar.Margin = new Padding(5);
            panelTitleBar.Name = "panelTitleBar";
            panelTitleBar.Size = new Size(1404, 128);
            panelTitleBar.TabIndex = 1;
            // 
            // lblTitle
            // 
            lblTitle.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblTitle.ForeColor = Color.White;
            lblTitle.Location = new Point(569, 35);
            lblTitle.Margin = new Padding(5, 0, 5, 0);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(276, 59);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "TRANG CHỦ";
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // panelDesktop
            // 
            panelDesktop.Controls.Add(lblWelcome);
            panelDesktop.Dock = DockStyle.Fill;
            panelDesktop.Location = new Point(358, 128);
            panelDesktop.Margin = new Padding(5);
            panelDesktop.Name = "panelDesktop";
            panelDesktop.Size = new Size(1404, 802);
            panelDesktop.TabIndex = 2;
            // 
            // lblWelcome
            // 
            lblWelcome.Dock = DockStyle.Fill;
            lblWelcome.Font = new Font("Segoe UI Light", 20F);
            lblWelcome.ForeColor = Color.DimGray;
            lblWelcome.Location = new Point(0, 0);
            lblWelcome.Margin = new Padding(5, 0, 5, 0);
            lblWelcome.Name = "lblWelcome";
            lblWelcome.Size = new Size(1404, 802);
            lblWelcome.TabIndex = 0;
            lblWelcome.Text = "Chào mừng bạn trở lại!";
            lblWelcome.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // DashBoard
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(1762, 930);
            Controls.Add(panelDesktop);
            Controls.Add(panelTitleBar);
            Controls.Add(panelMenu);
            Margin = new Padding(5);
            Name = "DashBoard";
            Text = "Phần mềm quản lý bán hàng";
            WindowState = FormWindowState.Maximized;
            Load += DashBoard_Load;
            panelMenu.ResumeLayout(false);
            panelLogo.ResumeLayout(false);
            panelTitleBar.ResumeLayout(false);
            panelTitleBar.PerformLayout();
            panelDesktop.ResumeLayout(false);
            ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panelMenu;
        private System.Windows.Forms.Button btnBanHang;
        private System.Windows.Forms.Panel panelLogo;
        private System.Windows.Forms.Button btnThoat;
        private System.Windows.Forms.Button btnLichSu;
        private System.Windows.Forms.Button btnHoiVien;
        private System.Windows.Forms.Button btnBaoCao;
        private System.Windows.Forms.Button btnNhapHang;
        private System.Windows.Forms.Panel panelTitleBar;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblLogo;
        private System.Windows.Forms.Panel panelDesktop;
        private System.Windows.Forms.Label lblWelcome;
        private Button btnProduct;
    }
}