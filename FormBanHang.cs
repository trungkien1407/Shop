using System;
using System.Windows.Forms;


namespace Shop
{
    public partial class FormBanHang : Form
    {
        private int _tabCounter = 1;

        public FormBanHang()
        {
            InitializeComponent();
            btnTaoTabMoi.Click += BtnTaoTabMoi_Click;

            // Khởi tạo mở sẵn 1 Tab khi vừa vào màn hình bán hàng
            AddNewPOSTab();
        }

        private void BtnTaoTabMoi_Click(object sender, EventArgs e)
        {
            AddNewPOSTab();
        }

        private void AddNewPOSTab()
        {
            TabPage newTabPage = new TabPage($"Đơn hàng {_tabCounter}");

            ucPOS posControl = new ucPOS();
            posControl.Dock = DockStyle.Fill;

            // Lắng nghe 1: Khi thanh toán/treo đơn thành công -> Gọi hàm Đóng Tab
            posControl.OrderCompleted += (sender, e) =>
            {
                CloseTab(newTabPage);
            };

            // LẮNG NGHE 2 (QUAN TRỌNG): Khi bấm nút Hủy đơn trong ucPOS -> Gọi hàm Đóng Tab
            posControl.OrderCancelled += (sender, e) =>
            {
                CloseTab(newTabPage);
            };

            newTabPage.Controls.Add(posControl);
            tabControlOrders.TabPages.Add(newTabPage);
            tabControlOrders.SelectedTab = newTabPage;

            _tabCounter++;
        }

        // Viết gọn lại hàm đóng Tab để dùng chung
        private void CloseTab(TabPage tabToClose)
        {
            // Gỡ Tab ra khỏi thanh TabControl
            tabControlOrders.TabPages.Remove(tabToClose);

            // Nếu đóng sạch bách không còn Tab nào, tự động đẻ ra 1 Tab mới cho thu ngân làm việc
            if (tabControlOrders.TabPages.Count == 0)
            {
                AddNewPOSTab();
            }
        }
    }
}