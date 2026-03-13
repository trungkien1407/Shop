using System;
using System.Collections.Generic;
using System.Data;
using Dapper;
using Shop.DTO;

namespace Shop.DAL
{
    public class InvoiceDAL
    {
        public bool SaveOrder(InvoiceDTO invoice, List<CartItem> cartItems)
        {
            using (IDbConnection conn = DatabaseHelper.GetConnection())
            {
                conn.Open();

                using (IDbTransaction trans = conn.BeginTransaction())
                {
                    try
                    {
                        // 1. Lưu hóa đơn
                        string sqlInvoice = @"INSERT INTO Invoice (TotalAmount, Status, PaymentMethod) 
                                              VALUES (@TotalAmount, @Status, @PaymentMethod);
                                              SELECT last_insert_rowid();";

                        int invoiceId = conn.ExecuteScalar<int>(sqlInvoice, invoice, trans);

                        // 2. Lưu chi tiết hóa đơn
                        foreach (var item in cartItems)
                        {
                            string sqlDetail = @"INSERT INTO InvoiceDetail 
                                (InvoiceId, ProductId, Quantity, SellPrice, TotalCost) 
                                VALUES (@InvoiceId, @ProductId, @Quantity, @SellPrice, 0);
                                SELECT last_insert_rowid();";

                            var detailParams = new
                            {
                                InvoiceId = invoiceId,
                                item.ProductId,
                                item.Quantity,
                                item.SellPrice
                            };

                            int invoiceDetailId = conn.ExecuteScalar<int>(sqlDetail, detailParams, trans);

                            decimal totalCost = 0;

                            // 3. Nếu đã thanh toán -> xử lý tồn kho + FIFO
                            if (invoice.Status == 1)
                            {
                                // 3.1 Trừ tồn kho Product
                                string sqlUpdateStock = @"UPDATE Product 
                                                          SET Stock = Stock - @Qty 
                                                          WHERE Id = @Id";

                                conn.Execute(sqlUpdateStock, new
                                {
                                    Qty = item.Quantity,
                                    Id = item.ProductId
                                }, trans);

                                // 3.2 Lấy các lô nhập theo FIFO
                                string sqlGetLots = @"SELECT Id, RemainingQty, ImportPrice
                                                      FROM ImportReceiptDetail
                                                      WHERE ProductId = @ProductId 
                                                      AND RemainingQty > 0
                                                      ORDER BY CreatedAt ASC";

                                var availableLots = conn.Query(sqlGetLots,
                                    new { ProductId = item.ProductId }, trans).AsList();

                                int quantityNeeded = item.Quantity;

                                foreach (var lot in availableLots)
                                {
                                    if (quantityNeeded <= 0) break;

                                    int qtyToTake = Math.Min(quantityNeeded, (int)lot.RemainingQty);

                                    // tính giá vốn
                                    totalCost += qtyToTake * (decimal)lot.ImportPrice;

                                    // cập nhật tồn lô
                                    string sqlUpdateLot = @"UPDATE ImportReceiptDetail
                                                            SET RemainingQty = RemainingQty - @TakeQty
                                                            WHERE Id = @Id";

                                    conn.Execute(sqlUpdateLot, new
                                    {
                                        TakeQty = qtyToTake,
                                        Id = lot.Id
                                    }, trans);

                                    // lưu lịch sử lô
                                    string sqlInsertLotHistory = @"INSERT INTO InvoiceDetailLot
                                        (InvoiceDetailId, ImportReceiptDetailId, Quantity, ImportPrice)
                                        VALUES (@InvoiceDetailId, @ImportReceiptDetailId, @Quantity, @ImportPrice)";

                                    conn.Execute(sqlInsertLotHistory, new
                                    {
                                        InvoiceDetailId = invoiceDetailId,
                                        ImportReceiptDetailId = lot.Id,
                                        Quantity = qtyToTake,
                                        ImportPrice = lot.ImportPrice
                                    }, trans);

                                    quantityNeeded -= qtyToTake;
                                }

                                if (quantityNeeded > 0)
                                {
                                    throw new Exception($"Sản phẩm {item.Name} không đủ tồn kho!");
                                }

                                // 3.3 Update TotalCost
                                string sqlUpdateCost = @"UPDATE InvoiceDetail
                                                         SET TotalCost = @TotalCost
                                                         WHERE Id = @Id";

                                conn.Execute(sqlUpdateCost, new
                                {
                                    TotalCost = totalCost,
                                    Id = invoiceDetailId
                                }, trans);
                            }
                        }


                        trans.Commit();
                        return true;
                    }
                    catch (Exception ex)
                    {
                        trans.Rollback();
                        throw new Exception("Lỗi khi lưu đơn hàng: " + ex.Message);
                    }
                }
            }
        }
    }
}