using System;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using Shop.BLL;
using Shop.DTO;
using System.Drawing.Printing;


namespace Shop
{
    public partial class ucPOS : UserControl
    {
        private BindingList<CartItem> _cartItems;
        private SaleBLL _saleBLL;
        private ProductBLL _productBLL;
        private ListBox lstSuggestions;

        public event EventHandler OrderCompleted;
        public event EventHandler OrderCancelled;

        public ucPOS()
        {
            InitializeComponent();
            _cartItems = new BindingList<CartItem>();
            _saleBLL = new SaleBLL();
            _productBLL = new ProductBLL();

            // Cấu hình DataGridView
            dgvCart.DataSource = _cartItems;
            dgvCart.SelectionMode = DataGridViewSelectionMode.FullRowSelect; // Chọn cả dòng cho dễ nhìn
            dgvCart.RowTemplate.Height = 60;
            dgvCart.ColumnHeadersHeight = 60;
            if (dgvCart.Columns["ProductId"] != null) dgvCart.Columns["ProductId"].Visible = false;
            if (dgvCart.Columns["TotalCost"] != null) dgvCart.Columns["TotalCost"].DefaultCellStyle.Format = "N0";
            if (dgvCart.Columns["SellPrice"] != null) dgvCart.Columns["SellPrice"].DefaultCellStyle.Format = "N0";


            InitializeSuggestionListBox();

            // Đăng ký các sự kiện cơ bản
            txtSearch.TextChanged += TxtSearch_TextChanged;
            txtSearch.KeyDown += TxtSearch_KeyDown;
            btnThanhToan.Click += BtnThanhToan_Click;
            //  btnTreoDon.Click += BtnTreoDon_Click;
            dgvCart.CellValueChanged += DgvCart_CellValueChanged;

            if (btnHuyDon != null)
                btnHuyDon.Click += BtnHuyDon_Click;

            // ĐĂNG KÝ SỰ KIỆN MỚI CHO LƯỚI VÀ NÚT SỐ LƯỢNG
            dgvCart.CellDoubleClick += DgvCart_CellDoubleClick; // Click đúp để xóa
            dgvCart.SelectionChanged += DgvCart_SelectionChanged; // Chọn dòng để bật nút

            // Nếu bạn đã kéo nút btnSoLuong vào giao diện
            if (btnSoLuong != null)
            {
                btnSoLuong.Enabled = false; // Mặc định tắt
                btnSoLuong.Click += BtnSoLuong_Click;
            }
        }

        private void InitializeSuggestionListBox()
        {
            lstSuggestions = new ListBox
            {
                Visible = false,
                Font = new Font("Segoe UI", 12F),
                Cursor = Cursors.Hand,
                Height = 250,
                IntegralHeight = false
            };

            // TÍNH TOÁN LẠI TỌA ĐỘ:
            // Vì ListBox giờ nằm ở ngoài cùng (ucPOS), nên chiều cao (Top) của nó 
            // phải cộng thêm khoảng cách từ trên cùng xuống đến panelTop
            lstSuggestions.Left = panelTop.Left + txtSearch.Left;
            lstSuggestions.Top = panelTop.Top + txtSearch.Bottom + 2;
            lstSuggestions.Width = txtSearch.Width;

            lstSuggestions.KeyDown += LstSuggestions_KeyDown;
            lstSuggestions.MouseClick += LstSuggestions_MouseClick;

            // SỬA Ở ĐÂY: Thêm trực tiếp vào UserControl thay vì panelTop
            this.Controls.Add(lstSuggestions);

            // Nổi lên trên cùng, đảm bảo đè móp đầu dgvCart
            lstSuggestions.BringToFront();
        }

        // --- CÁC SỰ KIỆN TÌM KIẾM ---
        // --- CÁC SỰ KIỆN TÌM KIẾM ---
        private void TxtSearch_TextChanged(object sender, EventArgs e)
        {
            string keyword = txtSearch.Text.Trim();

            // NẾU CHƯA NHẬP GÌ HOẶC XÓA TRẮNG -> ẨN VÀ CO DÃN VỀ 0
            if (string.IsNullOrEmpty(keyword))
            {
                lstSuggestions.DataSource = null;
                lstSuggestions.Visible = false;
                CoDanListBox();
                return;
            }

            // Gọi BLL tìm kiếm (hỗ trợ không dấu)
            var products = _productBLL.Search(keyword)
                                      .Where(p => p.isActive == 1) // Chỉ hiển thị hàng còn bán
                                      .Take(30) // Giới hạn hiển thị để ListBox không quá dài
                                      .ToList();

            if (products.Count > 0)
            {
                var displayList = products.Select(p => new
                {
                    Item = new CartItem { ProductId = p.Id, Code = p.Code, Name = p.Name, SellPrice = p.SellPrice },
                    DisplayText = $"{p.Code} - {p.Name} ({p.Unit}) | Tồn: {p.Stock} | Giá: {p.SellPrice:N0}"
                }).ToList();

                lstSuggestions.DataSource = displayList;
                lstSuggestions.DisplayMember = "DisplayText";
                lstSuggestions.ValueMember = "Item";
                lstSuggestions.ClearSelected();

                lstSuggestions.Visible = true;
                lstSuggestions.BringToFront();

                // GỌI HÀM CO DÃN TẠI ĐÂY SAU KHI ĐÃ ĐỔ DỮ LIỆU
                CoDanListBox();
            }
            else
            {
                // Không tìm thấy gì thì cũng ẩn đi và ép chiều cao về 0
                lstSuggestions.DataSource = null;
                lstSuggestions.Visible = false;
                CoDanListBox();
            }
        }
        

