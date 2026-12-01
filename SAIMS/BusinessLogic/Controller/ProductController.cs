using Microsoft.Data.SqlClient;
using SAIMS.BusinessLogic.Repository;
using SAIMS.Model;

namespace SAIMS.BusinessLogic
{
    public class ProductController
    {
        private const decimal MaxMoney = 99999999.99m;   // fits DECIMAL(10,2)

        // How many days back a restock can be dated (the Restock screen uses this too)
        public const int MaxBackdateDays = 30;

        private readonly ProductRepository _repo = new();

        public List<ProductModel> GetAll(string? search = null) => _repo.GetAll(search);
        public List<ProductModel> GetForSale(string? search = null) => _repo.GetForSale(search);
        public List<LookupItem> GetCategories() => _repo.GetCategories();
        public List<ProductUnitModel> GetUnits(int productId)
        {
            var list = new List<ProductUnitModel>();

            using var conn = new SqlConnection(DbConfig.ConnStr);
            using var cmd = new SqlCommand(
          @"SELECT UnitID, ProductID, UnitName, PiecesPerUnit, Price
          FROM tblProductUnit
          WHERE ProductID = @id
          ORDER BY PiecesPerUnit", conn);
            cmd.Parameters.AddWithValue("@id", productId);

            conn.Open();
            using var r = cmd.ExecuteReader();
            while (r.Read())
            {
                list.Add(new ProductUnitModel
                {
                    UnitID = r.GetInt32(0),
                    ProductID = r.GetInt32(1),
                    UnitName = r.GetString(2),
                    PiecesPerUnit = r.GetInt32(3),
                    Price = r.GetDecimal(4)
                });
            }
            return list;
        }
        public List<ProductModel> GetInventory(string? search = null, string? status = "All")
        {
            var list = _repo.GetInventory(search);
            if (string.IsNullOrWhiteSpace(status) ||
                status.Equals("All", StringComparison.OrdinalIgnoreCase))
                return list;

            return list.Where(p => MatchesStatus(p, status.Trim())).ToList();
        }

        private static bool MatchesStatus(ProductModel p, string status)
        {
            if (status.Contains("out", StringComparison.OrdinalIgnoreCase))
                return p.StockStatus == "Out of stock";
            if (status.Contains("low", StringComparison.OrdinalIgnoreCase))
                return p.StockStatus == "Low";
            return p.StockStatus == "OK";
        }

        // Each method returns null when it worked, otherwise the error message
        public string? Add(ProductModel p, int openingStock)
        {
            p.ItemName = p.ItemName.Trim();
            string? error = Validate(p);
            if (error != null) return error;
            if (openingStock < 0) return "Opening stock cannot be negative.";
            if (_repo.NameExists(p.ItemName, 0)) return "A product with this name already exists.";

            try { _repo.Add(p, openingStock); return null; }
            catch (InvalidOperationException ex) { return ex.Message; }
        }

        public string? Update(ProductModel p)
        {
            p.ItemName = p.ItemName.Trim();
            string? error = Validate(p);
            if (error != null) return error;
            if (_repo.NameExists(p.ItemName, p.ProductID)) return "A product with this name already exists.";

            try { _repo.Update(p); return null; }
            catch (InvalidOperationException ex) { return ex.Message; }
        }

        public string? Restock(int productId, int qty, decimal costPerUnit, DateTime date)
        {
            if (qty <= 0) return "Quantity received must be more than zero.";
            if (costPerUnit <= 0) return "Enter the cost per unit.";
            if (costPerUnit > MaxMoney) return "Cost per unit is too large.";
            if (date.Date > DateTime.Today) return "The date received cannot be in the future.";
            if (date.Date < DateTime.Today.AddDays(-MaxBackdateDays))
                return $"The date received cannot be more than {MaxBackdateDays} days ago.";

            try { _repo.Restock(productId, qty, costPerUnit, date); return null; }
            catch (InvalidOperationException ex) { return ex.Message; }
        }

        public string? Delete(int productId)
        {
            if (_repo.HasSales(productId))
                return "This product already has sales, so it cannot be deleted.";

            try { _repo.Delete(productId); return null; }
            catch (SqlException) { return "This product is still used by other records and cannot be deleted."; }
        }

        private static string? Validate(ProductModel p)
        {
            if (string.IsNullOrWhiteSpace(p.ItemName)) return "Enter the product name.";
            if (p.ItemName.Length > 100) return "Product name is too long (100 characters max).";
            if (p.SupplierID <= 0) return "Select a supplier.";
            if (p.CategoryID is null or <= 0) return "Select a category.";
            if (p.CostPrice <= 0) return "Enter the cost price.";
            if (p.SellingPrice <= 0) return "Enter the selling price.";
            if (p.CostPrice > MaxMoney || p.SellingPrice > MaxMoney) return "A price is too large.";
            if (p.ReorderLevel < 0) return "Reorder level cannot be negative.";
            return null;
        }
    }
}