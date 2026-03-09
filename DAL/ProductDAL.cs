using Dapper;
using System.Collections.Generic;
using System.Linq;
using Shop.DTO;

namespace Shop.DAL
{
    public class ProductDAL
    {
        #region GET ALL

        public List<Product> GetAll()
        {
            using (var db = DatabaseHelper.GetConnection())
            {
                string sql = "SELECT * FROM Product";
                return db.Query<Product>(sql).ToList();
            }
        }

        #endregion

        #region SEARCH

        public List<Product> Search(string keyword)
        {
            using (var db = DatabaseHelper.GetConnection())
            {
                string sql = @"SELECT * FROM Product 
                               WHERE Name LIKE @kw 
                                  OR Code LIKE @kw";

                return db.Query<Product>(sql,
                    new { kw = $"%{keyword}%" }).ToList();
            }
        }

        #endregion

        #region INSERT

        public bool Insert(Product product)
        {
            using (var db = DatabaseHelper.GetConnection())
            {
                string sql = @"
                    INSERT INTO Product
                    (Code, Name, Unit, SellPrice, MinStock, isActive, ImagePath)
                    VALUES
                    (@Code, @Name, @Unit, @SellPrice, @MinStock, @isActive, @ImagePath);

                    SELECT last_insert_rowid();";

                // Lấy lại Id vừa thêm
                int newId = db.ExecuteScalar<int>(sql, product);
                product.Id = newId;

                return newId > 0;
            }
        }

        #endregion

        #region UPDATE

        public bool Update(Product product)
        {
            using (var db = DatabaseHelper.GetConnection())
            {
                string sql = @"
                    UPDATE Product
                    SET Code = @Code,
                        Name = @Name,
                        Unit = @Unit,
                        SellPrice = @SellPrice,
                        MinStock = @MinStock,
                        isActive = @isActive,
                        ImagePath = @ImagePath,
                                     

                    WHERE Id = @Id";

                int rows = db.Execute(sql, product);
                return rows > 0;
            }
        }

        #endregion

        #region DELETE

        public bool Delete(int id)
        {
            using (var db = DatabaseHelper.GetConnection())
            {
                string sql = "DELETE FROM Product WHERE Id = @Id";
                int rows = db.Execute(sql, new { Id = id });
                return rows > 0;
            }
        }

        #endregion

        #region UPDATE PRICE ALL

        public bool UpdateAll(int soTien)
        {
            using (var db = DatabaseHelper.GetConnection())
            {
                string sql = @"UPDATE Product 
                               SET SellPrice = MAX(0, SellPrice + @gt)";

                int rows = db.Execute(sql, new { gt = soTien });
                return rows > 0;
            }
        }

        #endregion
    }
}