using Dapper;
using System.Data;

namespace Shop.DAL
{
    public class ImportDAL
    {
        public long InsertReceipt(IDbConnection conn, IDbTransaction tran, int supplierId, decimal totalAmount)
        {
            var sql = @"
                INSERT INTO ImportReceipt (SupplierId, TotalAmount)
                VALUES (@SupplierId, @TotalAmount);
                SELECT last_insert_rowid();";

            return conn.ExecuteScalar<long>(sql,
                new { SupplierId = supplierId, TotalAmount = totalAmount, },
                tran);
        }

        public void InsertReceiptDetail(IDbConnection conn, IDbTransaction tran,
            long receiptId, int productId, int quantity, decimal importPrice)
        {
            var sql = @"
                INSERT INTO ImportReceiptDetail
                (ReceiptId, ProductId, Quantity, ImportPrice, RemainingQty)
                VALUES (@ReceiptId, @ProductId, @Quantity, @ImportPrice, @RemainingQty);";

            conn.Execute(sql,
                new
                {
                    ReceiptId = receiptId,
                    ProductId = productId,
                    Quantity = quantity,
                    ImportPrice = importPrice,
                    RemainingQty = quantity
                },
                tran);
        }

        public void UpdateProductStock(IDbConnection conn, IDbTransaction tran,
            int productId, int quantity)
        {
            var sql = @"
                UPDATE Product
                SET Stock = Stock + @Quantity
                WHERE Id = @ProductId;";

            conn.Execute(sql,
                new { Quantity = quantity, ProductId = productId },
                tran);
        }
    }
}