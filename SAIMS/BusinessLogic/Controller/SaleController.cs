using SAIMS.BusinessLogic.Repository;
using SAIMS.Model;

namespace SAIMS.BusinessLogic
{
    public class SaleController
    {
        private const int CashierRecentLimit = 20;   // how many recent sales a cashier can see

        private readonly SaleRepository _repo = new();

        private static int CurrentUserId() => Convert.ToInt32(UserSession.Current?.Id ?? 0);

        // Returns null when the sale is saved, otherwise the error message
        public string? Checkout(SaleModel sale, out int saleId)
        {
            saleId = 0;

            if (sale.CashierID <= 0) return "No cashier is logged in.";
            if (sale.Items.Count == 0) return "The cart is empty.";
            if (sale.Items.Any(i => i.Quantity <= 0))
                return "A cart item has an invalid quantity.";
            if (sale.Items.Any(i => string.IsNullOrWhiteSpace(i.UnitName)))
                return "A cart item has no unit.";

            // NEW: the unit price and pieces-per-unit are read from the database,
            // so the UI cannot send a wrong price or a wrong box size.
            string? unitError = _repo.ResolveUnits(sale.Items);
            if (unitError != null) return unitError;

            // The totals are recomputed here, so the UI cannot send wrong numbers.
            // Prices already include VAT (see SaleCalculator).
            sale.Subtotal = sale.Items.Sum(i => i.UnitPrice * i.Quantity);

            var t = SaleCalculator.Compute(sale.Subtotal, sale.DiscountType);
            sale.Discount = t.Discount;
            sale.VatRate = t.VatRate;
            sale.VatAmount = t.Vat;
            sale.Total = t.Total;

            // GCash / Card are paid in the exact amount
            if (!PaymentTypes.IsCash(sale.PaymentMethod))
                sale.AmountPaid = sale.Total;
            if (sale.AmountPaid < sale.Total)
                return "Amount paid is less than the total.";
            sale.ChangeAmount = sale.AmountPaid - sale.Total;

            try
            {
                saleId = _repo.Add(sale);
                return null;
            }
            catch (InvalidOperationException ex) { return ex.Message; }
        }

        // =============== TRANSACTIONS ===============
        // The role rules live here, so no screen can bypass them:
        //   Admin   -> full history (any filter the screen asks for)
        //   Cashier -> only their own sales, and only the latest few
        //   nobody logged in -> nothing
        public List<SaleSummaryModel> GetTransactions(string? search = null, int? cashierId = null,
                                                      DateTime? from = null, DateTime? to = null,
                                                      int? top = null)
        {
            if (UserSession.IsCashier)
            {
                cashierId = CurrentUserId();
                from = null;
                to = null;
                top = Math.Min(top ?? CashierRecentLimit, CashierRecentLimit);
            }
            else if (!UserSession.IsAdmin)
            {
                return new List<SaleSummaryModel>();
            }

            return _repo.GetTransactions(search, cashierId, from, to, top);
        }

        // A cashier can only open their own receipts
        public SaleModel? GetSale(int saleId)
        {
            var sale = _repo.GetSale(saleId);
            if (sale == null) return null;

            if (UserSession.IsAdmin) return sale;
            if (UserSession.IsCashier && sale.CashierID == CurrentUserId()) return sale;
            return null;
        }
    }
}