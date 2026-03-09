using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shop.DTO
{
    public class RevenueSummary
    {
        public decimal TotalRevenue { get; set; } // Tổng doanh thu
        public decimal TotalCost { get; set; }    // Tổng vốn
        public decimal CashAmount { get; set; }
        public decimal TransferAmount
        {
            get; set;
        }
        public decimal TotalProfit => TotalRevenue - TotalCost; // Tiền lãi
    }
}
