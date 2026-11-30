using Microsoft.Data.SqlClient;
using SAIMS.Model;

namespace SAIMS.BusinessLogic.Repository
{
    internal class ProductRepository
    {
        private const string ConnStr = DbConfig.ConnStr;

        // Every store product (including out of stock) for the Stock Inquiry screen
        public List<ProductModel> GetInventory(string? search = null)
        {
            const string sql = @"
                SELECT p.ProductID, p.ItemName, ISNULL(c.Name, '') AS CategoryName,
                       p.SellingPrice, p.Stock, p.ReorderLevel
                FROM tblProduct p
                LEFT JOIN tblCategory c ON c.CategoryID = p.CategoryID
                WHERE (@search IS NULL
                       OR p.ItemName LIKE '%' + @search + '%'
                       OR c.Name     LIKE '%' + @search + '%')
                ORDER BY p.ItemName";

            var list = new List<ProductModel>();
            using var conn = new SqlConnection(ConnStr);
            using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@search",
                string.IsNullOrWhiteSpace(search) ? DBNull.Value : search.Trim());

            conn.Open();
            using var r = cmd.ExecuteReader();
            while (r.Read())
            {
                list.Add(new ProductModel
                {
                    ProductID = r.GetInt32(r.GetOrdinal("ProductID")),
                    ItemName = r["ItemName"].ToString() ?? "",
                    CategoryName = r["CategoryName"].ToString() ?? "",
                    SellingPrice = r.GetDecimal(r.GetOrdinal("SellingPrice")),
                    Stock = r.GetInt32(r.GetOrdinal("Stock")),
                    ReorderLevel = r.GetInt32(r.GetOrdinal("ReorderLevel"))
                });
            }
            return list;
        }

        // Everything the Product Management screen needs
        public List<ProductModel> GetAll(string? search = null)
        {
            const string sql = @"
                SELECT p.ProductID, p.SupplierID, s.Name AS SupplierName,
                       p.ItemName, p.CategoryID, ISNULL(c.Name, '') AS CategoryName,
                       p.CostPrice, p.SellingPrice, p.Stock, p.ReorderLevel
                FROM tblProduct p
                JOIN tblSuppliers s     ON s.SupplierID = p.SupplierID
                LEFT JOIN tblCategory c ON c.CategoryID = p.CategoryID
                WHERE (@search IS NULL
                       OR p.ItemName LIKE '%' + @search + '%'
                       OR c.Name     LIKE '%' + @search + '%'
                       OR s.Name     LIKE '%' + @search + '%')
                ORDER BY p.ItemName";

            var list = new List<ProductModel>();
            using var conn = new SqlConnection(ConnStr);
            using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@search",
                string.IsNullOrWhiteSpace(search) ? DBNull.Value : search.Trim());

