using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shop.DTO
{
    public class ProductSalesInfo
    {
        public string Code { get; set; }
        public string Name { get; set; }
        public int TotalSold { get; set; } // Số lượng bán ra
        public decimal Revenue { get; set; } // Doanh thu mang lại
    }
}
