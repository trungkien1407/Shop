using Shop.DAL;
using Dapper;
using System.Data;

namespace Shop.BLL
{
    public class ImportBLL
    {
        private readonly ImportDAL _importDAL = new();
        private readonly ProductBLL _productBLL = new();


        public void ImportGoods(int supplierId,
            List<(int productId, int quantity, decimal importPrice)> items)
        {
            if (items == null || items.Count == 0)
                throw new Exception("Chưa có hàng để nhập.");

            using var conn = DatabaseHelper.GetConnection();
            conn.Open();

            using var tran = conn.BeginTransaction();

            try
            {
                decimal totalAmount = 0;

                foreach (var item in items)
                    totalAmount += item.quantity * item.importPrice;

                // 1️⃣ Insert Receipt
                var receiptId = _importDAL.InsertReceipt(conn, tran, supplierId, totalAmount);

                foreach (var item in items)
                {
                    if (item.quantity <= 0 || item.importPrice <= 0)
                        throw new Exception("Dữ liệu nhập không hợp lệ.");

                    // 2️⃣ Insert Detail
                    _importDAL.InsertReceiptDetail(conn, tran,
                        receiptId, item.productId,
                        item.quantity, item.importPrice);

                    // 3️⃣ Update Stock
                    _importDAL.UpdateProductStock(conn, tran,
                        item.productId, item.quantity);
                }
                tran.Commit();
                _productBLL.Refresh();
             
            }
            catch
            {
                tran.Rollback();
                throw;
            }
        }
    }
}