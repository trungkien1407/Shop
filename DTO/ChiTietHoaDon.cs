using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shop.DTO
{
    public class ChiTietHoaDon
    {
        public int Id { get; set; }
        public int IdHoaDon { get; set; }
        public int IdHangHoa { get; set; }
        public int SoLuong { get; set; }
        public double DonGia { get; set; }
        public double ThanhTien { get; set; }

        // Thuộc tính phụ để hiển thị lên Grid
        public string TenHang { get; set; }
        public string Dvt { get; set; }
    }
}
