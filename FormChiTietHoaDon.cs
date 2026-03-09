using System;
using System.Text;
using System.Drawing;
using System.Drawing.Printing;
using System.Windows.Forms;
using Shop.BLL; // Nhớ khai báo BLL

namespace Shop
{
    public partial class FormChiTietHoaDon : Form
    {
        private string maHoaDon;
        private bool isHoaDonBan;
        private string billContentToPrint;

        // Khởi tạo BLL
        private HistoryBLL _historyBLL = new HistoryBLL();

        public FormChiTietHoaDon(string maHD, bool isHDBan)
        {
            InitializeComponent();
            this.maHoaDon = maHD;
            this.isHoaDonBan = isHDBan;

            SetupForm();
        }

        private void SetupForm()
        {
            lblMaHD.Text = "Mã HĐ: " + maHoaDon;
            rtbBillPreview.Visible = true;

            if (isHoaDonBan)
            {
                lblTieuDe.Text = "HÓA ĐƠN BÁN HÀNG";
                btnInLai.Visible = true;
                btnInLai.Click += BtnInLai_Click;

                LoadBillBan();
            }
            else
            {
                lblTieuDe.Text = "PHIẾU NHẬP HÀNG";
                btnInLai.Visible = false;

                LoadBillNhap();
            }
        }

        // ==========================================
        // 1. DÀNH CHO HÓA ĐƠN BÁN (Có thể in)
        // ==========================================
        private void LoadBillBan()
        {
            // Lấy thông tin Hóa đơn
            var invoice = _historyBLL.GetSaleInvoice(maHoaDon);
            if (invoice == null) return;

            // Lấy chi tiết các mặt hàng
            var details = _historyBLL.GetSaleDetails(maHoaDon);

            // Ép kiểu an toàn từ dynamic
            DateTime ngayTao = invoice.InvoiceDate != null ? Convert.ToDateTime(invoice.InvoiceDate) : DateTime.Now;
            decimal totalAmount = invoice.TotalAmount != null ? Convert.ToDecimal(invoice.TotalAmount) : 0;
            string ptThanhToan = invoice.PaymentMethod != null ? invoice.PaymentMethod.ToString() : "Tiền mặt";

            StringBuilder sb = new StringBuilder();
            sb.AppendLine("         HÓA ĐƠN BÁN HÀNG         ");
            sb.AppendLine("----------------------------------");
            sb.AppendLine($"Mã HĐ: {maHoaDon}");
            sb.AppendLine($"Ngày: {ngayTao.ToString("dd/MM/yyyy HH:mm")}");
            sb.AppendLine($"Thanh toán: {ptThanhToan}");
            sb.AppendLine("----------------------------------");

            // Vòng lặp các sản phẩm trong bill 
            if (details != null)
            {
                foreach (var item in details)
                {
                    string tenSP = item.TenSP?.ToString();
                    int soLuong = item.SoLuong != null ? Convert.ToInt32(item.SoLuong) : 0;
                    decimal donGia = item.DonGia != null ? Convert.ToDecimal(item.DonGia) : 0;
                    decimal thanhTien = item.ThanhTien != null ? Convert.ToDecimal(item.ThanhTien) : 0;

                    sb.AppendLine(tenSP);
                    sb.AppendLine($"{soLuong} x {donGia:N0}".PadRight(20) + $"{thanhTien:N0}".PadLeft(14));
                }
            }

            sb.AppendLine("----------------------------------");
            sb.AppendLine("TỔNG TIỀN:".PadRight(20) + $"{totalAmount:N0}".PadLeft(14));
            sb.AppendLine("----------------------------------");
            sb.AppendLine("      XIN CẢM ƠN QUÝ KHÁCH!       ");

            billContentToPrint = sb.ToString();
            rtbBillPreview.Text = billContentToPrint;
        }

        // ==========================================
        // 2. DÀNH CHO PHIẾU NHẬP HÀNG (Chỉ xem)
        // ==========================================
        private void LoadBillNhap()
        {
            // Lấy thông tin Phiếu nhập
            var receipt = _historyBLL.GetImportReceipt(maHoaDon);
            if (receipt == null) return;

            // Lấy chi tiết nhập
            var details = _historyBLL.GetImportDetails(maHoaDon);

            DateTime ngayNhap = receipt.ImportDate != null ? Convert.ToDateTime(receipt.ImportDate) : DateTime.Now;
            decimal totalAmount = receipt.TotalAmount != null ? Convert.ToDecimal(receipt.TotalAmount) : 0;
            string nhaCungCap = receipt.SupplierName != null ? receipt.SupplierName.ToString() : "Khách lẻ / N/A";

            StringBuilder sb = new StringBuilder();
            sb.AppendLine("         PHIẾU NHẬP HÀNG          ");
            sb.AppendLine("----------------------------------");
            sb.AppendLine($"Mã Nhập: {maHoaDon}");
            sb.AppendLine($"Ngày: {ngayNhap.ToString("dd/MM/yyyy HH:mm")}");
            sb.AppendLine($"NCC: {nhaCungCap}");
            sb.AppendLine("----------------------------------");

            // Vòng lặp các sản phẩm nhập kho
            if (details != null)
            {
                foreach (var item in details)
                {
                    string tenSP = item.TenSP?.ToString();
                    int soLuong = item.SoLuong != null ? Convert.ToInt32(item.SoLuong) : 0;
                    decimal donGia = item.DonGia != null ? Convert.ToDecimal(item.DonGia) : 0;
                    decimal thanhTien = item.ThanhTien != null ? Convert.ToDecimal(item.ThanhTien) : 0;

                    sb.AppendLine(tenSP);
                    sb.AppendLine($"{soLuong} x {donGia:N0}".PadRight(20) + $"{thanhTien:N0}".PadLeft(14));
                }
            }

            sb.AppendLine("----------------------------------");
            sb.AppendLine("TỔNG NHẬP:".PadRight(20) + $"{totalAmount:N0}".PadLeft(14));
            sb.AppendLine("----------------------------------");
            sb.AppendLine("       NGƯỜI NHẬP: ADMIN          ");

            rtbBillPreview.Text = sb.ToString();
        }

        // --- Xử lý sự kiện IN ---
        private void BtnInLai_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(billContentToPrint)) return;

            PrintDocument printDocument = new PrintDocument();
            printDocument.PrintPage += PrintDocument_PrintPage;

            try
            {
                printDocument.Print();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi máy in: " + ex.Message);
            }
        }

        private void PrintDocument_PrintPage(object sender, PrintPageEventArgs e)
        {
            Font printFont = new Font("Courier New", 10);
            e.Graphics.DrawString(billContentToPrint, printFont, Brushes.Black, new PointF(10, 10));
        }

        private void btnDong_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void lblTieuDe_Click(object sender, EventArgs e)
        {
        }
    }
}