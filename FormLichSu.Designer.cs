namespace Shop
{
    partial class FormLichSu
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            panelTop = new Panel();
            dtpTo = new DateTimePicker();
            dtpFrom = new DateTimePicker();
            btnLoc = new Button();
            lblDenNgay = new Label();
            lblTuNgay = new Label();
            tabControlLichSu = new TabControl();
            tabBanHang = new TabPage();
            dgvHoaDonBan = new DataGridView();
            tabNhapHang = new TabPage();
            dgvHoaDonNhap = new DataGridView();
            panelTop.SuspendLayout();
            tabControlLichSu.SuspendLayout();
            tabBanHang.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvHoaDonBan).BeginInit();
            tabNhapHang.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvHoaDonNhap).BeginInit();
            SuspendLayout();
            // 
            // panelTop
            // 
            panelTop.BackColor = Color.WhiteSmoke;
            panelTop.Controls.Add(dtpTo);
            panelTop.Controls.Add(dtpFrom);
            panelTop.Controls.Add(btnLoc);
            panelTop.Controls.Add(lblDenNgay);
            panelTop.Controls.Add(lblTuNgay);
            panelTop.Dock = DockStyle.Top;
            panelTop.Location = new Point(0, 0);
            panelTop.Name = "panelTop";
            panelTop.Size = new Size(1571, 140);
            panelTop.TabIndex = 1;
            // 
            // dtpTo
            // 
            dtpTo.Format = DateTimePickerFormat.Short;
            dtpTo.Location = new Point(410, 50);
            dtpTo.Name = "dtpTo";
            dtpTo.Size = new Size(208, 39);
            dtpTo.TabIndex = 7;
            // 
            // dtpFrom
            // 
            dtpFrom.Format = DateTimePickerFormat.Short;
            dtpFrom.Location = new Point(105, 50);
            dtpFrom.Name = "dtpFrom";
            dtpFrom.Size = new Size(205, 39);
            dtpFrom.TabIndex = 6;
            // 
            // btnLoc
            // 
            btnLoc.BackColor = Color.SeaGreen;
            btnLoc.Location = new Point(754, 21);
            btnLoc.Name = "btnLoc";
            btnLoc.Size = new Size(200, 100);
            btnLoc.TabIndex = 0;
            btnLoc.Text = "Lọc";
            btnLoc.UseVisualStyleBackColor = false;
            btnLoc.Click += btnLoc_Click;
            // 
            // lblDenNgay
            // 
            lblDenNgay.Location = new Point(0, 0);
            lblDenNgay.Name = "lblDenNgay";
            lblDenNgay.Size = new Size(100, 23);
            lblDenNgay.TabIndex = 3;
            // 
            // lblTuNgay
            // 
            lblTuNgay.Location = new Point(0, 0);
            lblTuNgay.Name = "lblTuNgay";
            lblTuNgay.Size = new Size(100, 23);
            lblTuNgay.TabIndex = 5;
            // 
            // tabControlLichSu
            // 
            tabControlLichSu.Controls.Add(tabBanHang);
            tabControlLichSu.Controls.Add(tabNhapHang);
            tabControlLichSu.Dock = DockStyle.Fill;
            tabControlLichSu.Location = new Point(0, 140);
            tabControlLichSu.Name = "tabControlLichSu";
            tabControlLichSu.SelectedIndex = 0;
            tabControlLichSu.Size = new Size(1571, 774);
            tabControlLichSu.TabIndex = 0;
            // 
            // tabBanHang
            // 
            tabBanHang.Controls.Add(dgvHoaDonBan);
            tabBanHang.Location = new Point(8, 46);
            tabBanHang.Name = "tabBanHang";
            tabBanHang.Size = new Size(1555, 720);
            tabBanHang.TabIndex = 0;
            tabBanHang.Text = "Lịch sử Bán Hàng";
            // 
            // dgvHoaDonBan
            // 
            dgvHoaDonBan.AllowUserToAddRows = false;
            dgvHoaDonBan.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvHoaDonBan.BackgroundColor = Color.White;
            dgvHoaDonBan.ColumnHeadersHeight = 46;
            dgvHoaDonBan.Dock = DockStyle.Fill;
            dgvHoaDonBan.Location = new Point(0, 0);
            dgvHoaDonBan.Name = "dgvHoaDonBan";
            dgvHoaDonBan.ReadOnly = true;
            dgvHoaDonBan.RowHeadersWidth = 82;
            dgvHoaDonBan.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvHoaDonBan.Size = new Size(1555, 720);
            dgvHoaDonBan.TabIndex = 0;
            // 
            // tabNhapHang
            // 
            tabNhapHang.Controls.Add(dgvHoaDonNhap);
            tabNhapHang.Location = new Point(8, 46);
            tabNhapHang.Name = "tabNhapHang";
            tabNhapHang.Size = new Size(1555, 720);
            tabNhapHang.TabIndex = 1;
            tabNhapHang.Text = "Lịch sử Nhập Hàng";
            // 
            // dgvHoaDonNhap
            // 
            dgvHoaDonNhap.AllowUserToAddRows = false;
            dgvHoaDonNhap.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvHoaDonNhap.BackgroundColor = Color.White;
            dgvHoaDonNhap.ColumnHeadersHeight = 46;
            dgvHoaDonNhap.Dock = DockStyle.Fill;
            dgvHoaDonNhap.Location = new Point(0, 0);
            dgvHoaDonNhap.Name = "dgvHoaDonNhap";
            dgvHoaDonNhap.ReadOnly = true;
            dgvHoaDonNhap.RowHeadersWidth = 82;
            dgvHoaDonNhap.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvHoaDonNhap.Size = new Size(1555, 720);
            dgvHoaDonNhap.TabIndex = 0;
            // 
            // FormLichSu
            // 
            ClientSize = new Size(1571, 914);
            Controls.Add(tabControlLichSu);
            Controls.Add(panelTop);
            Name = "FormLichSu";
            Text = "Lịch sử giao dịch";
            Load += FormLichSu_Load;
            panelTop.ResumeLayout(false);
            tabControlLichSu.ResumeLayout(false);
            tabBanHang.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvHoaDonBan).EndInit();
            tabNhapHang.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvHoaDonNhap).EndInit();
            ResumeLayout(false);
        }
        private System.Windows.Forms.Panel panelTop;
        private System.Windows.Forms.Button btnLoc;
        private System.Windows.Forms.Label lblDenNgay;
        private System.Windows.Forms.Label lblTuNgay;
        private System.Windows.Forms.TabControl tabControlLichSu;
        private System.Windows.Forms.TabPage tabBanHang;
        private System.Windows.Forms.DataGridView dgvHoaDonBan;
        private System.Windows.Forms.TabPage tabNhapHang;
        private System.Windows.Forms.DataGridView dgvHoaDonNhap;
        private DateTimePicker dtpFrom;
        private DateTimePicker dtpTo;
    }
}