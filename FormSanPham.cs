using Shop.BLL;
using Shop.DTO;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Windows.Forms;

namespace Shop
{
    public partial class FormSanPham : Form
    {
        private BindingSource _bindingSource = new();
        private System.Windows.Forms.Timer _searchTimer = new();
        private ProductBLL productBLL = new ProductBLL();

        private List<Product> _currentList = new();

        public FormSanPham()
        {
            InitializeComponent();
            EnableDoubleBuffer(dgvProduct);
        }

        #region LOAD

        private void FormSanPham_Load(object sender, EventArgs e)
        {
            SetupColumns();

            _currentList = productBLL.GetAll();
            _bindingSource.DataSource = _currentList;
            dgvProduct.DataSource = _bindingSource;

            _searchTimer.Interval = 300;
            _searchTimer.Tick += SearchTimer_Tick;

            dgvProduct.CellFormatting += dgvProduct_CellFormatting;
        }

        #endregion

        #region SEARCH

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            _searchTimer.Stop();
            _searchTimer.Start();
        }

        private void SearchTimer_Tick(object sender, EventArgs e)
        {
            _searchTimer.Stop();

            string keyword = RemoveDiacritics(txtSearch.Text.Trim().ToLower());

            if (string.IsNullOrEmpty(keyword))
            {
                _currentList = productBLL.GetAll();
            }
            else
            {
                _currentList = productBLL.Search(keyword);
            }

            _bindingSource.DataSource = _currentList;
        }

        private string RemoveDiacritics(string text)
        {
            if (string.IsNullOrEmpty(text))
                return "";

            var normalized = text.Normalize(NormalizationForm.FormD);
            var sb = new StringBuilder();

            foreach (var c in normalized)
            {
                if (CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark)
                    sb.Append(c);
            }

            return sb.ToString().Normalize(NormalizationForm.FormC);
        }

        #endregion

        #region CRUD

        private void btnAdd_Click(object sender, EventArgs e)
        {
            using (FormThemSuaSp f = new FormThemSuaSp())
            {
                if (f.ShowDialog() == DialogResult.OK)
                {
                    productBLL.Refresh();
                    ReloadGrid();
                }
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (dgvProduct.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng chọn sản phẩm.");
                return;
            }

            var product = dgvProduct.CurrentRow.DataBoundItem as Product;
            if (product == null) return;

            using (FormThemSuaSp f = new FormThemSuaSp(product))
            {
                if (f.ShowDialog() == DialogResult.OK)
                {
                    productBLL.Refresh();
                    ReloadGrid();
                }
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            //if (dgvProduct.CurrentRow == null)
            //{
            //    MessageBox.Show("Vui lòng chọn sản phẩm.");
            //    return;
            //}

            //var product = dgvProduct.CurrentRow.DataBoundItem as Product;
            //if (product == null) return;

            //var confirm = MessageBox.Show(
            //    $"Bạn có chắc muốn xóa '{product.Name}'?",
            //    "Xác nhận",
            //    MessageBoxButtons.YesNo,
            //    MessageBoxIcon.Warning);

            //if (confirm != DialogResult.Yes)
            //    return;

            //MessageBox.Show(productBLL.XoaHang(product.Id));

            //ReloadGrid();
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            productBLL.Refresh();
            ReloadGrid();
        }

        private void ReloadGrid()
        {
            _currentList = productBLL.GetAll();
            _bindingSource.DataSource = _currentList;
        }

        #endregion

        #region GRID SETUP

        private void SetupColumns()
        {
            dgvProduct.AutoGenerateColumns = false;
            dgvProduct.Columns.Clear();

            dgvProduct.RowTemplate.Height = 80; // Ảnh to hơn
            dgvProduct.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            dgvProduct.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Id",
                DataPropertyName = "Id",
                Visible = false
            });

            dgvProduct.Columns.Add(new DataGridViewImageColumn
            {
                Name = "Image",
                HeaderText = "Hình ảnh",
                ImageLayout = DataGridViewImageCellLayout.Zoom,
                Width = 120
            });

            dgvProduct.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Code",
                HeaderText = "Mã SP",
                DataPropertyName = "Code"
            });

            dgvProduct.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Name",
                HeaderText = "Tên sản phẩm",
                DataPropertyName = "Name"
            });

            dgvProduct.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "SellPrice",
                HeaderText = "Giá bán",
                DataPropertyName = "SellPrice",
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    Format = "N0",
                    Alignment = DataGridViewContentAlignment.MiddleRight
                }
            });

            dgvProduct.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Stock",
                HeaderText = "Tồn",
                DataPropertyName = "Stock"
            });

            dgvProduct.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Status",
                HeaderText = "Trạng thái",
                DataPropertyName = "StatusText"
            });
        }

        #endregion

        #region LOAD IMAGE LAZY

        private void dgvProduct_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (dgvProduct.Columns[e.ColumnIndex].Name != "Image")
                return;

            var product = dgvProduct.Rows[e.RowIndex].DataBoundItem as Product;
            if (product == null || string.IsNullOrEmpty(product.ImagePath))
                return;

            if (!File.Exists(product.ImagePath))
                return;

            try
            {
                using (var temp = Image.FromFile(product.ImagePath))
                {
                    e.Value = new Bitmap(temp);
                }
            }
            catch
            {
                // ignore lỗi ảnh
            }
        }

        #endregion

        #region PERFORMANCE

        private void EnableDoubleBuffer(DataGridView dgv)
        {
            typeof(DataGridView)
                .GetProperty("DoubleBuffered", BindingFlags.Instance | BindingFlags.NonPublic)
                ?.SetValue(dgv, true, null);
        }

        #endregion
    }
}