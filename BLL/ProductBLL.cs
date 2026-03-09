using System;
using System.Collections.Generic;
using System.Linq;
using Shop.DAL;
using Shop.DTO;

namespace Shop.BLL
{
    public class ProductBLL
    {
        private readonly ProductDAL _dal = new ProductDAL();

        // Cache dùng chung toàn hệ thống
        private static List<Product> _cache = new List<Product>();

        #region LOAD DATA

        public void LoadData()
        {
            _cache = _dal.GetAll() ?? new List<Product>();
        }

        private void EnsureLoaded()
        {
            if (_cache == null || _cache.Count == 0)
                LoadData();
        }

        #endregion

        #region GET

        public List<Product> GetAll()
        {
            EnsureLoaded();
            return _cache;
        }

        public List<Product> Search(string keyword)
        {
            EnsureLoaded();

            if (string.IsNullOrWhiteSpace(keyword))
                return _cache;

            keyword = keyword.Trim();

            // 1. Chuyển từ khóa gõ vào thành KHÔNG DẤU và viết thường
            string unsignedKeyword = RemoveDiacritics(keyword).ToLower();

            return _cache.Where(p =>
            {
                // 2. Chuyển Tên và Mã trong Cache thành KHÔNG DẤU và viết thường để so sánh
                bool matchName = p.Name != null && RemoveDiacritics(p.Name).ToLower().Contains(unsignedKeyword);
                bool matchCode = p.Code != null && RemoveDiacritics(p.Code).ToLower().Contains(unsignedKeyword);

                return matchName || matchCode;
            }).ToList();
        }
        private string RemoveDiacritics(string text)
        {
            if (string.IsNullOrWhiteSpace(text)) return text;

            // Xử lý riêng chữ đ/Đ của tiếng Việt vì Unicode không coi nó là chữ d thêm dấu
            text = text.Replace("đ", "d").Replace("Đ", "D");

            // Tách các ký tự có dấu thành ký tự gốc và dấu (VD: 'á' -> 'a' và dấu sắc)
            var normalizedString = text.Normalize(System.Text.NormalizationForm.FormD);
            var stringBuilder = new System.Text.StringBuilder(capacity: normalizedString.Length);

            foreach (char c in normalizedString)
            {
                var unicodeCategory = System.Globalization.CharUnicodeInfo.GetUnicodeCategory(c);
                // Nếu không phải là dấu (NonSpacingMark) thì mới giữ lại
                if (unicodeCategory != System.Globalization.UnicodeCategory.NonSpacingMark)
                {
                    stringBuilder.Append(c);
                }
            }

            return stringBuilder.ToString().Normalize(System.Text.NormalizationForm.FormC);
        }

        #endregion

        #region INSERT

        public string ThemHang(Product product)
        {
            if (IsCodeExists(product.Code))
                throw new Exception("Mã sản phẩm đã tồn tại.");

            if (IsNameExists(product.Name))
                throw new Exception("Tên sản phẩm đã tồn tại.");

            _dal.Insert(product);
            _cache.Add(product);

            return "Thêm sản phẩm thành công!";
        }

        #endregion

        #region UPDATE

        public string SuaHang(Product product)
        {
            EnsureLoaded();

            if (IsCodeExists(product.Code, product.Id))
                throw new Exception("Mã sản phẩm đã tồn tại.");

            if (IsNameExists(product.Name, product.Id))
                throw new Exception("Tên sản phẩm đã tồn tại.");

            if (_dal.Update(product))
            {
                var item = _cache.FirstOrDefault(x => x.Id == product.Id);
                if (item != null)
                {
                    item.Code = product.Code;
                    item.Name = product.Name;
                    item.SellPrice = product.SellPrice;
                    item.MinStock = product.MinStock;
                    item.Unit = product.Unit;
                    item.isActive = product.isActive;
                    item.ImagePath = product.ImagePath;
                }

                return "Cập nhật thành công!";
            }

            return "Lỗi khi cập nhật!";
        }


        #endregion

        #region DELETE

        public string XoaHang(int id)
        {
            if (_dal.Delete(id))
            {
                EnsureLoaded();

                var item = _cache.FirstOrDefault(x => x.Id == id);
                if (item != null)
                    _cache.Remove(item);

                return "Đã xóa thành công!";
            }

            return "Xóa thất bại!";
        }
        public bool IsCodeExists(string code, int? ignoreId = null)
        {
            EnsureLoaded();

            code = code?.Trim().ToLower();

            return _cache.Any(p =>
                p.Code != null &&
                p.Code.ToLower() == code &&
                (!ignoreId.HasValue || p.Id != ignoreId.Value)
            );
        }

        public bool IsNameExists(string name, int? ignoreId = null)
        {
            EnsureLoaded();

            name = name?.Trim().ToLower();

            return _cache.Any(p =>
                p.Name != null &&
                p.Name.ToLower() == name &&
                (!ignoreId.HasValue || p.Id != ignoreId.Value)
            );
        }
        #endregion

        #region REFRESH

        public void Refresh()
        {
            LoadData();
        }

        #endregion
    }
}