namespace Shop
{
    partial class FormBanHang
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Panel panelTopAction;
        private System.Windows.Forms.Button btnTaoTabMoi;
        private System.Windows.Forms.TabControl tabControlOrders;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.panelTopAction = new System.Windows.Forms.Panel();
            this.btnTaoTabMoi = new System.Windows.Forms.Button();
            this.tabControlOrders = new System.Windows.Forms.TabControl();

            this.panelTopAction.SuspendLayout();
            this.SuspendLayout();

            // 
            // panelTopAction
            // 
            this.panelTopAction.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.panelTopAction.Controls.Add(this.btnTaoTabMoi);
            this.panelTopAction.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelTopAction.Location = new System.Drawing.Point(0, 0);
            this.panelTopAction.Name = "panelTopAction";
            this.panelTopAction.Size = new System.Drawing.Size(1400, 50);

            // 
            // btnTaoTabMoi
            // 
            this.btnTaoTabMoi.BackColor = System.Drawing.Color.RoyalBlue;
            this.btnTaoTabMoi.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnTaoTabMoi.ForeColor = System.Drawing.Color.White;
            this.btnTaoTabMoi.Location = new System.Drawing.Point(12, 5);
            this.btnTaoTabMoi.Name = "btnTaoTabMoi";
            this.btnTaoTabMoi.Size = new System.Drawing.Size(150, 40);
            this.btnTaoTabMoi.Text = "+ Đơn hàng mới";
            this.btnTaoTabMoi.UseVisualStyleBackColor = false;

            // 
            // tabControlOrders
            // 
            this.tabControlOrders.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControlOrders.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.tabControlOrders.ItemSize = new System.Drawing.Size(120, 35); // Kích thước của thanh Tab to ra để dễ bấm
            this.tabControlOrders.Location = new System.Drawing.Point(0, 50);
            this.tabControlOrders.Name = "tabControlOrders";
            this.tabControlOrders.SelectedIndex = 0;
            this.tabControlOrders.Size = new System.Drawing.Size(1400, 800);

            // 
            // FormBanHang
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1400, 850);
            this.Controls.Add(this.tabControlOrders);
            this.Controls.Add(this.panelTopAction);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "FormBanHang";
            this.Text = "Bán Hàng";

            this.panelTopAction.ResumeLayout(false);
            this.ResumeLayout(false);
        }
    }
}