        private void TxtSearch_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Down && lstSuggestions.Visible && lstSuggestions.Items.Count > 0)
            {
                lstSuggestions.Focus();
                lstSuggestions.SelectedIndex = 0;
                e.Handled = true;
                return;
            }

            if (e.KeyCode == Keys.Enter)
            {
                string keyword = txtSearch.Text.Trim();

                if (lstSuggestions.Visible && lstSuggestions.Focused)
                {
                    AddSelectedProductToCart();
                }
                else if (!string.IsNullOrEmpty(keyword))
                {
                    // Tìm chính xác mã để ưu tiên cho máy quét mã vạch
                    var exactCodeProduct = _productBLL.GetAll()
                        .FirstOrDefault(p => p.isActive == 1 && p.Code.Equals(keyword, StringComparison.OrdinalIgnoreCase));

                    if (exactCodeProduct != null)
                    {
                        AddToCart(new CartItem { ProductId = exactCodeProduct.Id, Code = exactCodeProduct.Code, Name = exactCodeProduct.Name, SellPrice = exactCodeProduct.SellPrice });
                        txtSearch.Clear();
                    }
                    else
                    {
                        // Nếu gõ tay -> gọi hàm Search của BLL
                        var searchResults = _productBLL.Search(keyword).Where(p => p.isActive == 1).ToList();

                        if (searchResults.Count == 1)
                        {
                            var p = searchResults.First();
                            AddToCart(new CartItem { ProductId = p.Id, Code = p.Code, Name = p.Name, SellPrice = p.SellPrice });
                            txtSearch.Clear();
                        }
                        else if (searchResults.Count > 1)
                        {
                            // Ép hiển thị lại ListBox nếu có nhiều kết quả
                            TxtSearch_TextChanged(null, null);
                            lstSuggestions.Focus();
                            if (lstSuggestions.Items.Count > 0) lstSuggestions.SelectedIndex = 0;
                        }
                        else
                        {
                            MessageBox.Show("Không tìm thấy sản phẩm!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            txtSearch.SelectAll();
                        }
                    }
                }

                e.Handled = true;
                e.SuppressKeyPress = true;
            }
        }

