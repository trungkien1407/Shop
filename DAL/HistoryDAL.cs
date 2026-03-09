using System;
using System.Data;
using Dapper;

namespace Shop.DAL
{
    public class HistoryDAL
    {
        // ================= LỊCH SỬ BÁN HÀNG =================
        public DataTable GetSalesHistory(DateTime tuNgay, DateTime denNgay)
        {
            using (IDbConnection conn = DatabaseHelper.GetConnection())
            {
                string sql = @"
                    SELECT Id AS MaHD, InvoiceDate AS NgayTao, PaymentMethod AS ThanhToan, TotalAmount AS TongTien 
                    FROM Invoice 
                    WHERE InvoiceDate >= @TuNgay AND InvoiceDate <= @DenNgay
                    ORDER BY InvoiceDate DESC";

                // Dùng ExecuteReader để đọc cấu trúc cột, dù data có 0 dòng
                var reader = conn.ExecuteReader(sql, new
                {
                    TuNgay = tuNgay.ToString("yyyy-MM-dd HH:mm:ss"),
                    DenNgay = denNgay.ToString("yyyy-MM-dd HH:mm:ss")
                });

                DataTable dt = new DataTable();
                dt.Load(reader); // Đổ dữ liệu và cấu trúc cột vào DataTable
                return dt;
            }
        }

        public dynamic GetSaleInvoiceById(string maHD)
        {
            using (IDbConnection conn = DatabaseHelper.GetConnection())
            {
                string sql = "SELECT Id, InvoiceDate, TotalAmount, PaymentMethod FROM Invoice WHERE Id = @Id";
                return conn.QueryFirstOrDefault(sql, new { Id = maHD });
            }
        }

        public IEnumerable<dynamic> GetSaleDetails(string maHD)
        {
            using (IDbConnection conn = DatabaseHelper.GetConnection())
            {
                string sql = @"
                    SELECT p.Name AS TenSP, d.Quantity AS SoLuong, d.SellPrice AS DonGia, d.TotalCost AS ThanhTien
                    FROM InvoiceDetail d
                    INNER JOIN Product p ON d.ProductId = p.Id
                    WHERE d.InvoiceId = @Id";
                return conn.Query(sql, new { Id = maHD });
            }
        }

        // ================= LỊCH SỬ NHẬP HÀNG =================
        public DataTable GetImportHistory(DateTime tuNgay, DateTime denNgay)
        {
            using (IDbConnection conn = DatabaseHelper.GetConnection())
            {
                string sql = @"
                    SELECT r.Id AS MaNhap, r.ImportDate AS NgayNhap, s.Name AS NhaCungCap, r.TotalAmount AS TongTien
                    FROM ImportReceipt r
                    LEFT JOIN Supplier s ON r.SupplierId = s.Id
                    WHERE r.ImportDate >= @TuNgay AND r.ImportDate <= @DenNgay
                    ORDER BY r.ImportDate DESC";

                var reader = conn.ExecuteReader(sql, new
                {
                    TuNgay = tuNgay.ToString("yyyy-MM-dd HH:mm:ss"),
                    DenNgay = denNgay.ToString("yyyy-MM-dd HH:mm:ss")
                });

                DataTable dt = new DataTable();
                dt.Load(reader);
                return dt;
            }
        }

        public dynamic GetImportReceiptById(string maHD)
        {
            using (IDbConnection conn = DatabaseHelper.GetConnection())
            {
                string sql = @"
                    SELECT r.Id, r.ImportDate, r.TotalAmount, s.Name AS SupplierName 
                    FROM ImportReceipt r
                    LEFT JOIN Supplier s ON r.SupplierId = s.Id
                    WHERE r.Id = @Id";
                return conn.QueryFirstOrDefault(sql, new { Id = maHD });
            }
        }

        public IEnumerable<dynamic> GetImportDetails(string maHD)
        {
            using (IDbConnection conn = DatabaseHelper.GetConnection())
            {
                string sql = @"
                    SELECT p.Name AS TenSP, d.Quantity AS SoLuong, d.ImportPrice AS DonGia, (d.Quantity * d.ImportPrice) AS ThanhTien
                    FROM ImportReceiptDetail d
                    INNER JOIN Product p ON d.ProductId = p.Id
                    WHERE d.ReceiptId = @Id";
                return conn.Query(sql, new { Id = maHD });
            }
        }
    }
}