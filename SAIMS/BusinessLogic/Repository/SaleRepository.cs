using Microsoft.Data.SqlClient;
using SAIMS.Model;

namespace SAIMS.BusinessLogic.Repository
{
    internal class SaleRepository
    {
        private const string ConnStr = DbConfig.ConnStr;

        // NEW: reads the real price and pieces-per-unit of each cart item from tblProductUnit.
        // Returns null if all is OK, otherwise an error message.
        public string? ResolveUnits(List<SaleItemModel> items)
        {
            using var conn = new SqlConnection(ConnStr);
            conn.Open();

            foreach (var item in items)
            {
                using var cmd = new SqlCommand(
                    @"SELECT PiecesPerUnit, Price FROM tblProductUnit
                      WHERE ProductID = @pid AND UnitName = @unit", conn);
                cmd.Parameters.AddWithValue("@pid", item.ProductID);
                cmd.Parameters.AddWithValue("@unit", item.UnitName);

                using var r = cmd.ExecuteReader();
                if (!r.Read())
                    return $"{item.ItemName} cannot be sold as {item.UnitName}.";

                item.PiecesPerUnit = r.GetInt32(0);
                item.UnitPrice = r.GetDecimal(1);
            }
            return null;
        }

        // Saves the sale + items and deducts store stock (in PIECES). All or nothing.
        // The reference number (GCash / Card; null for cash) is saved together with the sale.
        public int Add(SaleModel sale)
        {
            using var conn = new SqlConnection(ConnStr);
            conn.Open();
            using var tx = conn.BeginTransaction();   // rolls back automatically if not committed

            int saleId;
            using (var cmd = new SqlCommand(
                @"INSERT INTO tblSale (CashierID, Subtotal, Discount, DiscountType, VatRate, VatAmount, Total, PaymentMethod, ReferenceNo, AmountPaid, ChangeAmount)
                  OUTPUT INSERTED.SaleID
                  VALUES (@cashier, @sub, @disc, @dtype, @vatRate, @vat, @total, @method, @ref, @paid, @change)", conn, tx))
            {
                cmd.Parameters.AddWithValue("@cashier", sale.CashierID);
                cmd.Parameters.AddWithValue("@sub", sale.Subtotal);
                cmd.Parameters.AddWithValue("@disc", sale.Discount);
                cmd.Parameters.AddWithValue("@dtype", sale.DiscountType);
                cmd.Parameters.AddWithValue("@vatRate", sale.VatRate);
                cmd.Parameters.AddWithValue("@vat", sale.VatAmount);
                cmd.Parameters.AddWithValue("@total", sale.Total);
                cmd.Parameters.AddWithValue("@method", sale.PaymentMethod);
                cmd.Parameters.AddWithValue("@ref", (object?)sale.ReferenceNo ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@paid", sale.AmountPaid);
                cmd.Parameters.AddWithValue("@change", sale.ChangeAmount);
                saleId = (int)cmd.ExecuteScalar();
            }

            foreach (var item in sale.Items)
            {
                // Deduct PIECES (Quantity x PiecesPerUnit), only if enough stock is left
                using (var cmd = new SqlCommand(
                    @"UPDATE tblProduct SET Stock = Stock - @pieces
                      WHERE ProductID=@pid AND Stock >= @pieces", conn, tx))
                {
                    cmd.Parameters.AddWithValue("@pieces", item.PiecesSold);
                    cmd.Parameters.AddWithValue("@pid", item.ProductID);
                    if (cmd.ExecuteNonQuery() == 0)
                        throw new InvalidOperationException($"Not enough stock for {item.ItemName}.");
                }

                // Quantity here = number of UNITS sold (for example, 2 boxes)
                using (var cmd = new SqlCommand(
                    @"INSERT INTO tblSaleItem (SaleID, ProductID, Quantity, UnitPrice, LineTotal, UnitName, PiecesPerUnit)
                      VALUES (@sid, @pid, @qty, @price, @line, @unit, @ppu)", conn, tx))
                {
                    cmd.Parameters.AddWithValue("@sid", saleId);
                    cmd.Parameters.AddWithValue("@pid", item.ProductID);
                    cmd.Parameters.AddWithValue("@qty", item.Quantity);
                    cmd.Parameters.AddWithValue("@price", item.UnitPrice);
                    cmd.Parameters.AddWithValue("@line", item.LineTotal);
                    cmd.Parameters.AddWithValue("@unit", item.UnitName);
                    cmd.Parameters.AddWithValue("@ppu", item.PiecesPerUnit);
                    cmd.ExecuteNonQuery();
                }
            }

            tx.Commit();
            return saleId;
        }

        // =============== TRANSACTIONS ===============
        // Pass null to skip a filter:
        //   cashierId = only that cashier's sales
        //   from / to = date range (the "to" day is included)
        //   top       = only the latest N sales
        public List<SaleSummaryModel> GetTransactions(string? search = null, int? cashierId = null,
                                                      DateTime? from = null, DateTime? to = null,
                                                      int? top = null)
        {
            const string sql = @"
                SELECT TOP (@top) s.SaleID, s.SaleDate, s.CashierID, ISNULL(u.Username, '') AS CashierName,
                       s.Subtotal, s.Discount, s.VatAmount, s.Total, s.PaymentMethod,
                       s.AmountPaid, s.ChangeAmount,
                       ISNULL((SELECT SUM(si.Quantity) FROM tblSaleItem si
                               WHERE si.SaleID = s.SaleID), 0) AS ItemCount
                FROM tblSale s
                LEFT JOIN Users u ON u.Id = s.CashierID
                WHERE (@cashier IS NULL OR s.CashierID = @cashier)
                  AND (@from IS NULL OR s.SaleDate >= @from)
                  AND (@to   IS NULL OR s.SaleDate <  @to)
                  AND (@search IS NULL
                       OR CAST(s.SaleID AS VARCHAR(20)) LIKE '%' + @search + '%'
                       OR u.Username LIKE '%' + @search + '%')
                ORDER BY s.SaleID DESC";

            var list = new List<SaleSummaryModel>();
            using var conn = new SqlConnection(ConnStr);
            using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@top", top ?? int.MaxValue);
            cmd.Parameters.AddWithValue("@cashier", (object?)cashierId ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@from", from.HasValue ? from.Value.Date : DBNull.Value);
            cmd.Parameters.AddWithValue("@to", to.HasValue ? to.Value.Date.AddDays(1) : DBNull.Value);
            cmd.Parameters.AddWithValue("@search",
                string.IsNullOrWhiteSpace(search) ? DBNull.Value : search.Trim());

            conn.Open();
            using var r = cmd.ExecuteReader();
            while (r.Read())
            {
                list.Add(new SaleSummaryModel
                {
                    SaleID = r.GetInt32(r.GetOrdinal("SaleID")),
                    SaleDate = r.GetDateTime(r.GetOrdinal("SaleDate")),
                    CashierID = Convert.ToInt32(r["CashierID"]),
                    CashierName = r["CashierName"].ToString() ?? "",
                    Subtotal = r.GetDecimal(r.GetOrdinal("Subtotal")),
                    Discount = r.GetDecimal(r.GetOrdinal("Discount")),
                    VatAmount = r.GetDecimal(r.GetOrdinal("VatAmount")),
                    Total = r.GetDecimal(r.GetOrdinal("Total")),
                    PaymentMethod = r["PaymentMethod"].ToString() ?? "",
                    AmountPaid = r.GetDecimal(r.GetOrdinal("AmountPaid")),
                    ChangeAmount = r.GetDecimal(r.GetOrdinal("ChangeAmount")),
                    ItemCount = Convert.ToInt32(r["ItemCount"])
                });
            }
            return list;
        }

        // Rebuilds a saved sale (with its items) for reprinting the receipt
        public SaleModel? GetSale(int saleId)
        {
            const string headSql = @"SELECT CashierID, Subtotal, Discount, DiscountType, VatRate, VatAmount, Total,
                                            PaymentMethod, AmountPaid, ChangeAmount
                                     FROM tblSale WHERE SaleID=@id";
            const string itemSql = @"
                SELECT si.ProductID, p.ItemName, si.Quantity, si.UnitPrice, si.UnitName, si.PiecesPerUnit
                FROM tblSaleItem si
                JOIN tblProduct p ON p.ProductID = si.ProductID
                WHERE si.SaleID=@id";

            using var conn = new SqlConnection(ConnStr);
            conn.Open();

            var sale = new SaleModel();
            using (var cmd = new SqlCommand(headSql, conn))
            {
                cmd.Parameters.AddWithValue("@id", saleId);
                using var r = cmd.ExecuteReader();
                if (!r.Read()) return null;
                sale.CashierID = Convert.ToInt32(r["CashierID"]);
                sale.Subtotal = r.GetDecimal(r.GetOrdinal("Subtotal"));
                sale.Discount = r.GetDecimal(r.GetOrdinal("Discount"));
                sale.DiscountType = r["DiscountType"].ToString() ?? "None";
                sale.VatRate = r.GetDecimal(r.GetOrdinal("VatRate"));
                sale.VatAmount = r.GetDecimal(r.GetOrdinal("VatAmount"));
                sale.Total = r.GetDecimal(r.GetOrdinal("Total"));
                sale.PaymentMethod = r["PaymentMethod"].ToString() ?? "Cash";
                sale.AmountPaid = r.GetDecimal(r.GetOrdinal("AmountPaid"));
                sale.ChangeAmount = r.GetDecimal(r.GetOrdinal("ChangeAmount"));
            }

            var items = new List<SaleItemModel>();
            using (var cmd = new SqlCommand(itemSql, conn))
            {
                cmd.Parameters.AddWithValue("@id", saleId);
                using var r = cmd.ExecuteReader();
                while (r.Read())
                {
                    items.Add(new SaleItemModel
                    {
                        ProductID = r.GetInt32(0),
                        ItemName = r.GetString(1),
                        Quantity = r.GetInt32(2),
                        UnitPrice = r.GetDecimal(3),
                        UnitName = r.GetString(4),
                        PiecesPerUnit = r.GetInt32(5)
                    });
                }
            }
            sale.Items = items;
            return sale;
        }
    }
}