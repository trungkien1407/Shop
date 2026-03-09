using System;
using System.Collections.Generic;
using Shop.DAL;
using Shop.DTO;

namespace Shop.BLL
{
    public class SaleBLL
    {
        private readonly InvoiceDAL _invoiceDAL = new InvoiceDAL();

        public (bool IsSuccess, string Message) Checkout(List<CartItem> cart, decimal total, string paymentMethod)
        {
            if (cart == null || cart.Count == 0)
                return (false, "Giỏ hàng đang trống, không thể lưu!");

            try
            {
                var invoice = new InvoiceDTO
                {
                    TotalAmount = total,
                    Status = 1, // Mặc định luôn là đã thanh toán
                    PaymentMethod = paymentMethod // "Tiền mặt" hoặc "Chuyển khoản"
                };

                bool result = _invoiceDAL.SaveOrder(invoice, cart);

                if (result)
                {
                    // Trả về thông báo động theo phương thức thanh toán luôn cho chuyên nghiệp
                    return (true, $"Thanh toán thành công ({paymentMethod})!");
                }
                else
                {
                    return (false, "Có lỗi xảy ra nhưng không rõ nguyên nhân.");
                }
            }
            catch (Exception ex)
            {
                return (false, ex.Message);
            }
        }
    }
}