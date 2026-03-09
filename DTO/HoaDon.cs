using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shop.DTO
{
    public class HoaDon
    {
        public int Id { get; set; }
        public string MaHoaDon { get; set; }
        public DateTime NgayTao { get; set; }
        public int? IdKhachHang { get; set; } // Có thể null nếu khách lẻ
        public double TongTienHang { get; set; }
        public double GiamGia { get; set; }
        public double ThanhTien { get; set; }
        public int LoaiThanhToan { get; set; } // 0: Tiền mặt, 1: CK
        public string GhiChu { get; set; }

        // Thuộc tính phụ để hiển thị tên khách (Dùng khi join bảng)
        public string TenKhachHang { get; set; }
    }
}
