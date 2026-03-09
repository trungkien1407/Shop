namespace Shop
{
    partial class FormThongKe
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            pnlTop = new Panel();
            btnLoc = new Button();
            dtpTo = new DateTimePicker();
            lblDenNgay = new Label();
            dtpFrom = new DateTimePicker();
            lblTuNgay = new Label();
            btnThangNay = new Button();
            btnTuanNay = new Button();
            btnHnay = new Button();
            gbTongQuan = new GroupBox();
            lblChuyenKhoan = new Label();
            lblTienMat = new Label();
            label5 = new Label();
            label4 = new Label();
            lblTongLai = new Label();
            lblTongVon = new Label();
            lblTongDoanhThu = new Label();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            tlpGrids = new TableLayoutPanel();
            gbBanChay = new GroupBox();
            dgvBanChay = new DataGridView();
            gbBanE = new GroupBox();
            dgvBanE = new DataGridView();
            pnlTop.SuspendLayout();
            gbTongQuan.SuspendLayout();
            tlpGrids.SuspendLayout();
            gbBanChay.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvBanChay).BeginInit();
            gbBanE.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvBanE).BeginInit();
            SuspendLayout();
            // 
            // pnlTop
            // 
            pnlTop.Controls.Add(btnLoc);
            pnlTop.Controls.Add(dtpTo);
            pnlTop.Controls.Add(lblDenNgay);
            pnlTop.Controls.Add(dtpFrom);
            pnlTop.Controls.Add(lblTuNgay);
            pnlTop.Controls.Add(btnThangNay);
            pnlTop.Controls.Add(btnTuanNay);
            pnlTop.Controls.Add(btnHnay);
            pnlTop.Dock = DockStyle.Top;
            pnlTop.Location = new Point(0, 0);
            pnlTop.Name = "pnlTop";
            pnlTop.Size = new Size(1763, 163);
            pnlTop.TabIndex = 0;
            // 
            // btnLoc
            // 
            btnLoc.BackColor = Color.DodgerBlue;
            btnLoc.ForeColor = Color.White;
            btnLoc.Location = new Point(1472, 28);
            btnLoc.Name = "btnLoc";
            btnLoc.Size = new Size(200, 80);
            btnLoc.TabIndex = 7;
            btnLoc.Text = "LỌC DỮ LIỆU";
            btnLoc.UseVisualStyleBackColor = false;
            btnLoc.Click += btnLoc_Click;
            // 
            // dtpTo
            // 
            dtpTo.Format = DateTimePickerFormat.Short;
            dtpTo.Location = new Point(1202, 48);
            dtpTo.Name = "dtpTo";
            dtpTo.Size = new Size(216, 47);
            dtpTo.TabIndex = 6;
            // 
            // lblDenNgay
            // 
            lblDenNgay.AutoSize = true;
            lblDenNgay.Location = new Point(1044, 54);
            lblDenNgay.Name = "lblDenNgay";
            lblDenNgay.Size = new Size(152, 41);
            lblDenNgay.TabIndex = 5;
            lblDenNgay.Text = "Đến ngày:";
            // 
            // dtpFrom
            // 
            dtpFrom.Format = DateTimePickerFormat.Short;
            dtpFrom.Location = new Point(845, 48);
            dtpFrom.Name = "dtpFrom";
            dtpFrom.Size = new Size(193, 47);
            dtpFrom.TabIndex = 4;
            // 
            // lblTuNgay
            // 
            lblTuNgay.AutoSize = true;
            lblTuNgay.Location = new Point(707, 53);
            lblTuNgay.Name = "lblTuNgay";
            lblTuNgay.Size = new Size(132, 41);
            lblTuNgay.TabIndex = 3;
            lblTuNgay.Text = "Từ ngày:";
            // 
            // btnThangNay
            // 
            btnThangNay.Location = new Point(472, 23);
            btnThangNay.Name = "btnThangNay";
            btnThangNay.Size = new Size(166, 100);
            btnThangNay.TabIndex = 2;
            btnThangNay.Text = "Tháng này";
            btnThangNay.UseVisualStyleBackColor = true;
            btnThangNay.Click += btnThangNay_Click;
            // 
            // btnTuanNay
            // 
            btnTuanNay.Location = new Point(272, 23);
            btnTuanNay.Name = "btnTuanNay";
            btnTuanNay.Size = new Size(168, 100);
            btnTuanNay.TabIndex = 1;
            btnTuanNay.Text = "Tuần này";
            btnTuanNay.UseVisualStyleBackColor = true;
            btnTuanNay.Click += btnTuanNay_Click;
            // 
            // btnHnay
            // 
            btnHnay.Location = new Point(62, 23);
            btnHnay.Name = "btnHnay";
            btnHnay.Size = new Size(173, 100);
            btnHnay.TabIndex = 0;
            btnHnay.Text = "Hôm nay";
            btnHnay.UseVisualStyleBackColor = true;
            btnHnay.Click += btnHnay_Click;
            // 
            // gbTongQuan
            // 
            gbTongQuan.Controls.Add(lblChuyenKhoan);
            gbTongQuan.Controls.Add(lblTienMat);
            gbTongQuan.Controls.Add(label5);
            gbTongQuan.Controls.Add(label4);
            gbTongQuan.Controls.Add(lblTongLai);
            gbTongQuan.Controls.Add(lblTongVon);
            gbTongQuan.Controls.Add(lblTongDoanhThu);
            gbTongQuan.Controls.Add(label3);
            gbTongQuan.Controls.Add(label2);
            gbTongQuan.Controls.Add(label1);
            gbTongQuan.Dock = DockStyle.Top;
            gbTongQuan.Location = new Point(0, 163);
            gbTongQuan.Name = "gbTongQuan";
            gbTongQuan.Size = new Size(1763, 236);
            gbTongQuan.TabIndex = 1;
            gbTongQuan.TabStop = false;
            gbTongQuan.Text = "Tổng quan doanh thu";
            // 
            // lblChuyenKhoan
            // 
            lblChuyenKhoan.AutoSize = true;
            lblChuyenKhoan.Font = new Font("Segoe UI", 13.875F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblChuyenKhoan.ForeColor = Color.MediumSeaGreen;
            lblChuyenKhoan.Location = new Point(1538, 131);
            lblChuyenKhoan.Name = "lblChuyenKhoan";
            lblChuyenKhoan.Size = new Size(134, 50);
            lblChuyenKhoan.TabIndex = 9;
            lblChuyenKhoan.Text = "0 VNĐ";
            // 
            // lblTienMat
            // 
            lblTienMat.AutoSize = true;
            lblTienMat.Font = new Font("Segoe UI", 13.875F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTienMat.ForeColor = Color.MediumSeaGreen;
            lblTienMat.Location = new Point(1538, 34);
            lblTienMat.Name = "lblTienMat";
            lblTienMat.Size = new Size(134, 50);
            lblTienMat.TabIndex = 8;
            lblTienMat.Text = "0 VNĐ";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(1212, 141);
            label5.Name = "label5";
            label5.Size = new Size(216, 41);
            label5.TabIndex = 7;
            label5.Text = "Chuyển khoản:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(1212, 43);
            label4.Name = "label4";
            label4.Size = new Size(140, 41);
            label4.TabIndex = 6;
            label4.Text = "Tiền mặt:";
            // 
            // lblTongLai
            // 
            lblTongLai.AutoSize = true;
            lblTongLai.Font = new Font("Segoe UI", 13.875F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTongLai.ForeColor = Color.MediumSeaGreen;
            lblTongLai.Location = new Point(829, 96);
            lblTongLai.Name = "lblTongLai";
            lblTongLai.Size = new Size(134, 50);
            lblTongLai.TabIndex = 5;
            lblTongLai.Text = "0 VNĐ";
            // 
            // lblTongVon
            // 
            lblTongVon.AutoSize = true;
            lblTongVon.Font = new Font("Segoe UI", 13.875F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTongVon.ForeColor = Color.Orange;
            lblTongVon.Location = new Point(454, 96);
            lblTongVon.Name = "lblTongVon";
            lblTongVon.Size = new Size(134, 50);
            lblTongVon.TabIndex = 4;
            lblTongVon.Text = "0 VNĐ";
            // 
            // lblTongDoanhThu
            // 
            lblTongDoanhThu.AutoSize = true;
            lblTongDoanhThu.Font = new Font("Segoe UI", 13.875F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTongDoanhThu.ForeColor = Color.DodgerBlue;
            lblTongDoanhThu.Location = new Point(62, 96);
            lblTongDoanhThu.Name = "lblTongDoanhThu";
            lblTongDoanhThu.Size = new Size(134, 50);
            lblTongDoanhThu.TabIndex = 3;
            lblTongDoanhThu.Text = "0 VNĐ";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 12F);
            label3.Location = new Point(776, 35);
            label3.Name = "label3";
            label3.Size = new Size(232, 45);
            label3.TabIndex = 2;
            label3.Text = "Lợi nhuận gộp:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 12F);
            label2.Location = new Point(426, 35);
            label2.Name = "label2";
            label2.Size = new Size(222, 45);
            label2.TabIndex = 1;
            label2.Text = "Tổng giá vốn: ";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 12F);
            label1.Location = new Point(50, 35);
            label1.Name = "label1";
            label1.Size = new Size(243, 45);
            label1.TabIndex = 0;
            label1.Text = "Tổng tiền hàng:";
            // 
            // tlpGrids
            // 
            tlpGrids.ColumnCount = 2;
            tlpGrids.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tlpGrids.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tlpGrids.Controls.Add(gbBanChay, 0, 0);
            tlpGrids.Controls.Add(gbBanE, 1, 0);
            tlpGrids.Dock = DockStyle.Fill;
            tlpGrids.Location = new Point(0, 399);
            tlpGrids.Name = "tlpGrids";
            tlpGrids.RowCount = 1;
            tlpGrids.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpGrids.Size = new Size(1763, 547);
            tlpGrids.TabIndex = 2;
            // 
            // gbBanChay
            // 
            gbBanChay.Controls.Add(dgvBanChay);
            gbBanChay.Dock = DockStyle.Fill;
            gbBanChay.Location = new Point(3, 3);
            gbBanChay.Name = "gbBanChay";
            gbBanChay.Size = new Size(875, 541);
            gbBanChay.TabIndex = 0;
            gbBanChay.TabStop = false;
            gbBanChay.Text = "TOP 10 SẢN PHẨM BÁN CHẠY (TRONG THÁNG)";
            // 
            // dgvBanChay
            // 
            dgvBanChay.AllowUserToAddRows = false;
            dgvBanChay.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvBanChay.BackgroundColor = Color.White;
            dgvBanChay.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvBanChay.Dock = DockStyle.Fill;
            dgvBanChay.Location = new Point(3, 43);
            dgvBanChay.Name = "dgvBanChay";
            dgvBanChay.ReadOnly = true;
            dgvBanChay.RowHeadersWidth = 82;
            dgvBanChay.RowTemplate.Height = 35;
            dgvBanChay.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvBanChay.Size = new Size(869, 495);
            dgvBanChay.TabIndex = 0;
            // 
            // gbBanE
            // 
            gbBanE.Controls.Add(dgvBanE);
            gbBanE.Dock = DockStyle.Fill;
            gbBanE.Location = new Point(884, 3);
            gbBanE.Name = "gbBanE";
            gbBanE.Size = new Size(876, 541);
            gbBanE.TabIndex = 1;
            gbBanE.TabStop = false;
            gbBanE.Text = "TOP 10 SẢN PHẨM BÁN Ế (TRONG THÁNG)";
            // 
            // dgvBanE
            // 
            dgvBanE.AllowUserToAddRows = false;
            dgvBanE.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvBanE.BackgroundColor = Color.White;
            dgvBanE.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvBanE.Dock = DockStyle.Fill;
            dgvBanE.Location = new Point(3, 43);
            dgvBanE.Name = "dgvBanE";
            dgvBanE.ReadOnly = true;
            dgvBanE.RowHeadersWidth = 82;
            dgvBanE.RowTemplate.Height = 35;
            dgvBanE.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvBanE.Size = new Size(870, 495);
            dgvBanE.TabIndex = 0;
            // 
            // FormThongKe
            // 
            AutoScaleDimensions = new SizeF(16F, 40F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.WhiteSmoke;
            ClientSize = new Size(1763, 946);
            Controls.Add(tlpGrids);
            Controls.Add(gbTongQuan);
            Controls.Add(pnlTop);
            Font = new Font("Segoe UI", 11F);
            Name = "FormThongKe";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Báo Cáo Thống Kê Doanh Thu";
            Load += FormThongKe_Load;
            pnlTop.ResumeLayout(false);
            pnlTop.PerformLayout();
            gbTongQuan.ResumeLayout(false);
            gbTongQuan.PerformLayout();
            tlpGrids.ResumeLayout(false);
            gbBanChay.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvBanChay).EndInit();
            gbBanE.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvBanE).EndInit();
            ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlTop;
        private System.Windows.Forms.Button btnLoc;
        private System.Windows.Forms.DateTimePicker dtpTo;
        private System.Windows.Forms.Label lblDenNgay;
        private System.Windows.Forms.DateTimePicker dtpFrom;
        private System.Windows.Forms.Label lblTuNgay;
        private System.Windows.Forms.Button btnThangNay;
        private System.Windows.Forms.Button btnTuanNay;
        private System.Windows.Forms.Button btnHnay;
        private System.Windows.Forms.GroupBox gbTongQuan;
        private System.Windows.Forms.Label lblTongLai;
        private System.Windows.Forms.Label lblTongVon;
        private System.Windows.Forms.Label lblTongDoanhThu;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TableLayoutPanel tlpGrids;
        private System.Windows.Forms.GroupBox gbBanChay;
        private System.Windows.Forms.DataGridView dgvBanChay;
        private System.Windows.Forms.GroupBox gbBanE;
        private System.Windows.Forms.DataGridView dgvBanE;
        private Label label4;
        private Label lblChuyenKhoan;
        private Label lblTienMat;
        private Label label5;
    }
}