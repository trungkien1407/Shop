namespace Shop
{
    partial class FormChiTietHoaDon
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            panelThongTin = new Panel();
            lblMaHD = new Label();
            lblTieuDe = new Label();
            rtbBillPreview = new RichTextBox();
            panelChucNang = new Panel();
            btnDong = new Button();
            btnInLai = new Button();
            panelThongTin.SuspendLayout();
            panelChucNang.SuspendLayout();
            SuspendLayout();
            // 
            // panelThongTin
            // 
            panelThongTin.Controls.Add(lblMaHD);
            panelThongTin.Controls.Add(lblTieuDe);
            panelThongTin.Dock = DockStyle.Top;
            panelThongTin.Location = new Point(0, 0);
            panelThongTin.Name = "panelThongTin";
            panelThongTin.Size = new Size(1518, 110);
            panelThongTin.TabIndex = 2;
            // 
            // lblMaHD
            // 
            lblMaHD.AutoSize = true;
            lblMaHD.Location = new Point(20, 69);
            lblMaHD.Name = "lblMaHD";
            lblMaHD.Size = new Size(101, 32);
            lblMaHD.TabIndex = 0;
            lblMaHD.Text = "Mã HĐ: ";
            // 
            // lblTieuDe
            // 
            lblTieuDe.AutoSize = true;
            lblTieuDe.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblTieuDe.Location = new Point(20, 10);
            lblTieuDe.Name = "lblTieuDe";
            lblTieuDe.Size = new Size(416, 59);
            lblTieuDe.TabIndex = 1;
            lblTieuDe.Text = "CHI TIẾT HÓA ĐƠN";
            lblTieuDe.Click += lblTieuDe_Click;
            // 
            // rtbBillPreview
            // 
            rtbBillPreview.BackColor = Color.White;
            rtbBillPreview.BorderStyle = BorderStyle.None;
            rtbBillPreview.Dock = DockStyle.Fill;
            rtbBillPreview.Font = new Font("Courier New", 10F);
            rtbBillPreview.Location = new Point(0, 110);
            rtbBillPreview.Name = "rtbBillPreview";
            rtbBillPreview.ReadOnly = true;
            rtbBillPreview.Size = new Size(1518, 713);
            rtbBillPreview.TabIndex = 0;
            rtbBillPreview.Text = "";
            // 
            // panelChucNang
            // 
            panelChucNang.Controls.Add(btnDong);
            panelChucNang.Controls.Add(btnInLai);
            panelChucNang.Dock = DockStyle.Bottom;
            panelChucNang.Location = new Point(0, 823);
            panelChucNang.Name = "panelChucNang";
            panelChucNang.Size = new Size(1518, 141);
            panelChucNang.TabIndex = 3;
            // 
            // btnDong
            // 
            btnDong.Location = new Point(226, 15);
            btnDong.Name = "btnDong";
            btnDong.Size = new Size(139, 107);
            btnDong.TabIndex = 0;
            btnDong.Text = "Đóng";
            btnDong.Click += btnDong_Click;
            // 
            // btnInLai
            // 
            btnInLai.BackColor = Color.SeaGreen;
            btnInLai.ForeColor = Color.White;
            btnInLai.Location = new Point(20, 15);
            btnInLai.Name = "btnInLai";
            btnInLai.Size = new Size(171, 107);
            btnInLai.TabIndex = 1;
            btnInLai.Text = "In lại hóa đơn";
            btnInLai.UseVisualStyleBackColor = false;
            // 
            // FormChiTietHoaDon
            // 
            ClientSize = new Size(1518, 964);
            Controls.Add(rtbBillPreview);
            Controls.Add(panelThongTin);
            Controls.Add(panelChucNang);
            Name = "FormChiTietHoaDon";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Xem chi tiết";
            panelThongTin.ResumeLayout(false);
            panelThongTin.PerformLayout();
            panelChucNang.ResumeLayout(false);
            ResumeLayout(false);
        }

        private System.Windows.Forms.Panel panelThongTin;
        private System.Windows.Forms.Label lblTieuDe;
        private System.Windows.Forms.Label lblMaHD;
        private System.Windows.Forms.RichTextBox rtbBillPreview;
        private System.Windows.Forms.Panel panelChucNang;
        private System.Windows.Forms.Button btnInLai;
        private System.Windows.Forms.Button btnDong;
    }
}