using System;
using System.Drawing;
using System.Windows.Forms;
using Shop.BLL;

namespace Shop
{
    public partial class FormThongKe : Form
    {
        private ReportBLL _reportBLL = new ReportBLL();

        public FormThongKe()
        {
            InitializeComponent();
        }

        private void FormThongKe_Load(object sender, EventArgs e)
        {
            // Cấu hình định dạng chuẩn cho 2 DataGridView
            FormatGrid(dgvBanChay);
            FormatGrid(dgvBanE);

            // Mở form lên mặc định hiển thị báo cáo của Tháng này
            LoadBaoCao(DateTime.Now, "Thang");

        }

        private void FormatGrid(DataGridView dgv)
        {
            dgv.AutoGenerateColumns = false;
            dgv.Columns.Clear();

            dgv.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Code", HeaderText = "Mã SP", Width = 80 });
            dgv.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Name", HeaderText = "Tên Sản Phẩm", AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill });
            dgv.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "TotalSold", HeaderText = "SL Bán", Width = 80, DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleCenter } });

            var colRevenue = new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Revenue",
                HeaderText = "Doanh thu",
                Width = 120,
                DefaultCellStyle = new DataGridViewCellStyle { Format = "N0", Alignment = DataGridViewContentAlignment.MiddleRight }
            };
            dgv.Columns.Add(colRevenue);

            dgv.EnableHeadersVisualStyles = false;
            dgv.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(240, 240, 240);
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            dgv.ColumnHeadersHeight = 40;
         
        }

        private void LoadBaoCao(DateTime dateRef, string filterType)
        {
            DateTime fromDate = DateTime.Now;
            DateTime toDate = DateTime.Now;

            // Xử lý logic lọc thời gian
            if (filterType == "Ngay")
            {
                fromDate = dateRef.Date;
                toDate = dateRef.Date;
            }
            else if (filterType == "Tuan")
            {
                int diff = (7 + (dateRef.DayOfWeek - DayOfWeek.Monday)) % 7;
                fromDate = dateRef.AddDays(-1 * diff).Date;
                toDate = fromDate.AddDays(6);
            }
            else if (filterType == "Thang")
            {
                fromDate = new DateTime(dateRef.Year, dateRef.Month, 1);
                toDate = fromDate.AddMonths(1).AddDays(-1);
            }
            else if (filterType == "TuyChon")
            {
                fromDate = dtpFrom.Value.Date;
                toDate = dtpTo.Value.Date;
            }

            // Đồng bộ lại ngày hiển thị trên giao diện
            dtpFrom.Value = fromDate;
            dtpTo.Value = toDate;

            // 1. Tải số liệu Tổng quan (Dựa vào chính xác ngày From -> To)
            var summary = _reportBLL.GetRevenueSummary(fromDate, toDate);

            lblTongDoanhThu.Text = $"{summary.TotalRevenue:N0} VNĐ";
            lblTongVon.Text = $"{summary.TotalCost:N0} VNĐ";
            lblTongLai.Text = $"{summary.TotalProfit:N0} VNĐ";

            lblTienMat.Text = $"{summary.CashAmount:N0} VNĐ";
            lblChuyenKhoan.Text = $"{summary.TransferAmount:N0} VNĐ";

            lblTongLai.ForeColor = summary.TotalProfit < 0 ? Color.Crimson : Color.MediumSeaGreen;

            // Đổi màu: Lỗ thì màu Đỏ, Lãi thì màu Xanh lá
            lblTongLai.ForeColor = summary.TotalProfit < 0 ? Color.Crimson : Color.MediumSeaGreen;

            // 2. Tải danh sách Bán chạy / Bán ế
            // Lưu ý: Bảng xếp hạng SP được truy vấn theo Tháng của ngày bắt đầu (fromDate)
            dgvBanChay.DataSource = _reportBLL.GetTopSellingProducts(fromDate.Year, fromDate.Month, 10);
            dgvBanChay.ClearSelection();
            dgvBanE.DataSource = _reportBLL.GetSlowSellingProducts(fromDate.Year, fromDate.Month, 10);
            dgvBanE.ClearSelection();

            // Cập nhật lại tiêu đề GroupBox để biết đang xem tháng nào
            gbBanChay.Text = $"TOP 10 SẢN PHẨM BÁN CHẠY (THÁNG {fromDate.Month}/{fromDate.Year})";
            gbBanE.Text = $"TOP 10 SẢN PHẨM BÁN Ế (THÁNG {fromDate.Month}/{fromDate.Year})";

        }

        #region Các sự kiện nút bấm

        private void btnHnay_Click(object sender, EventArgs e) => LoadBaoCao(DateTime.Now, "Ngay");
        private void btnTuanNay_Click(object sender, EventArgs e) => LoadBaoCao(DateTime.Now, "Tuan");
        private void btnThangNay_Click(object sender, EventArgs e) => LoadBaoCao(DateTime.Now, "Thang");

        private void btnLoc_Click(object sender, EventArgs e)
        {
            if (dtpFrom.Value > dtpTo.Value)
            {
                MessageBox.Show("Ngày bắt đầu không được lớn hơn ngày kết thúc!", "Thông báo lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            LoadBaoCao(DateTime.Now, "TuyChon");
        }

        #endregion
    }
}