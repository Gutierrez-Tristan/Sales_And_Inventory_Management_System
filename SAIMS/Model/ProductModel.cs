namespace SAIMS.Model
{
    // A simple id + name pair for combo boxes (categories)
    public class LookupItem
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public override string ToString() => Name;
    }

    public class ProductModel
    {
        public int ProductID { get; set; }
        public int SupplierID { get; set; }
        public string SupplierName { get; set; } = "";
        public string ItemName { get; set; } = "";
        public int? CategoryID { get; set; }
        public string CategoryName { get; set; } = "";
        public decimal CostPrice { get; set; }
        public decimal SellingPrice { get; set; }       // final price, VAT included
        public int Stock { get; set; }
        public int ReorderLevel { get; set; }

        public string StockStatus =>
            Stock <= 0 ? "Out of stock" :
            Stock <= ReorderLevel ? "Low" : "OK";
    }
}