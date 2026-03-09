using Shop.BLL;
using Shop.DTO;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Shop
{
    public partial class FormThemSuaSp : Form
    {

        ProductBLL productBLL = new ProductBLL();
        private Product _product;
        private bool _isEdit = false;

        public FormThemSuaSp(Product product)
        {
            InitializeComponent();
            _product = product;
            _isEdit = true;
        }
        public FormThemSuaSp()
        {
            InitializeComponent();
        }

        private void FormThemSuaSp_Load(object sender, EventArgs e)
        {
            if (!_isEdit)
            {
                chkIsActive.Checked = true;   // mặc định khi thêm
                this.Text = "THÊM SẢN PHẨM MỚI";
            }
            else
            {
                chkIsActive.Checked = _product.isActive == 1;
            }
            if (_isEdit && _product != null)
            {
                txtCode.Text = _product.Code;
                txtName.Text = _product.Name;
                numPrice.Value = _product.SellPrice;
                numMinStock.Value = _product.MinStock;
                txtUnit.Text = _product.Unit;

                chkIsActive.Checked = _product.isActive == 1;

                imagePath = _product.ImagePath;

                if (!string.IsNullOrEmpty(imagePath) && File.Exists(imagePath))
                {
                    picImage.Image = Image.FromFile(imagePath);
                }

                this.Text = "SỬA SẢN PHẨM";
                txtCode.Enabled = false; // chuyên nghiệp: không cho sửa mã
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!ValidateInput())
                return;

            try
            {
                Product product = new Product
                {
                    Id = _isEdit ? _product.Id : 0,
                    Code = _isEdit ? _product.Code : txtCode.Text.Trim(),
                    Name = txtName.Text.Trim(),
                    SellPrice = (int)numPrice.Value,
                    MinStock = (int)numMinStock.Value,
                    Unit = txtUnit.Text.Trim(),
                    isActive = chkIsActive.Checked ? 1 : 0,
                    ImagePath = imagePath ?? ""
                };

                string result;

                if (_isEdit)
                    result = productBLL.SuaHang(product);
                else
                    result = productBLL.ThemHang(product);

                MessageBox.Show(result,
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                if (ex.Message.Contains("Mã"))
                    txtCode.Focus();
                else if (ex.Message.Contains("Tên"))
                    txtName.Focus();

                MessageBox.Show(ex.Message,
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private string? imagePath;

        private void btnChooseImage_Click(object sender, EventArgs e)
        {
            using OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp";

            if (ofd.ShowDialog() == DialogResult.OK)
            {
                string folder = Path.Combine(Application.StartupPath, "Images");

                if (!Directory.Exists(folder))
                    Directory.CreateDirectory(folder);

                string fileName = Guid.NewGuid() + Path.GetExtension(ofd.FileName);
                string newPath = Path.Combine(folder, fileName);

                File.Copy(ofd.FileName, newPath, true);

                imagePath = newPath; // LƯU PATH MỚI
                picImage.Image = Image.FromFile(newPath);
            }
           // MessageBox.Show(imagePath);
        }

        private bool ValidateInput()
        {
            if (string.IsNullOrWhiteSpace(txtCode.Text))
                return ShowError("Không để trống mã sản phẩm", txtCode);

            if (string.IsNullOrWhiteSpace(txtName.Text))
                return ShowError("Không để trống tên sản phẩm", txtName);

            if (numPrice.Value <= 0)
                return ShowError("Giá bán phải lớn hơn 0", numPrice);

            if (string.IsNullOrWhiteSpace(txtUnit.Text))
                return ShowError("Không để trống đơn vị tính", txtUnit);


            return true;
        }
        private bool ShowError(string message, Control control)
        {
            MessageBox.Show(message, "Thông báo",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);

            control.Focus();
            return false;
        }
        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void chkIsActive_CheckedChanged(object sender, EventArgs e)
        {
            chkIsActive.Text = chkIsActive.Checked ? "Đang bán" : "Ngưng bán";
        }
    }
}
