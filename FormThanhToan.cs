using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Forms;
using Shop.DTO;

namespace Shop
{
    public partial class FormThanhToan : Form
    {
        private List<CartItem> _cart;
        private decimal _totalAmount;

        // Các thuộc tính truyền ra ngoài cho ucPOS biết
        public string PaymentMethod { get; private set; } = "Tiền mặt";
        public bool RequirePrint { get; private set; } = true;
        public string BillContent { get; private set; }

        public FormThanhToan(List<CartItem> cart, decimal totalAmount)
        {
            InitializeComponent(); // Bắt buộc gọi để WinForms vẽ giao diện từ Designer lên

            _cart = cart;
            _totalAmount = totalAmount;

            // Đổ dữ liệu tổng tiền lên Label
            lblTotalAmount.Text = _totalAmount.ToString("N0") + " đ";

            // Tạo preview hóa đơn
            GenerateBillPreview();
        }

        private void GenerateBillPreview()
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine("         HÓA ĐƠN BÁN HÀNG         ");
            sb.AppendLine("----------------------------------");
            sb.AppendLine($"Ngày: {DateTime.Now.ToString("dd/MM/yyyy HH:mm")}");
            sb.AppendLine("----------------------------------");

            foreach (var item in _cart)
            {
                sb.AppendLine(item.Name);
                sb.AppendLine($"{item.Quantity} x {item.SellPrice:N0}".PadRight(20) + $"{item.TotalCost:N0}".PadLeft(14));
            }

            sb.AppendLine("----------------------------------");
            sb.AppendLine("TỔNG TIỀN:".PadRight(20) + $"{_totalAmount:N0}".PadLeft(14));
            sb.AppendLine("----------------------------------");
            sb.AppendLine("      XIN CẢM ƠN QUÝ KHÁCH!       ");

            BillContent = sb.ToString(); // Lưu lại nội dung để gửi cho máy in
            rtbBillPreview.Text = BillContent;
        }

        private void TxtKhachDua_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar)) e.Handled = true;
        }

        private void TxtKhachDua_TextChanged(object sender, EventArgs e)
        {
            if (decimal.TryParse(txtKhachDua.Text, out decimal khachDua))
            {
                decimal tienThua = khachDua - _totalAmount;
                lblTienThua.Text = tienThua > 0 ? tienThua.ToString("N0") + " đ" : "0 đ";
            }
            else
            {
                lblTienThua.Text = "0 đ";
            }
        }

        private void ChkChuyenKhoan_CheckedChanged(object sender, EventArgs e)
        {
            txtKhachDua.Enabled = !chkChuyenKhoan.Checked;
            if (chkChuyenKhoan.Checked)
            {
                txtKhachDua.Text = _totalAmount.ToString("N0").Replace(".", "").Replace(",", "");
                lblTienThua.Text = "0 đ";
            }
            else
            {
                txtKhachDua.Clear();
            }
        }

        private void BtnXacNhan_Click(object sender, EventArgs e)
        {
            PaymentMethod = chkChuyenKhoan.Checked ? "Transfer" : "Cash";
            RequirePrint = chkInHoaDon.Checked;
        }

        private void FormThanhToan_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.F12)
            {
                btnXacNhan.PerformClick();
            }
        }
    }
}