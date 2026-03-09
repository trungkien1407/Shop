using Shop.BLL;
using System;
using System.Drawing; // Thêm thư viện này để chỉnh màu
using System.Windows.Forms;

namespace Shop
{
    public partial class DashBoard : Form
    {
        // Biến lưu button đang được chọn
        private Button currentButton;
        private Form activeForm;
        private ProductBLL hangHoaBLL = new ProductBLL();
        public DashBoard()
        {
            InitializeComponent();
            hangHoaBLL.LoadData();

        }

        // Hàm đổi màu nút khi bấm (Hiệu ứng UX)
        private void ActivateButton(object btnSender)
        {
            if (btnSender != null)
            {
                if (currentButton != (Button)btnSender)
                {
                    DisableButton(); // Trả màu nút cũ về bình thường

                    // Chỉnh màu nút mới
                    currentButton = (Button)btnSender;
                    currentButton.BackColor = Color.FromArgb(73, 73, 100); // Màu sáng hơn chút
                    currentButton.ForeColor = Color.White;
                    currentButton.Font = new Font("Segoe UI", 11F, FontStyle.Bold, GraphicsUnit.Point);

                  
                }
            }
        }

        // Hàm trả lại màu cũ cho nút
        private void DisableButton()
        {
            foreach (Control previousBtn in panelMenu.Controls)
            {
                if (previousBtn.GetType() == typeof(Button))
                {
                    previousBtn.BackColor = Color.FromArgb(51, 51, 76);
                    previousBtn.ForeColor = Color.Gainsboro;
                    previousBtn.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point);
                }
            }
        }

        // Hàm mở Form con lồng vào Panel chính (Rất quan trọng)
        private void OpenChildForm(Form childForm, object btnSender)
        {
            if (activeForm != null)
                activeForm.Close();

            ActivateButton(btnSender);
            activeForm = childForm;

            // Cấu hình form con để nhét vừa panel
            childForm.TopLevel = false;
            childForm.FormBorderStyle = FormBorderStyle.None;
            childForm.Dock = DockStyle.Fill;

            this.panelDesktop.Controls.Add(childForm);
            this.panelDesktop.Tag = childForm;
            childForm.BringToFront();
            childForm.Show();
        }

        // --- CÁC SỰ KIỆN CLICK NÚT MENU ---

        private void btnBanHang_Click(object sender, EventArgs e)
        {
            
             OpenChildForm(new FormBanHang(), sender);
            lblTitle.Text = null;
            lblTitle.Text = "BÁN HÀNG";

        }

        private void btnNhapHang_Click(object sender, EventArgs e)
        {
            OpenChildForm(new FormNhapHang(), sender);
            lblTitle.Text = null;
            lblTitle.Text = "NHẬP HÀNG";

        }

        private void btnBaoCao_Click(object sender, EventArgs e)
        {
             OpenChildForm(new FormThongKe(), sender);
            
            lblTitle.Text = null;
            lblTitle.Text = "BÁO CÁO DOANH THU";
        }

        private void btnHoiVien_Click(object sender, EventArgs e)
        {
            // OpenChildForm(new FormKhachHang(), sender);
            ActivateButton(sender);
            lblTitle.Text = null;
            lblTitle.Text = "HỘI VIÊN";
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void DashBoard_Load(object sender, EventArgs e)
        {
        }

        private void btnProduct_Click(object sender, EventArgs e)
        {
            
            OpenChildForm(new FormSanPham(), sender);
            lblTitle.Text = null;
            lblTitle.Text = "SẢN PHẨM";

        }

        private void btnLichSu_Click(object sender,EventArgs e)
        {
            OpenChildForm(new FormLichSu(), sender);
            lblTitle.Text = null;
            lblTitle.Text = "LỊCH SỬ";
        }
    }
}