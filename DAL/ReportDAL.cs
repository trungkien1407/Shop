using Dapper;
using Shop.DTO;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;

namespace Shop.DAL
{
    public class ReportDAL
    {
        public RevenueSummary GetRevenueSummary(DateTime fromDate, DateTime toDate)
        {
            using (IDbConnection conn = DatabaseHelper.GetConnection())
            {
                conn.Open();

                string sql = @"
                SELECT 
                    IFNULL(SUM(id.Quantity * id.SellPrice),0) AS TotalRevenue,
                    IFNULL(SUM(id.TotalCost),0) AS TotalCost,

                    IFNULL(SUM(CASE 
                        WHEN i.PaymentMethod = 'Cash'
                        THEN id.Quantity * id.SellPrice END),0) AS CashAmount,

                    IFNULL(SUM(CASE 
                        WHEN i.PaymentMethod = 'Transfer'
                        THEN id.Quantity * id.SellPrice END),0) AS TransferAmount

                FROM Invoice i
                JOIN InvoiceDetail id ON i.Id = id.InvoiceId

                WHERE i.Status = 1
                AND date(i.InvoiceDate) BETWEEN date(@FromDate) AND date(@ToDate)
                ";

                var summary = conn.QueryFirstOrDefault<RevenueSummary>(sql, new
                {
                    FromDate = fromDate.ToString("yyyy-MM-dd"),
                    ToDate = toDate.ToString("yyyy-MM-dd")
                });

                return summary ?? new RevenueSummary();
            }
        }

        // Top bán chạy
        public List<ProductSalesInfo> GetTopSellingProducts(int currentYear, int currentMonth, int top = 10)
        {
            using (IDbConnection conn = DatabaseHelper.GetConnection())
            {
                conn.Open();

                string sql = @"
                SELECT p.Code, p.Name,
                       SUM(id.Quantity) AS TotalSold,
                       SUM(id.Quantity * id.SellPrice) AS Revenue
                FROM InvoiceDetail id
                JOIN Invoice i ON id.InvoiceId = i.Id
                JOIN Product p ON id.ProductId = p.Id
                WHERE i.Status = 1
                  AND strftime('%Y', i.InvoiceDate) = @Year
                  AND strftime('%m', i.InvoiceDate) = @Month
                GROUP BY p.Id
                ORDER BY TotalSold DESC
                LIMIT @Top";

                var result = conn.Query<ProductSalesInfo>(sql, new
                {
                    Year = currentYear.ToString("0000"),
                    Month = currentMonth.ToString("00"),
                    Top = top
                });

                return result.AsList();
            }
        }

        // Sản phẩm bán chậm
        public List<ProductSalesInfo> GetSlowSellingProducts(int currentYear, int currentMonth, int top = 10)
        {
            using (IDbConnection conn = DatabaseHelper.GetConnection())
            {
                conn.Open();

                string sql = @"
                SELECT p.Code, p.Name,
                       IFNULL(SUM(id.Quantity),0) AS TotalSold,
                       IFNULL(SUM(id.Quantity * id.SellPrice),0) AS Revenue
                FROM Product p
                LEFT JOIN InvoiceDetail id ON p.Id = id.ProductId
                LEFT JOIN Invoice i ON id.InvoiceId = i.Id
                       AND i.Status = 1
                       AND strftime('%Y', i.InvoiceDate) = @Year
                       AND strftime('%m', i.InvoiceDate) = @Month
                WHERE p.IsActive = 1
                GROUP BY p.Id
                ORDER BY TotalSold ASC, p.Id ASC
                LIMIT @Top";

                var result = conn.Query<ProductSalesInfo>(sql, new
                {
                    Year = currentYear.ToString("0000"),
                    Month = currentMonth.ToString("00"),
                    Top = top
                });

                return result.AsList();
            }
        }
    }
}