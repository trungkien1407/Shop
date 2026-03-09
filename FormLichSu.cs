using System;
using System.Windows.Forms;
using Shop.BLL;

namespace Shop
{
    public partial class FormLichSu : Form
    {
        private HistoryBLL _historyBLL = new HistoryBLL();

        public FormLichSu()
        {
            InitializeComponent();

            // Dùng CellDoubleClick để mở form chi tiết
            dgvHoaDonBan.CellDoubleClick += DgvHoaDonBan_CellDoubleClick;
            dgvHoaDonNhap.CellDoubleClick += DgvHoaDonNhap_CellDoubleClick;

            // Gắn sự kiện khi người dùng chuyển qua lại giữa 2 tab
            tabControlLichSu.SelectedIndexChanged += TabControlLichSu_SelectedIndexChanged;
        }

        // ==========================================
        // TỐI ƯU LOAD DỮ LIỆU THEO TAB ĐANG MỞ
        // ==========================================
        private void btnLoc_Click(object sender, EventArgs e)
        {
            LoadDataActiveTab();
            MessageBox.Show("da nhan");
        }

        private void TabControlLichSu_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Tự động load lại dữ liệu khi đổi tab để không phải ấn nút "Lọc" lại
            LoadDataActiveTab();
        }

        private void LoadDataActiveTab()
        {
            // Lấy thời gian mốc từ đầu ngày đến cuối ngày
            DateTime fromDate = dtpFrom.Value.Date;
            DateTime toDate = dtpTo.Value.Date.AddDays(1).AddTicks(-1); // Lấy đến 23:59:59 của ngày kết thúc

            // tabControlLichSu.SelectedIndex = 0 là Tab Bán Hàng, 1 là Tab Nhập Hàng
            if (tabControlLichSu.SelectedIndex == 0)
            {
                dgvHoaDonBan.DataSource = _historyBLL.GetSalesHistory(fromDate, toDate);
                FormatGrid(dgvHoaDonBan); // Format lại các cột cho đẹp
            }
            else if (tabControlLichSu.SelectedIndex == 1)
            {
                dgvHoaDonNhap.DataSource = _historyBLL.GetImportHistory(fromDate, toDate);
                FormatGrid(dgvHoaDonNhap); // Format lại các cột cho đẹp
            }
        }

        // ==========================================
        // FORMAT CÁC CỘT HIỂN THỊ TRÊN LƯỚI
        // ==========================================
        private void FormatGrid(DataGridView dgv)
        {
            if (dgv.Columns.Count == 0) return;

            // Vì Dapper dynamic sẽ trả ra tên cột tiếng Anh (Id, TotalAmount...),
            // ta cần đổi lại tiêu đề (HeaderText) sang tiếng Việt và format số tiền.
            if (dgv.Columns["MaHD"] != null) dgv.Columns["MaHD"].HeaderText = "Mã Hóa Đơn";
            if (dgv.Columns["NgayTao"] != null)
            {
                dgv.Columns["NgayTao"].HeaderText = "Ngày Tạo";
                dgv.Columns["NgayTao"].DefaultCellStyle.Format = "dd/MM/yyyy HH:mm"; // Định dạng ngày giờ
            }
            if (dgv.Columns["ThanhToan"] != null) dgv.Columns["ThanhToan"].HeaderText = "Phương Thức";

            if (dgv.Columns["TongTien"] != null)
            {
                dgv.Columns["TongTien"].HeaderText = "Tổng Tiền";
                dgv.Columns["TongTien"].DefaultCellStyle.Format = "N0"; // Có dấu phẩy phân cách hàng nghìn (VD: 100,000)
                dgv.Columns["TongTien"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            }

            // Tương tự cho bên tab Nhập
            if (dgv.Columns["MaNhap"] != null) dgv.Columns["MaNhap"].HeaderText = "Mã Phiếu Nhập";
            if (dgv.Columns["NgayNhap"] != null)
            {
                dgv.Columns["NgayNhap"].HeaderText = "Ngày Nhập";
                dgv.Columns["NgayNhap"].DefaultCellStyle.Format = "dd/MM/yyyy HH:mm";
            }
            if (dgv.Columns["NhaCungCap"] != null) dgv.Columns["NhaCungCap"].HeaderText = "Nhà Cung Cấp";
        }

        // ==========================================
        // MỞ FORM CHI TIẾT
        // ==========================================
        private void DgvHoaDonBan_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                // Thay vì [0], ta dùng tên cột chính xác trả về từ Dapper để tránh lỗi index
                string maHD = dgvHoaDonBan.Rows[e.RowIndex].Cells["MaHD"].Value?.ToString();

                FormChiTietHoaDon frm = new FormChiTietHoaDon(maHD, true);
                frm.ShowDialog();
            }
        }

        private void DgvHoaDonNhap_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                string maHD = dgvHoaDonNhap.Rows[e.RowIndex].Cells["MaNhap"].Value?.ToString();

                FormChiTietHoaDon frm = new FormChiTietHoaDon(maHD, false);
                frm.ShowDialog();
            }
        }

        private void FormLichSu_Load(object sender, EventArgs e)
        {
            LoadDataActiveTab();
        }
    }
}