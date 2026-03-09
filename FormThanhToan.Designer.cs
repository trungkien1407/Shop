namespace Shop
{
    partial class FormThanhToan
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
            rtbBillPreview = new RichTextBox();
            lblTitleTotal = new Label();
            lblTotalAmount = new Label();
            chkChuyenKhoan = new CheckBox();
            lblKhachDua = new Label();
            txtKhachDua = new TextBox();
            lblTitleThua = new Label();
            lblTienThua = new Label();
            chkInHoaDon = new CheckBox();
            btnXacNhan = new Button();
            SuspendLayout();
            // 
            // rtbBillPreview
            // 
            rtbBillPreview.BackColor = Color.FromArgb(250, 250, 250);
            rtbBillPreview.BorderStyle = BorderStyle.FixedSingle;
            rtbBillPreview.Font = new Font("Courier New", 11F);
            rtbBillPreview.Location = new Point(20, 20);
            rtbBillPreview.Name = "rtbBillPreview";
            rtbBillPreview.ReadOnly = true;
            rtbBillPreview.Size = new Size(604, 761);
            rtbBillPreview.TabIndex = 0;
            rtbBillPreview.Text = "";
            // 
            // lblTitleTotal
            // 
            lblTitleTotal.AutoSize = true;
            lblTitleTotal.Font = new Font("Segoe UI", 14F);
            lblTitleTotal.Location = new Point(660, 9);
            lblTitleTotal.Name = "lblTitleTotal";
            lblTitleTotal.Size = new Size(250, 51);
            lblTitleTotal.TabIndex = 1;
            lblTitleTotal.Text = "TỔNG CỘNG:";
            // 
            // lblTotalAmount
            // 
            lblTotalAmount.AutoSize = true;
            lblTotalAmount.Font = new Font("Segoe UI", 28F, FontStyle.Bold);
            lblTotalAmount.ForeColor = Color.Red;
            lblTotalAmount.Location = new Point(660, 89);
            lblTotalAmount.Name = "lblTotalAmount";
            lblTotalAmount.Size = new Size(153, 100);
            lblTotalAmount.TabIndex = 2;
            lblTotalAmount.Text = "0 đ";
            // 
            // chkChuyenKhoan
            // 
            chkChuyenKhoan.Cursor = Cursors.Hand;
            chkChuyenKhoan.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            chkChuyenKhoan.ForeColor = Color.Teal;
            chkChuyenKhoan.Location = new Point(683, 203);
            chkChuyenKhoan.Name = "chkChuyenKhoan";
            chkChuyenKhoan.Size = new Size(475, 67);
            chkChuyenKhoan.TabIndex = 3;
            chkChuyenKhoan.Text = "Khách chuyển khoản (QR)";
            chkChuyenKhoan.UseVisualStyleBackColor = true;
            chkChuyenKhoan.CheckedChanged += ChkChuyenKhoan_CheckedChanged;
            // 
            // lblKhachDua
            // 
            lblKhachDua.AutoSize = true;
            lblKhachDua.Font = new Font("Segoe UI", 12F);
            lblKhachDua.Location = new Point(683, 273);
            lblKhachDua.Name = "lblKhachDua";
            lblKhachDua.Size = new Size(242, 45);
            lblKhachDua.TabIndex = 4;
            lblKhachDua.Text = "Tiền khách đưa:";
            // 
            // txtKhachDua
            // 
            txtKhachDua.Font = new Font("Segoe UI", 18F);
            txtKhachDua.Location = new Point(683, 321);
            txtKhachDua.Name = "txtKhachDua";
            txtKhachDua.Size = new Size(300, 71);
            txtKhachDua.TabIndex = 5;
            txtKhachDua.TextAlign = HorizontalAlignment.Right;
            txtKhachDua.TextChanged += TxtKhachDua_TextChanged;
            txtKhachDua.KeyPress += TxtKhachDua_KeyPress;
            // 
            // lblTitleThua
            // 
            lblTitleThua.AutoSize = true;
            lblTitleThua.Font = new Font("Segoe UI", 12F);
            lblTitleThua.Location = new Point(683, 395);
            lblTitleThua.Name = "lblTitleThua";
            lblTitleThua.Size = new Size(299, 45);
            lblTitleThua.TabIndex = 6;
            lblTitleThua.Text = "Tiền thừa trả khách:";
            // 
            // lblTienThua
            // 
            lblTienThua.AutoSize = true;
            lblTienThua.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            lblTienThua.ForeColor = Color.Green;
            lblTienThua.Location = new Point(683, 440);
            lblTienThua.Name = "lblTienThua";
            lblTienThua.Size = new Size(110, 72);
            lblTienThua.TabIndex = 7;
            lblTienThua.Text = "0 đ";
            // 
            // chkInHoaDon
            // 
            chkInHoaDon.Checked = true;
            chkInHoaDon.CheckState = CheckState.Checked;
            chkInHoaDon.Cursor = Cursors.Hand;
            chkInHoaDon.Font = new Font("Segoe UI", 12F);
            chkInHoaDon.Location = new Point(683, 515);
            chkInHoaDon.Name = "chkInHoaDon";
            chkInHoaDon.Size = new Size(488, 67);
            chkInHoaDon.TabIndex = 8;
            chkInHoaDon.Text = "In hóa đơn sau khi thanh toán";
            chkInHoaDon.UseVisualStyleBackColor = true;
            // 
            // btnXacNhan
            // 
            btnXacNhan.BackColor = Color.SeaGreen;
            btnXacNhan.Cursor = Cursors.Hand;
            btnXacNhan.DialogResult = DialogResult.OK;
            btnXacNhan.FlatAppearance.BorderSize = 0;
            btnXacNhan.FlatStyle = FlatStyle.Flat;
            btnXacNhan.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            btnXacNhan.ForeColor = Color.White;
            btnXacNhan.Location = new Point(660, 632);
            btnXacNhan.Name = "btnXacNhan";
            btnXacNhan.Size = new Size(350, 70);
            btnXacNhan.TabIndex = 9;
            btnXacNhan.Text = "HOÀN TẤT (F12)";
            btnXacNhan.UseVisualStyleBackColor = false;
            btnXacNhan.Click += BtnXacNhan_Click;
            // 
            // FormThanhToan
            // 
            BackColor = Color.White;
            ClientSize = new Size(1209, 808);
            Controls.Add(btnXacNhan);
            Controls.Add(chkInHoaDon);
            Controls.Add(lblTienThua);
            Controls.Add(lblTitleThua);
            Controls.Add(txtKhachDua);
            Controls.Add(lblKhachDua);
            Controls.Add(chkChuyenKhoan);
            Controls.Add(lblTotalAmount);
            Controls.Add(lblTitleTotal);
            Controls.Add(rtbBillPreview);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            KeyPreview = true;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FormThanhToan";
            StartPosition = FormStartPosition.CenterParent;
            Text = "XÁC NHẬN THANH TOÁN";
            KeyDown += FormThanhToan_KeyDown;
            ResumeLayout(false);
            PerformLayout();

        }

        #endregion

        private System.Windows.Forms.RichTextBox rtbBillPreview;
        private System.Windows.Forms.Label lblTitleTotal;
        private System.Windows.Forms.Label lblTotalAmount;
        private System.Windows.Forms.CheckBox chkChuyenKhoan;
        private System.Windows.Forms.Label lblKhachDua;
        private System.Windows.Forms.TextBox txtKhachDua;
        private System.Windows.Forms.Label lblTitleThua;
        private System.Windows.Forms.Label lblTienThua;
        private System.Windows.Forms.CheckBox chkInHoaDon;
        private System.Windows.Forms.Button btnXacNhan;
    }
}