        private void LstSuggestions_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                AddSelectedProductToCart();
                e.Handled = true; e.SuppressKeyPress = true;
            }
        }

        // Click 1 lần vào ListBox
        private void LstSuggestions_MouseClick(object sender, MouseEventArgs e) => AddSelectedProductToCart();

        private void AddSelectedProductToCart()
        {
            if (lstSuggestions.SelectedItem != null)
            {
                dynamic selectedObj = lstSuggestions.SelectedItem;
                CartItem product = selectedObj.Item;

                AddToCart(product);

                txtSearch.Clear();
                lstSuggestions.Visible = false;
                txtSearch.Focus();
            }
        }

        // --- QUẢN LÝ GIỎ HÀNG ---
        private void AddToCart(CartItem newProduct)
        {
            var existingItem = _cartItems.FirstOrDefault(x => x.ProductId == newProduct.ProductId);
            if (existingItem != null)
            {
                existingItem.Quantity += 1;
                _cartItems.ResetBindings();
            }
            else
            {
                newProduct.Quantity = 1;
                _cartItems.Add(newProduct);
            }
            UpdateTotal();
        }

        private void DgvCart_CellValueChanged(object sender, DataGridViewCellEventArgs e) => UpdateTotal();

        private void UpdateTotal()
        {
            decimal total = _cartItems.Sum(x => x.TotalCost);
            lblTotal.Text = $"Tổng tiền: {total:N0} VNĐ";
        }

        // SỰ KIỆN: Click đúp vào lưới để xóa hàng
        private void DgvCart_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                var item = (CartItem)dgvCart.Rows[e.RowIndex].DataBoundItem;
                var confirm = MessageBox.Show($"Bạn có chắc muốn xóa '{item.Name}' khỏi hóa đơn?", "Xóa sản phẩm", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (confirm == DialogResult.Yes)
                {
                    _cartItems.Remove(item);
                    UpdateTotal();
                }
            }
        }

        // SỰ KIỆN: Bật/tắt nút Số lượng khi chọn hàng
        private void DgvCart_SelectionChanged(object sender, EventArgs e)
        {
            if (btnSoLuong != null)
            {
                // Sáng nút nếu có dòng đang được chọn, ngược lại thì làm mờ
                btnSoLuong.Enabled = dgvCart.CurrentRow != null && dgvCart.CurrentRow.Index >= 0;
            }
        }

        // SỰ KIỆN: Bấm nút Số Lượng
        private void BtnSoLuong_Click(object sender, EventArgs e)
        {
            if (dgvCart.CurrentRow != null && dgvCart.CurrentRow.Index >= 0)
            {
                var item = (CartItem)dgvCart.CurrentRow.DataBoundItem;

                // Gọi hàm hiển thị bảng nhập số lượng
                string input = ShowInputDialog($"Nhập số lượng mới cho:\n{item.Name}", "Thay đổi số lượng", item.Quantity.ToString());

                if (int.TryParse(input, out int newQty) && newQty > 0)
                {
                    item.Quantity = newQty;
                    _cartItems.ResetBindings(); // Ép lưới cập nhật lại tiền
                    UpdateTotal();
                }
                else if (!string.IsNullOrEmpty(input)) // Nếu nhập vớ vẩn (chữ) hoặc số âm
                {
                    MessageBox.Show("Số lượng không hợp lệ!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        // Hàm tạo một bảng InputBox nhỏ gọn nhanh chóng
        private string ShowInputDialog(string text, string caption, string defaultValue)
        {
            Form prompt = new Form()
            {
                Width = 500, // Tăng chiều rộng lên cho thoải mái
                Height = 500,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                Text = caption,
                StartPosition = FormStartPosition.CenterScreen,
                MaximizeBox = false,
                MinimizeBox = false,
                BackColor = Color.White
            };

            Label textLabel = new Label()
            {
                Left = 25,
                Top = 20,
                Text = text,
                AutoSize = true,
                Font = new Font("Segoe UI", 12F), // Chữ nhãn to hơn chút
                MaximumSize = new Size(380, 0) // Nới rộng không gian cho chữ
            };

            TextBox textBox = new TextBox()
            {
                Left = 25,
                Width = 380,
                Text = defaultValue,
                Font = new Font("Segoe UI", 16F) // Số to chà bá cho thu ngân dễ nhìn
            };

            // VADILATE: Bắt sự kiện bàn phím, CHỈ CHO NHẬP SỐ
            textBox.KeyPress += (sender, e) =>
            {
                // Kiểm tra: Nếu phím gõ vào không phải là phím điều khiển (như nút Backspace) 
                // VÀ không phải là Số (0-9) thì chặn lại (e.Handled = true)
                if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
                {
                    e.Handled = true;
                }
            };

            Button confirmation = new Button()
            {
                Text = "XÁC NHẬN",
                Width = 140, // Nút to hơn
                Height = 100,
                DialogResult = DialogResult.OK,
                BackColor = Color.SeaGreen,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 11F, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            confirmation.FlatAppearance.BorderSize = 0;

            prompt.Load += (sender, e) =>
            {
                // Tính toán khoảng cách
                textBox.Top = textLabel.Bottom + 15;
                confirmation.Top = textBox.Bottom + 20;
                confirmation.Left = textBox.Right - confirmation.Width;

                // SỬA LỖI KHUẤT NÚT: Dùng ClientSize thay vì Height
                // ClientSize chỉ tính khu vực màu trắng bên trong form, bỏ qua độ dày của thanh tiêu đề (Title Bar)
                prompt.ClientSize = new Size(450, confirmation.Bottom + 25);
            };

            // Bôi đen số cũ
            prompt.Shown += (s, e) =>
            {
                textBox.Focus();
                textBox.SelectAll();
            };

            prompt.Controls.Add(textLabel);
            prompt.Controls.Add(textBox);
            prompt.Controls.Add(confirmation);
            prompt.AcceptButton = confirmation; // Bấm Enter trên bàn phím là ăn nút Xác nhận

            return prompt.ShowDialog() == DialogResult.OK ? textBox.Text : "";
        }

        // --- THANH TOÁN & HỦY ĐƠN ---
        // private void BtnTreoDon_Click(object sender, EventArgs e) => ProcessOrder(isTreoDon: true);
        private void BtnThanhToan_Click(object sender, EventArgs e) => ProcessOrder();

        private void ProcessOrder()
        {
            if (_cartItems.Count == 0)
            {
                MessageBox.Show("Giỏ hàng đang trống!", "Cảnh báo");
                return;
            }

            decimal totalAmount = _cartItems.Sum(x => x.TotalCost);

            using (FormThanhToan frm = new FormThanhToan(_cartItems.ToList(), totalAmount))
            {
                if (frm.ShowDialog() == DialogResult.OK)
                {
                    string payMethod = frm.PaymentMethod;
                    var result = _saleBLL.Checkout(_cartItems.ToList(), totalAmount, payMethod);

                    if (result.IsSuccess)
                    {
                        _productBLL.Refresh();

                        // IN HÓA ĐƠN NẾU ĐƯỢC CHECK
                        if (frm.RequirePrint)
                        {
                            PrintReceipt(frm.BillContent);
                        }

                        MessageBox.Show(result.Message, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        OrderCompleted?.Invoke(this, EventArgs.Empty);
                    }
                    else
                    {
                        MessageBox.Show(result.Message, "Lỗi giao dịch", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        // HÀM IN HÓA ĐƠN XUỐNG MÁY IN MẶC ĐỊNH
        private void PrintReceipt(string content)
        {
            try
            {
                PrintDocument pd = new PrintDocument();

                // Tùy chọn: Nếu bạn có tên máy in bill cụ thể (VD: Xprinter XP-58) thì điền vào đây, 
                // Nếu không điền thì nó sẽ in ra máy in đang Set Default của Windows.
                // pd.PrinterSettings.PrinterName = "Xprinter"; 

                pd.PrintPage += (sender, e) =>
                {
                    // Thiết lập font chữ máy in nhiệt (Courier New là chuẩn nhất vì các chữ cái có độ rộng bằng nhau)
                    Font font = new Font("Courier New", 10);
                    e.Graphics.DrawString(content, font, Brushes.Black, new PointF(0, 10)); // Vẽ text lên giấy in
                };

                pd.Print(); // Thực thi lệnh in
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không thể in hóa đơn. Lỗi máy in: " + ex.Message, "Lỗi In Ấn", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void BtnHuyDon_Click(object sender, EventArgs e)
        {
            // 1. Nếu trong giỏ ĐANG CÓ HÀNG thì mới hiện bảng hỏi xác nhận xóa
            if (_cartItems.Count > 0)
            {
                var confirm = MessageBox.Show("Bạn có chắc chắn muốn hủy đơn hàng này?\nToàn bộ giỏ hàng sẽ bị xóa.",
                                              "Xác nhận hủy", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                if (confirm == DialogResult.No) return;
            }

            // 2. Kích hoạt sự kiện Hủy (dù giỏ trống hay có hàng đều cho phép đóng Tab)
            OrderCancelled?.Invoke(this, EventArgs.Empty);
        }
        private void CoDanListBox()
        {
            lstSuggestions.IntegralHeight = false;

            // Thêm kiểm tra DataSource == null
            if (lstSuggestions.DataSource == null || lstSuggestions.Items.Count == 0)
            {
                lstSuggestions.Height = 0; // Ép chiều cao về 0 để ẩn hoàn toàn
                return;
            }

            int totalHeight = (lstSuggestions.Items.Count * lstSuggestions.ItemHeight) + 4;
            int maxHeight = 300;

            lstSuggestions.Height = totalHeight > maxHeight ? maxHeight : totalHeight;
        }
        // Tự động bắt focus về ô tìm kiếm mỗi khi ucPOS này được hiển thị
        protected override void OnVisibleChanged(EventArgs e)
        {
            base.OnVisibleChanged(e);
            if (this.Visible && !this.DesignMode)
            {
                txtSearch.Focus();
            }
        }
        #region PHÍM TẮT (SHORTCUTS)

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            switch (keyData)
            {
                case Keys.F1:
                    // F1 - Đổi số lượng: Gọi thẳng hàm sự kiện của nút Số Lượng
                    // Hàm này đã có sẵn logic kiểm tra xem có dòng nào đang được chọn hay không
                    BtnSoLuong_Click(null, null);
                    return true;

                case Keys.F2:
                    // F2 - Hủy đơn
                    BtnHuyDon_Click(null, null);
                    return true;

                case Keys.F3:
                    // F3 - Thanh toán
                    BtnThanhToan_Click(null, null);
                    return true;
            }

            // Nếu bấm các phím khác thì để hệ thống xử lý bình thường
            return base.ProcessCmdKey(ref msg, keyData);
        }

        #endregion



    }
}