            conn.Open();
            using var r = cmd.ExecuteReader();
            int catOrdinal = r.GetOrdinal("CategoryID");
            while (r.Read())
            {
                list.Add(new ProductModel
                {
                    ProductID = r.GetInt32(r.GetOrdinal("ProductID")),
                    SupplierID = r.GetInt32(r.GetOrdinal("SupplierID")),
                    SupplierName = r["SupplierName"].ToString() ?? "",
                    ItemName = r["ItemName"].ToString() ?? "",
                    CategoryID = r.IsDBNull(catOrdinal) ? null : r.GetInt32(catOrdinal),
                    CategoryName = r["CategoryName"].ToString() ?? "",
                    CostPrice = r.GetDecimal(r.GetOrdinal("CostPrice")),
                    SellingPrice = r.GetDecimal(r.GetOrdinal("SellingPrice")),
                    Stock = r.GetInt32(r.GetOrdinal("Stock")),
                    ReorderLevel = r.GetInt32(r.GetOrdinal("ReorderLevel"))
                });
            }
            return list;
        }

        public List<LookupItem> GetCategories()
        {
            var list = new List<LookupItem>();
            using var conn = new SqlConnection(ConnStr);
            using var cmd = new SqlCommand("SELECT CategoryID, Name FROM tblCategory ORDER BY Name", conn);
            conn.Open();
            using var r = cmd.ExecuteReader();
            while (r.Read())
                list.Add(new LookupItem { Id = r.GetInt32(0), Name = r.GetString(1) });
            return list;
        }

        // Is there already another product with this name? (exceptId = 0 when adding)
        public bool NameExists(string name, int exceptId)
        {
            using var conn = new SqlConnection(ConnStr);
            using var cmd = new SqlCommand(
                "SELECT COUNT(*) FROM tblProduct WHERE ItemName=@name AND ProductID<>@id", conn);
            cmd.Parameters.AddWithValue("@name", name);
            cmd.Parameters.AddWithValue("@id", exceptId);
            conn.Open();
            return (int)cmd.ExecuteScalar() > 0;
        }

        // Adds the product. Opening stock (if any) is saved as the first purchase.
        public void Add(ProductModel p, int openingStock)
        {
            using var conn = new SqlConnection(ConnStr);
            conn.Open();
            using var tx = conn.BeginTransaction();   // rolls back automatically if not committed

            int productId;
            using (var cmd = new SqlCommand(
                @"INSERT INTO tblProduct (ItemName, SupplierID, CategoryID, CostPrice, SellingPrice, Stock, ReorderLevel)
                  VALUES (@name, @sid, @cid, @cost, @sell, @stock, @reorder);
                  SELECT CAST(SCOPE_IDENTITY() AS INT);", conn, tx))
            {
                cmd.Parameters.AddWithValue("@name", p.ItemName);
                cmd.Parameters.AddWithValue("@sid", p.SupplierID);
                cmd.Parameters.AddWithValue("@cid", (object?)p.CategoryID ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@cost", p.CostPrice);
                cmd.Parameters.AddWithValue("@sell", p.SellingPrice);
                cmd.Parameters.AddWithValue("@stock", openingStock);
                cmd.Parameters.AddWithValue("@reorder", p.ReorderLevel);
                productId = (int)cmd.ExecuteScalar();
            }

            if (openingStock > 0)
                InsertPurchase(conn, tx, productId, p.SupplierID, openingStock, p.CostPrice, DateTime.Now);

            tx.Commit();
        }

        // Changes the details. Stock is NOT changed here, only Restock does that.
        public void Update(ProductModel p)
        {
            using var conn = new SqlConnection(ConnStr);
            using var cmd = new SqlCommand(
                @"UPDATE tblProduct
                  SET ItemName=@name, SupplierID=@sid, CategoryID=@cid,
                      CostPrice=@cost, SellingPrice=@sell, ReorderLevel=@reorder
                  WHERE ProductID=@id", conn);
            cmd.Parameters.AddWithValue("@name", p.ItemName);
            cmd.Parameters.AddWithValue("@sid", p.SupplierID);
            cmd.Parameters.AddWithValue("@cid", (object?)p.CategoryID ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@cost", p.CostPrice);
            cmd.Parameters.AddWithValue("@sell", p.SellingPrice);
            cmd.Parameters.AddWithValue("@reorder", p.ReorderLevel);
            cmd.Parameters.AddWithValue("@id", p.ProductID);
            conn.Open();
            if (cmd.ExecuteNonQuery() == 0)
                throw new InvalidOperationException("Product not found.");
        }

        // Stock comes in from the supplier: raises store stock and records the purchase
        public void Restock(int productId, int qty, decimal costPerUnit, DateTime date)
        {
            using var conn = new SqlConnection(ConnStr);
            conn.Open();
            using var tx = conn.BeginTransaction();

            int supplierId;
            using (var cmd = new SqlCommand(
                "SELECT SupplierID FROM tblProduct WITH (UPDLOCK) WHERE ProductID=@id", conn, tx))
            {
                cmd.Parameters.AddWithValue("@id", productId);
                object? o = cmd.ExecuteScalar();
                if (o == null) throw new InvalidOperationException("Product not found.");
                supplierId = (int)o;
            }

            using (var cmd = new SqlCommand(
                @"UPDATE tblProduct SET Stock = Stock + @qty, CostPrice = @cost
                  WHERE ProductID=@id", conn, tx))
            {
                cmd.Parameters.AddWithValue("@qty", qty);
                cmd.Parameters.AddWithValue("@cost", costPerUnit);
                cmd.Parameters.AddWithValue("@id", productId);
                cmd.ExecuteNonQuery();
            }

            InsertPurchase(conn, tx, productId, supplierId, qty, costPerUnit, date);
            tx.Commit();
        }

        public bool HasSales(int productId)
        {
            using var conn = new SqlConnection(ConnStr);
            using var cmd = new SqlCommand(
                "SELECT COUNT(*) FROM tblSaleItem WHERE ProductID=@id", conn);
            cmd.Parameters.AddWithValue("@id", productId);
            conn.Open();
            return (int)cmd.ExecuteScalar() > 0;
        }

        // Only for products that were never sold. Their purchase records go with them.
        public void Delete(int productId)
        {
            using var conn = new SqlConnection(ConnStr);
            conn.Open();
            using var tx = conn.BeginTransaction();

            using (var cmd = new SqlCommand(
                @"DELETE FROM tblProductUnit WHERE ProductID=@id;
                  DELETE FROM tblPurchase    WHERE ProductID=@id;
                  DELETE FROM tblProduct     WHERE ProductID=@id;", conn, tx))
            {
                cmd.Parameters.AddWithValue("@id", productId);
                cmd.ExecuteNonQuery();
            }
            tx.Commit();
        }

        private static void InsertPurchase(SqlConnection conn, SqlTransaction tx, int productId,
                                           int supplierId, int qty, decimal cost, DateTime date)
        {
            using var cmd = new SqlCommand(
                @"INSERT INTO tblPurchase (ProductID, SupplierID, Quantity, CostPerUnit, TotalCost, PurchaseDate)
                  VALUES (@pid, @sid, @qty, @cost, @total, @date)", conn, tx);
            cmd.Parameters.AddWithValue("@pid", productId);
            cmd.Parameters.AddWithValue("@sid", supplierId);
            cmd.Parameters.AddWithValue("@qty", qty);
            cmd.Parameters.AddWithValue("@cost", cost);
            cmd.Parameters.AddWithValue("@total", cost * qty);
            cmd.Parameters.AddWithValue("@date", date);
            cmd.ExecuteNonQuery();
        }

        // Products the cashier can sell: in stock only
        public List<ProductModel> GetForSale(string? search = null)
        {
            const string sql = @"
                SELECT p.ProductID, p.ItemName, ISNULL(c.Name, '') AS CategoryName,
                       p.SellingPrice, p.Stock
                FROM tblProduct p
                LEFT JOIN tblCategory c ON c.CategoryID = p.CategoryID
                WHERE p.Stock > 0
                  AND (@search IS NULL
                       OR p.ItemName LIKE '%' + @search + '%'
                       OR c.Name     LIKE '%' + @search + '%')
                ORDER BY p.ItemName";

            var list = new List<ProductModel>();
            using var conn = new SqlConnection(ConnStr);
            using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@search",
                string.IsNullOrWhiteSpace(search) ? DBNull.Value : search.Trim());

            conn.Open();
            using var r = cmd.ExecuteReader();
            while (r.Read())
            {
                list.Add(new ProductModel
                {
                    ProductID = r.GetInt32(r.GetOrdinal("ProductID")),
                    ItemName = r["ItemName"].ToString() ?? "",
                    CategoryName = r["CategoryName"].ToString() ?? "",
                    SellingPrice = r.GetDecimal(r.GetOrdinal("SellingPrice")),
                    Stock = r.GetInt32(r.GetOrdinal("Stock"))
                });
            }
            return list;
        }
    }
}