using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shop.DTO
{

    public class Product
    {
        public int Id { get; set; }
        public string Code { get; set; }
        public string Name { get; set; }
        public string Unit { get; set; }
        public int SellPrice { get; set; }
        public int MinStock { get; set; }
        public string? ImagePath { get; set; }
        public int isActive { get; set; }
        public int Stock { get; set; }

        public string StatusText
        {
            get
            {
                return isActive == 1 ? "Đang bán" : "Ngưng bán";
            }
        }
        public string DisplayImportText
        {
            get
            {
                return $"{Code} - {Name} ({Unit}) | Tồn: {Stock}";
            }
        }
    }
 }
