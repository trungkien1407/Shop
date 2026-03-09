namespace Shop
{
    partial class FormNhapHang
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
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            panelLeft = new Panel();
            btnAddNew = new Button();
            btnThemVaoDanhSach = new Button();
            groupBox1 = new GroupBox();
            txtSearch = new TextBox();
            labelSearch = new Label();
            lstProducts = new ListBox();
            lblThanhTienItem = new Label();
            label6 = new Label();
            numGiaNhap = new NumericUpDown();
            label5 = new Label();
            numSoLuong = new NumericUpDown();
            label4 = new Label();
            label3 = new Label();
            labelHeader = new Label();
            panelRight = new Panel();
            dgvChiTietNhap = new DataGridView();
            panelBottom = new Panel();
            btnLuuPhieu = new Button();
            lblTongTienPhieu = new Label();
            label7 = new Label();
            panelLeft.SuspendLayout();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numGiaNhap).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numSoLuong).BeginInit();
            panelRight.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvChiTietNhap).BeginInit();
            panelBottom.SuspendLayout();
            SuspendLayout();
            // 
            // panelLeft
            // 
            panelLeft.BackColor = Color.WhiteSmoke;
            panelLeft.Controls.Add(btnAddNew);
            panelLeft.Controls.Add(btnThemVaoDanhSach);
            panelLeft.Controls.Add(groupBox1);
            panelLeft.Controls.Add(labelHeader);
            panelLeft.Dock = DockStyle.Left;
            panelLeft.Location = new Point(0, 0);
            panelLeft.Margin = new Padding(5);
            panelLeft.Name = "panelLeft";
            panelLeft.Size = new Size(618, 1050);
            panelLeft.TabIndex = 0;
            // 
            // btnAddNew
            // 
            btnAddNew.BackColor = Color.FromArgb(0, 192, 0);
            btnAddNew.Location = new Point(52, 935);
            btnAddNew.Name = "btnAddNew";
            btnAddNew.Size = new Size(507, 81);
            btnAddNew.TabIndex = 11;
            btnAddNew.Text = "Thêm Mặt Hàng Mới";
            btnAddNew.UseVisualStyleBackColor = false;
            btnAddNew.Click += btnAddNew_Click;
            // 
            // btnThemVaoDanhSach
            // 
            btnThemVaoDanhSach.BackColor = Color.SeaGreen;
            btnThemVaoDanhSach.FlatAppearance.BorderSize = 0;
            btnThemVaoDanhSach.FlatStyle = FlatStyle.Flat;
            btnThemVaoDanhSach.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnThemVaoDanhSach.ForeColor = Color.White;
            btnThemVaoDanhSach.Location = new Point(55, 835);
            btnThemVaoDanhSach.Margin = new Padding(5);
            btnThemVaoDanhSach.Name = "btnThemVaoDanhSach";
            btnThemVaoDanhSach.Size = new Size(504, 80);
            btnThemVaoDanhSach.TabIndex = 10;
            btnThemVaoDanhSach.Text = "THÊM VÀO PHIẾU (Enter)";
            btnThemVaoDanhSach.UseVisualStyleBackColor = false;
            btnThemVaoDanhSach.Click += btnThemVaoDanhSach_Click;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(txtSearch);
            groupBox1.Controls.Add(labelSearch);
            groupBox1.Controls.Add(lstProducts);
            groupBox1.Controls.Add(lblThanhTienItem);
            groupBox1.Controls.Add(label6);
            groupBox1.Controls.Add(numGiaNhap);
            groupBox1.Controls.Add(label5);
            groupBox1.Controls.Add(numSoLuong);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(label3);
            groupBox1.Font = new Font("Segoe UI", 10F);
            groupBox1.Location = new Point(14, 59);
            groupBox1.Margin = new Padding(5);
            groupBox1.Name = "groupBox1";
            groupBox1.Padding = new Padding(5);
            groupBox1.Size = new Size(569, 778);
            groupBox1.TabIndex = 1;
            groupBox1.TabStop = false;
            groupBox1.Text = "Thông tin nhập";
            // 
            // txtSearch
            // 
            txtSearch.Font = new Font("Segoe UI", 13.875F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtSearch.Location = new Point(32, 81);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(529, 57);
            txtSearch.TabIndex = 13;
            txtSearch.TextChanged += txtSearch_TextChanged;
            // 
            // labelSearch
            // 
            labelSearch.AutoSize = true;
            labelSearch.Location = new Point(32, 41);
            labelSearch.Name = "labelSearch";
            labelSearch.Size = new Size(138, 37);
            labelSearch.TabIndex = 12;
            labelSearch.Text = "Tìm Hàng:";
            // 
            // lstProducts
            // 
            lstProducts.Font = new Font("Segoe UI", 13.875F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lstProducts.FormattingEnabled = true;
            lstProducts.ItemHeight = 50;
            lstProducts.Location = new Point(32, 174);
            lstProducts.Name = "lstProducts";
            lstProducts.Size = new Size(537, 204);
            lstProducts.TabIndex = 11;
            lstProducts.Click += lstProducts_Click;
            // 
            // lblThanhTienItem
            // 
            lblThanhTienItem.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblThanhTienItem.ForeColor = Color.IndianRed;
            lblThanhTienItem.Location = new Point(65, 715);
            lblThanhTienItem.Margin = new Padding(5, 0, 5, 0);
            lblThanhTienItem.Name = "lblThanhTienItem";
            lblThanhTienItem.Size = new Size(504, 56);
            lblThanhTienItem.TabIndex = 9;
            lblThanhTienItem.Text = "0 VNĐ";
            lblThanhTienItem.TextAlign = ContentAlignment.MiddleRight;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(41, 657);
            label6.Margin = new Padding(5, 0, 5, 0);
            label6.Name = "label6";
            label6.Size = new Size(148, 37);
            label6.TabIndex = 8;
            label6.Text = "Thành tiền:";
            // 
            // numGiaNhap
            // 
            numGiaNhap.Font = new Font("Segoe UI", 12F);
            numGiaNhap.Increment = new decimal(new int[] { 1000, 0, 0, 0 });
            numGiaNhap.Location = new Point(41, 558);
            numGiaNhap.Margin = new Padding(5);
            numGiaNhap.Maximum = new decimal(new int[] { 1410065408, 2, 0, 0 });
            numGiaNhap.Name = "numGiaNhap";
            numGiaNhap.Size = new Size(504, 50);
            numGiaNhap.TabIndex = 7;
            numGiaNhap.TextAlign = HorizontalAlignment.Right;
            numGiaNhap.ThousandsSeparator = true;
            numGiaNhap.ValueChanged += TinhTien_ValueChanged;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(41, 516);
            label5.Margin = new Padding(5, 0, 5, 0);
            label5.Name = "label5";
            label5.Size = new Size(130, 37);
            label5.TabIndex = 6;
            label5.Text = "Giá nhập:";
            // 
            // numSoLuong
            // 
            numSoLuong.Font = new Font("Segoe UI", 12F);
            numSoLuong.Location = new Point(41, 442);
            numSoLuong.Margin = new Padding(5);
            numSoLuong.Maximum = new decimal(new int[] { 10000, 0, 0, 0 });
            numSoLuong.Name = "numSoLuong";
            numSoLuong.Size = new Size(504, 50);
            numSoLuong.TabIndex = 5;
            numSoLuong.TextAlign = HorizontalAlignment.Right;
            numSoLuong.Value = new decimal(new int[] { 1, 0, 0, 0 });
            numSoLuong.ValueChanged += TinhTien_ValueChanged;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(41, 400);
            label4.Margin = new Padding(5, 0, 5, 0);
            label4.Name = "label4";
            label4.Size = new Size(197, 37);
            label4.TabIndex = 4;
            label4.Text = "Số lượng nhập:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(32, 134);
            label3.Margin = new Padding(5, 0, 5, 0);
            label3.Name = "label3";
            label3.Size = new Size(205, 37);
            label3.TabIndex = 2;
            label3.Text = "Chọn hàng hóa:";
            // 
            // labelHeader
            // 
            labelHeader.Dock = DockStyle.Top;
            labelHeader.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            labelHeader.ForeColor = Color.DimGray;
            labelHeader.Location = new Point(0, 0);
            labelHeader.Margin = new Padding(5, 0, 5, 0);
            labelHeader.Name = "labelHeader";
            labelHeader.Size = new Size(618, 80);
            labelHeader.TabIndex = 0;
            labelHeader.Text = "NHẬP HÀNG MỚI";
            labelHeader.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // panelRight
            // 
            panelRight.Controls.Add(dgvChiTietNhap);
            panelRight.Controls.Add(panelBottom);
            panelRight.Dock = DockStyle.Fill;
            panelRight.Location = new Point(618, 0);
            panelRight.Margin = new Padding(5);
            panelRight.Name = "panelRight";
            panelRight.Padding = new Padding(16);
            panelRight.Size = new Size(1172, 1050);
            panelRight.TabIndex = 1;
            // 
            // dgvChiTietNhap
            // 
            dgvChiTietNhap.AllowUserToAddRows = false;
            dgvChiTietNhap.AllowUserToDeleteRows = false;
            dgvChiTietNhap.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvChiTietNhap.BackgroundColor = Color.White;
            dgvChiTietNhap.BorderStyle = BorderStyle.None;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(51, 51, 76);
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 10F);
            dataGridViewCellStyle1.ForeColor = Color.White;
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dgvChiTietNhap.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvChiTietNhap.ColumnHeadersHeight = 35;
            dgvChiTietNhap.Dock = DockStyle.Fill;
            dgvChiTietNhap.EnableHeadersVisualStyles = false;
            dgvChiTietNhap.Location = new Point(16, 16);
            dgvChiTietNhap.Margin = new Padding(5);
            dgvChiTietNhap.Name = "dgvChiTietNhap";
            dgvChiTietNhap.ReadOnly = true;
            dgvChiTietNhap.RowHeadersVisible = false;
            dgvChiTietNhap.RowHeadersWidth = 51;
            dgvChiTietNhap.RowTemplate.Height = 30;
            dgvChiTietNhap.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvChiTietNhap.Size = new Size(1140, 874);
            dgvChiTietNhap.TabIndex = 1;
            dgvChiTietNhap.CellDoubleClick += dgvChiTietNhap_CellDoubleClick;
            // 
            // panelBottom
            // 
            panelBottom.BackColor = Color.WhiteSmoke;
            panelBottom.Controls.Add(btnLuuPhieu);
            panelBottom.Controls.Add(lblTongTienPhieu);
            panelBottom.Controls.Add(label7);
            panelBottom.Dock = DockStyle.Bottom;
            panelBottom.Location = new Point(16, 890);
            panelBottom.Margin = new Padding(5);
            panelBottom.Name = "panelBottom";
            panelBottom.Size = new Size(1140, 144);
            panelBottom.TabIndex = 0;
            // 
            // btnLuuPhieu
            // 
            btnLuuPhieu.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnLuuPhieu.BackColor = Color.OrangeRed;
            btnLuuPhieu.FlatAppearance.BorderSize = 0;
            btnLuuPhieu.FlatStyle = FlatStyle.Flat;
            btnLuuPhieu.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnLuuPhieu.ForeColor = Color.White;
            btnLuuPhieu.Location = new Point(763, 24);
            btnLuuPhieu.Margin = new Padding(5);
            btnLuuPhieu.Name = "btnLuuPhieu";
            btnLuuPhieu.Size = new Size(353, 96);
            btnLuuPhieu.TabIndex = 2;
            btnLuuPhieu.Text = "LƯU VÀ NHẬP KHO";
            btnLuuPhieu.UseVisualStyleBackColor = false;
            btnLuuPhieu.Click += btnLuuPhieu_Click;
            // 
            // lblTongTienPhieu
            // 
            lblTongTienPhieu.AutoSize = true;
            lblTongTienPhieu.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblTongTienPhieu.ForeColor = Color.Red;
            lblTongTienPhieu.Location = new Point(236, 40);
            lblTongTienPhieu.Margin = new Padding(5, 0, 5, 0);
            lblTongTienPhieu.Name = "lblTongTienPhieu";
            lblTongTienPhieu.Size = new Size(157, 59);
            lblTongTienPhieu.TabIndex = 1;
            lblTongTienPhieu.Text = "0 VNĐ";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 14F);
            label7.Location = new Point(24, 45);
            label7.Margin = new Padding(5, 0, 5, 0);
            label7.Name = "label7";
            label7.Size = new Size(190, 51);
            label7.TabIndex = 0;
            label7.Text = "Tổng tiền:";
            // 
            // FormNhapHang
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(1790, 1050);
            Controls.Add(panelRight);
            Controls.Add(panelLeft);
            Margin = new Padding(5);
            Name = "FormNhapHang";
            Text = "Nhập Hàng Hóa";
            Load += FormNhapHang_Load;
            panelLeft.ResumeLayout(false);
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numGiaNhap).EndInit();
            ((System.ComponentModel.ISupportInitialize)numSoLuong).EndInit();
            panelRight.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvChiTietNhap).EndInit();
            panelBottom.ResumeLayout(false);
            panelBottom.PerformLayout();
            ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panelLeft;
        private System.Windows.Forms.Panel panelRight;
        private System.Windows.Forms.Label labelHeader;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.NumericUpDown numGiaNhap;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.NumericUpDown numSoLuong;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label lblThanhTienItem;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Button btnThemVaoDanhSach;
        private System.Windows.Forms.DataGridView dgvChiTietNhap;
        private System.Windows.Forms.Panel panelBottom;
        private System.Windows.Forms.Label lblTongTienPhieu;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Button btnLuuPhieu;
        private Button btnAddNew;
        private Label labelSearch;
        private ListBox lstProducts;
        private TextBox txtSearch;
    }
}