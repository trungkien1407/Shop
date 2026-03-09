namespace Shop
{
    partial class ucPOS
    {
        private System.ComponentModel.IContainer components = null;

        // Khai báo các control
        private System.Windows.Forms.Panel panelTop;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Label lblSearch;

        private System.Windows.Forms.DataGridView dgvCart;

        private System.Windows.Forms.Panel panelBottom;
        private System.Windows.Forms.Label lblTotal;
        private System.Windows.Forms.Button btnThanhToan;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            panelTop = new Panel();
            txtSearch = new TextBox();
            lblSearch = new Label();
            dgvCart = new DataGridView();
            panelBottom = new Panel();
            btnSoLuong = new Button();
            btnHuyDon = new Button();
            btnThanhToan = new Button();
            lblTotal = new Label();
            panelTop.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvCart).BeginInit();
            panelBottom.SuspendLayout();
            SuspendLayout();
            // 
            // panelTop
            // 
            panelTop.BackColor = Color.White;
            panelTop.Controls.Add(txtSearch);
            panelTop.Controls.Add(lblSearch);
            panelTop.Dock = DockStyle.Top;
            panelTop.Location = new Point(0, 0);
            panelTop.Margin = new Padding(5, 6, 5, 6);
            panelTop.Name = "panelTop";
            panelTop.Size = new Size(1950, 140);
            panelTop.TabIndex = 1;
            // 
            // txtSearch
            // 
            txtSearch.Font = new Font("Segoe UI", 12F);
            txtSearch.Location = new Point(341, 38);
            txtSearch.Margin = new Padding(5, 6, 5, 6);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(810, 50);
            txtSearch.TabIndex = 0;
            // 
            // lblSearch
            // 
            lblSearch.AutoSize = true;
            lblSearch.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblSearch.Location = new Point(32, 44);
            lblSearch.Margin = new Padding(5, 0, 5, 0);
            lblSearch.Name = "lblSearch";
            lblSearch.Size = new Size(291, 45);
            lblSearch.TabIndex = 1;
            lblSearch.Text = "Tìm mã/Tên hàng:";
            // 
            // dgvCart
            // 
            dgvCart.AllowUserToAddRows = false;
            dgvCart.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvCart.BackgroundColor = Color.WhiteSmoke;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle1.BackColor = SystemColors.Control;
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            dataGridViewCellStyle1.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dgvCart.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvCart.ColumnHeadersHeight = 40;
            dgvCart.Dock = DockStyle.Fill;
            dgvCart.Location = new Point(0, 140);
            dgvCart.Margin = new Padding(5, 6, 5, 6);
            dgvCart.Name = "dgvCart";
            dgvCart.RowHeadersVisible = false;
            dgvCart.RowHeadersWidth = 82;
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 11F);
            dgvCart.RowsDefaultCellStyle = dataGridViewCellStyle2;
            dgvCart.RowTemplate.Height = 35;
            dgvCart.Size = new Size(1950, 1200);
            dgvCart.TabIndex = 0;
            // 
            // panelBottom
            // 
            panelBottom.BackColor = Color.FromArgb(240, 240, 240);
            panelBottom.Controls.Add(btnSoLuong);
            panelBottom.Controls.Add(btnHuyDon);
            panelBottom.Controls.Add(btnThanhToan);
            panelBottom.Controls.Add(lblTotal);
            panelBottom.Dock = DockStyle.Bottom;
            panelBottom.Location = new Point(0, 1340);
            panelBottom.Margin = new Padding(5, 6, 5, 6);
            panelBottom.Name = "panelBottom";
            panelBottom.Size = new Size(1950, 200);
            panelBottom.TabIndex = 2;
            // 
            // btnSoLuong
            // 
            btnSoLuong.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnSoLuong.BackColor = Color.OrangeRed;
            btnSoLuong.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnSoLuong.ForeColor = Color.White;
            btnSoLuong.Location = new Point(1133, 50);
            btnSoLuong.Margin = new Padding(5, 6, 5, 6);
            btnSoLuong.Name = "btnSoLuong";
            btnSoLuong.Size = new Size(211, 100);
            btnSoLuong.TabIndex = 4;
            btnSoLuong.Text = "Đổi Số Lượng(F1)";
            btnSoLuong.UseVisualStyleBackColor = false;
            // 
            // btnHuyDon
            // 
            btnHuyDon.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnHuyDon.BackColor = Color.OrangeRed;
            btnHuyDon.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnHuyDon.ForeColor = Color.White;
            btnHuyDon.Location = new Point(1416, 50);
            btnHuyDon.Margin = new Padding(5, 6, 5, 6);
            btnHuyDon.Name = "btnHuyDon";
            btnHuyDon.Size = new Size(211, 100);
            btnHuyDon.TabIndex = 3;
            btnHuyDon.Text = "Hủy Đơn(F2)";
            btnHuyDon.UseVisualStyleBackColor = false;
            // 
            // btnThanhToan
            // 
            btnThanhToan.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnThanhToan.BackColor = Color.Green;
            btnThanhToan.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnThanhToan.ForeColor = Color.White;
            btnThanhToan.Location = new Point(1690, 50);
            btnThanhToan.Margin = new Padding(5, 6, 5, 6);
            btnThanhToan.Name = "btnThanhToan";
            btnThanhToan.Size = new Size(228, 100);
            btnThanhToan.TabIndex = 0;
            btnThanhToan.Text = "Thanh Toán(F3)";
            btnThanhToan.UseVisualStyleBackColor = false;
            // 
            // lblTotal
            // 
            lblTotal.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblTotal.AutoSize = true;
            lblTotal.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblTotal.ForeColor = Color.Red;
            lblTotal.Location = new Point(186, 85);
            lblTotal.Margin = new Padding(5, 0, 5, 0);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(417, 65);
            lblTotal.TabIndex = 2;
            lblTotal.Text = "Tổng tiền: 0 VNĐ";
            // 
            // ucPOS
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(dgvCart);
            Controls.Add(panelTop);
            Controls.Add(panelBottom);
            Margin = new Padding(5, 6, 5, 6);
            Name = "ucPOS";
            Size = new Size(1950, 1540);
            panelTop.ResumeLayout(false);
            panelTop.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvCart).EndInit();
            panelBottom.ResumeLayout(false);
            panelBottom.PerformLayout();
            ResumeLayout(false);
        }
        private Button btnHuyDon;
        private Button btnSoLuong;
    }
}