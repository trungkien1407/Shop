using System;
using System.Collections.Generic;
using System.Data;
using Shop.DAL;

namespace Shop.BLL
{
    public class HistoryBLL
    {
        private readonly HistoryDAL _historyDAL = new HistoryDAL();

        public DataTable GetSalesHistory(DateTime tuNgay, DateTime denNgay)
        {
            return _historyDAL.GetSalesHistory(tuNgay, denNgay);
        }

        public dynamic GetSaleInvoice(string maHD) => _historyDAL.GetSaleInvoiceById(maHD);

        public IEnumerable<dynamic> GetSaleDetails(string maHD) => _historyDAL.GetSaleDetails(maHD);

        public DataTable GetImportHistory(DateTime tuNgay, DateTime denNgay)
        {
            return _historyDAL.GetImportHistory(tuNgay, denNgay);
        }

        public dynamic GetImportReceipt(string maHD) => _historyDAL.GetImportReceiptById(maHD);

        public IEnumerable<dynamic> GetImportDetails(string maHD) => _historyDAL.GetImportDetails(maHD);
    }
}