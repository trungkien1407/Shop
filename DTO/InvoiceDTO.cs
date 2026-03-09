using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shop.DTO
{
    public class InvoiceDTO
    {
        public int Id { get; set; }
        public decimal TotalAmount { get; set; }
        public int Status { get; set; } // 0: Treo, 1: Đã thanh toán
        // Bỏ qua InvoiceDate vì CSDL đã set DEFAULT CURRENT_TIMESTAMP
        public string PaymentMethod { get; set; } = "Tiền mặt";
    }
}
