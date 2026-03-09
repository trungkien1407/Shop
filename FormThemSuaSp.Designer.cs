namespace Shop
{
    partial class FormThemSuaSp
    {
        private System.ComponentModel.IContainer components = null;

        private Label lblCode;
        private Label lblName;
        private Label lblPrice;
        private Label lblMinStock;
        private Label lblUnit;

        private TextBox txtCode;
        private TextBox txtName;
        private TextBox txtUnit;

        private NumericUpDown numPrice;
        private NumericUpDown numMinStock;

        private PictureBox picImage;
        private Button btnChooseImage;

        private Button btnSave;
        private Button btnCancel;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            lblCode = new Label();
            lblName = new Label();
            lblPrice = new Label();
            lblMinStock = new Label();
            lblUnit = new Label();
            txtCode = new TextBox();
            txtName = new TextBox();
            txtUnit = new TextBox();
            numPrice = new NumericUpDown();
            numMinStock = new NumericUpDown();
            picImage = new PictureBox();
            btnChooseImage = new Button();
            btnSave = new Button();
            btnCancel = new Button();
            labelActive = new Label();
            chkIsActive = new CheckBox();
            ((System.ComponentModel.ISupportInitialize)numPrice).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numMinStock).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picImage).BeginInit();
            SuspendLayout();
            // 
            // lblCode
            // 
            lblCode.Location = new Point(40, 40);
            lblCode.Name = "lblCode";
            lblCode.Size = new Size(120, 70);
            lblCode.TabIndex = 0;
            lblCode.Text = "Mã sản phẩm:";
            // 
            // lblName
            // 
            lblName.Location = new Point(40, 110);
            lblName.Name = "lblName";
            lblName.Size = new Size(120, 70);
            lblName.TabIndex = 1;
            lblName.Text = "Tên sản phẩm:";
            // 
            // lblPrice
            // 
            lblPrice.Location = new Point(40, 195);
            lblPrice.Name = "lblPrice";
            lblPrice.Size = new Size(120, 30);
            lblPrice.TabIndex = 2;
            lblPrice.Text = "Giá bán:";
            // 
            // lblMinStock
            // 
            lblMinStock.Location = new Point(40, 250);
            lblMinStock.Name = "lblMinStock";
            lblMinStock.Size = new Size(120, 79);
            lblMinStock.TabIndex = 3;
            lblMinStock.Text = "Tồn tối thiểu:";
            // 
            // lblUnit
            // 
            lblUnit.Location = new Point(40, 329);
            lblUnit.Name = "lblUnit";
            lblUnit.Size = new Size(120, 70);
            lblUnit.TabIndex = 4;
            lblUnit.Text = "Đơn vị tính:";
            // 
            // txtCode
            // 
            txtCode.Font = new Font("Segoe UI", 12F);
            txtCode.Location = new Point(170, 40);
            txtCode.Name = "txtCode";
            txtCode.Size = new Size(350, 50);
            txtCode.TabIndex = 6;
            // 
            // txtName
            // 
            txtName.Font = new Font("Segoe UI", 12F);
            txtName.Location = new Point(166, 110);
            txtName.Name = "txtName";
            txtName.Size = new Size(350, 50);
            txtName.TabIndex = 7;
            // 
            // txtUnit
            // 
            txtUnit.Font = new Font("Segoe UI", 12F);
            txtUnit.Location = new Point(170, 349);
            txtUnit.Name = "txtUnit";
            txtUnit.Size = new Size(200, 50);
            txtUnit.TabIndex = 8;
            // 
            // numPrice
            // 
            numPrice.Font = new Font("Segoe UI", 12F);
            numPrice.Location = new Point(170, 183);
            numPrice.Maximum = new decimal(new int[] { 1000000000, 0, 0, 0 });
            numPrice.Name = "numPrice";
            numPrice.Size = new Size(200, 50);
            numPrice.TabIndex = 9;
            numPrice.ThousandsSeparator = true;
            // 
            // numMinStock
            // 
            numMinStock.Font = new Font("Segoe UI", 12F);
            numMinStock.Location = new Point(170, 260);
            numMinStock.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            numMinStock.Name = "numMinStock";
            numMinStock.Size = new Size(200, 50);
            numMinStock.TabIndex = 10;
            // 
            // picImage
            // 
            picImage.BorderStyle = BorderStyle.FixedSingle;
            picImage.Location = new Point(600, 40);
            picImage.Name = "picImage";
            picImage.Size = new Size(250, 200);
            picImage.SizeMode = PictureBoxSizeMode.Zoom;
            picImage.TabIndex = 12;
            picImage.TabStop = false;
            // 
            // btnChooseImage
            // 
            btnChooseImage.Location = new Point(650, 260);
            btnChooseImage.Name = "btnChooseImage";
            btnChooseImage.Size = new Size(150, 40);
            btnChooseImage.TabIndex = 13;
            btnChooseImage.Text = "Chọn ảnh";
            btnChooseImage.Click += btnChooseImage_Click;
            // 
            // btnSave
            // 
            btnSave.BackColor = Color.SeaGreen;
            btnSave.ForeColor = Color.White;
            btnSave.Location = new Point(290, 519);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(120, 68);
            btnSave.TabIndex = 14;
            btnSave.Text = "Lưu";
            btnSave.UseVisualStyleBackColor = false;
            btnSave.Click += btnSave_Click;
            // 
            // btnCancel
            // 
            btnCancel.BackColor = Color.IndianRed;
            btnCancel.ForeColor = Color.White;
            btnCancel.Location = new Point(447, 519);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(120, 68);
            btnCancel.TabIndex = 15;
            btnCancel.Text = "Hủy";
            btnCancel.UseVisualStyleBackColor = false;
            btnCancel.Click += btnCancel_Click;
            // 
            // labelActive
            // 
            labelActive.AutoSize = true;
            labelActive.Location = new Point(35, 444);
            labelActive.Name = "labelActive";
            labelActive.Size = new Size(130, 32);
            labelActive.TabIndex = 16;
            labelActive.Text = "Trạng Thái:";
            // 
            // chkIsActive
            // 
            chkIsActive.AutoSize = true;
            chkIsActive.Checked = true;
            chkIsActive.CheckState = CheckState.Checked;
            chkIsActive.Location = new Point(209, 444);
            chkIsActive.Name = "chkIsActive";
            chkIsActive.Size = new Size(150, 36);
            chkIsActive.TabIndex = 17;
            chkIsActive.Text = "Đang Bán";
            chkIsActive.UseVisualStyleBackColor = true;
            chkIsActive.CheckedChanged += chkIsActive_CheckedChanged;
            // 
            // FormThemSuaSp
            // 
            ClientSize = new Size(1027, 686);
            Controls.Add(chkIsActive);
            Controls.Add(labelActive);
            Controls.Add(lblCode);
            Controls.Add(lblName);
            Controls.Add(lblPrice);
            Controls.Add(lblMinStock);
            Controls.Add(lblUnit);
            Controls.Add(txtCode);
            Controls.Add(txtName);
            Controls.Add(txtUnit);
            Controls.Add(numPrice);
            Controls.Add(numMinStock);
            Controls.Add(picImage);
            Controls.Add(btnChooseImage);
            Controls.Add(btnSave);
            Controls.Add(btnCancel);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            Name = "FormThemSuaSp";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Thêm / Sửa sản phẩm";
            Load += FormThemSuaSp_Load;
            ((System.ComponentModel.ISupportInitialize)numPrice).EndInit();
            ((System.ComponentModel.ISupportInitialize)numMinStock).EndInit();
            ((System.ComponentModel.ISupportInitialize)picImage).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }
        private Label labelActive;
        private CheckBox chkIsActive;
    }
}