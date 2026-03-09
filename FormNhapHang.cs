using Shop.BLL;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using Shop.DTO;
using System.Globalization;

namespace Shop
{
    public partial class FormNhapHang : Form
    {
        private ProductBLL productBLL = new ProductBLL();
        private List<Product> _allProducts;
        private Product _selectedProduct;
        private ImportBLL importBLL = new ImportBLL();

        public FormNhapHang()
        {
            InitializeComponent();
            InitDataGridView();
        }

        private void FormNhapHang_Load(object sender, EventArgs e)
        {
            _allProducts = productBLL.GetAll();

            lstProducts.DisplayMember = "DisplayImportText";
            lstProducts.DataSource = null; // ĐỂ NULL ĐỂ KHÔNG HIỆN GÌ LÚC MỚI MỞ

            txtSearch.Font = new Font("Segoe UI", 12);
            lstProducts.Font = new Font("Segoe UI", 11);

            CoDanListBox();
            lstProducts.KeyDown += lstProducts_KeyDown;
        }

        #region INIT GRID

        private void InitDataGridView()
        {
            dgvChiTietNhap.Columns.Clear();
            dgvChiTietNhap.AutoGenerateColumns = false;
            dgvChiTietNhap.AllowUserToAddRows = false;
            dgvChiTietNhap.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            var colProductId = new DataGridViewTextBoxColumn();
            colProductId.Name = "colProductId";
            colProductId.Visible = false;
            dgvChiTietNhap.Columns.Add(colProductId);
            dgvChiTietNhap.Columns.Add("colMaHang", "Mã hàng");
            dgvChiTietNhap.Columns.Add("colTenHang", "Tên hàng");
            dgvChiTietNhap.Columns.Add("colDonVi", "Đơn vị");
            dgvChiTietNhap.Columns.Add("colSoLuong", "Số lượng");
            dgvChiTietNhap.Columns.Add("colGiaNhap", "Giá nhập");
            dgvChiTietNhap.Columns.Add("colThanhTien", "Thành tiền");
            dgvChiTietNhap.RowTemplate.Height = 60;
            dgvChiTietNhap.ColumnHeadersHeight = 60;

            dgvChiTietNhap.DefaultCellStyle.Font = new Font("Segoe UI", 14);
            dgvChiTietNhap.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 14, FontStyle.Bold);

            dgvChiTietNhap.EnableHeadersVisualStyles = false;
        }

        #endregion

        #region TÌM KIẾM VÀ HIỂN THỊ

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            string keyword = txtSearch.Text.Trim();

            // NẾU TỪ KHÓA TRỐNG -> XÓA DỮ LIỆU VÀ CO LISTBOX LẠI BẰNG 0
            if (string.IsNullOrEmpty(keyword))
            {
                lstProducts.DataSource = null;
                CoDanListBox();
                return;
            }

            // Nếu có chữ thì mới bắt đầu tìm
            var filtered = productBLL.Search(keyword);

            lstProducts.DataSource = filtered;
            lstProducts.DisplayMember = "DisplayImportText"; // THÊM DÒNG NÀY: Gán lại DisplayMember
            lstProducts.ClearSelected();

