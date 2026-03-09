using System;
using System.Collections.Generic;
using Shop.DAL;
using Shop.DTO;

namespace Shop.BLL
{
    public class ReportBLL
    {
        private readonly ReportDAL _reportDAL = new ReportDAL();

        public RevenueSummary GetRevenueSummary(DateTime fromDate, DateTime toDate)
        {
            // Có thể thêm logic kiểm tra ngày tháng ở đây nếu cần (VD: fromDate > toDate thì báo lỗi)
            if(fromDate > toDate)
            {
                throw new ArgumentException("Thời gian trước phải nhỏ hơn thời gian sau");
                
            }
            return _reportDAL.GetRevenueSummary(fromDate, toDate);
        }

        public List<ProductSalesInfo> GetTopSellingProducts(int currentYear, int currentMonth, int top = 10)
        {
            return _reportDAL.GetTopSellingProducts(currentYear, currentMonth, top);
        }

        public List<ProductSalesInfo> GetSlowSellingProducts(int currentYear, int currentMonth, int top = 10)
        {
            return _reportDAL.GetSlowSellingProducts(currentYear, currentMonth, top);
        }
    }
}