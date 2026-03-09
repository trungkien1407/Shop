using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shop.DTO
{
   
        public class KhachHang
        {
            public int Id { get; set; }
            public string TenKhach { get; set; }
            public string Sdt { get; set; }
            public string DiaChi { get; set; }
            public int DiemTichLuy { get; set; }
            public DateTime NgayTao { get; set; }
        }
    
}