            // Tự động co dãn ListBox theo số lượng tìm được
            CoDanListBox();
        }

        // HÀM MỚI: Tự động tính toán chiều cao của ListBox
        private void CoDanListBox()
        {
            // Tắt chế độ IntegralHeight để ListBox có thể tùy chỉnh từng pixel chính xác
            lstProducts.IntegralHeight = false;

            if (lstProducts.Items.Count == 0)
            {
                lstProducts.Height = 100; // Ẩn luôn nếu không có kết quả (hoặc bạn có thể để 30 nếu muốn)
                return;
            }

            // Tính tổng chiều cao: Số lượng item * chiều cao mỗi item + 4px (độ dày của viền border)
            int totalHeight = (lstProducts.Items.Count * lstProducts.ItemHeight) + 4;

            // Đặt mức giới hạn chiều cao tối đa (ví dụ 300 pixel) để danh sách không bị kéo dài tít mù tắp xuống đáy màn hình
            int maxHeight = 500;

            // Nếu tổng chiều cao < 300 thì lấy đúng bằng tổng chiều cao, nếu lớn hơn thì chốt cứng ở 300 (và nó sẽ hiện thanh cuộn Scrollbar)
            lstProducts.Height = totalHeight > maxHeight ? maxHeight : totalHeight;
        }

        private void txtSearch_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter && lstProducts.Items.Count > 0)
            {
                lstProducts.SelectedIndex = 0;
                lstProducts_Click(null, null);
                e.Handled = true;
                e.SuppressKeyPress = true; // Chặn tiếng "bíp" của Windows khi ấn Enter
            }
            // Bấm mũi tên xuống để nhảy xuống danh sách chọn
            else if (e.KeyCode == Keys.Down && lstProducts.Items.Count > 0)
            {
                lstProducts.Focus();
                lstProducts.SelectedIndex = 0;
                e.Handled = true;
            }
        }

        private void lstProducts_Click(object sender, EventArgs e)
        {
            if (lstProducts.SelectedItem is Product product)
            {
                _selectedProduct = product;

                numSoLuong.Value = 1;
                numGiaNhap.Value = 0;
                lblThanhTienItem.Text = "0 VNĐ";
            }
        }

        // Bổ sung thêm sự kiện để chọn sản phẩm bằng phím Enter ngay trên ListBox
        private void lstProducts_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                lstProducts_Click(null, null);
                e.Handled = true;
                e.SuppressKeyPress = true;

                // Trả lại Focus cho TextBox tìm kiếm, hoặc nhảy sang ô nhập Số Lượng tùy ý bạn
                numSoLuong.Focus();
            }
        }

        #endregion

        #region THÊM VÀO DANH SÁCH

        private void btnThemVaoDanhSach_Click(object sender, EventArgs e)
        {
            if (_selectedProduct == null) return;

            int soLuong = (int)numSoLuong.Value;
            decimal giaNhap = numGiaNhap.Value;
            decimal thanhTien = soLuong * giaNhap;

            foreach (DataGridViewRow row in dgvChiTietNhap.Rows)
            {
                if (row.Cells["colMaHang"].Value?.ToString() == _selectedProduct.Code)
                {
                    int oldQty = Convert.ToInt32(row.Cells["colSoLuong"].Value);
                    int newQty = oldQty + soLuong;

                    row.Cells["colSoLuong"].Value = newQty;
                    row.Cells["colGiaNhap"].Value = giaNhap;
                    row.Cells["colThanhTien"].Value = newQty * giaNhap;

                    CapNhatTongTien();
                    return;
                }
            }

            dgvChiTietNhap.Rows.Add(
                _selectedProduct.Id,
                _selectedProduct.Code,
                _selectedProduct.Name,
                _selectedProduct.Unit,
                soLuong,
                giaNhap,
                thanhTien
            );

            CapNhatTongTien();
        }

        #endregion

        #region TÍNH TIỀN

        private void TinhTien_ValueChanged(object sender, EventArgs e)
        {
            decimal thanhTien = numSoLuong.Value * numGiaNhap.Value;
            lblThanhTienItem.Text = $"{thanhTien:N0} VNĐ";
        }

        private void CapNhatTongTien()
        {
            decimal tong = 0;

            foreach (DataGridViewRow row in dgvChiTietNhap.Rows)
            {
                if (row.Cells["colThanhTien"].Value != null)
                {
                    tong += Convert.ToDecimal(row.Cells["colThanhTien"].Value);
                }
            }

            lblTongTienPhieu.Text = $"{tong:N0} VNĐ";
        }

        #endregion

        #region KHÁC

        private void btnAddNew_Click(object sender, EventArgs e)
        {
            using (FormThemSuaSp f = new FormThemSuaSp())
            {
                if (f.ShowDialog() == DialogResult.OK)
                {
                    productBLL.Refresh();
                    _allProducts = productBLL.GetAll();

                    lstProducts.DisplayMember = "DisplayImportText";
                    lstProducts.DataSource = _allProducts;
                }
            }

          
        }

        private void btnLuuPhieu_Click(object sender, EventArgs e)
        {
            try
            {
                var items = new List<(int productId, int quantity, decimal importPrice)>();

                foreach (DataGridViewRow row in dgvChiTietNhap.Rows)
                {
                    if (row.IsNewRow) continue;

                    int productId = Convert.ToInt32(row.Cells["colProductId"].Value);
                    int quantity = Convert.ToInt32(row.Cells["colSoLuong"].Value);
                    decimal price = Convert.ToDecimal(row.Cells["colGiaNhap"].Value);
                    if (quantity <= 0 || price <= 0)
                    {
                        MessageBox.Show("Có sản phẩm có số lượng hoặc giá bằng 0.");
                        return;
                    }
                    items.Add((productId, quantity, price));
                }

                if (items.Count == 0)
                {
                    MessageBox.Show("Chưa có sản phẩm nào để nhập.");
                    return;
                }

                int supplierId = 1; // mặc định

                var importBLL = new ImportBLL();
                importBLL.ImportGoods(supplierId, items);

                MessageBox.Show("Nhập hàng thành công!");

                dgvChiTietNhap.Rows.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
        }
        private void dgvChiTietNhap_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            // Kiểm tra không click vào header
            if (e.RowIndex < 0) return;

            var result = MessageBox.Show(
                "Bạn có muốn xóa dòng này khỏi phiếu nhập?",
                "Xác nhận",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                dgvChiTietNhap.Rows.RemoveAt(e.RowIndex);
                CapNhatTongTien();
            }
        }

        #endregion
    }
}