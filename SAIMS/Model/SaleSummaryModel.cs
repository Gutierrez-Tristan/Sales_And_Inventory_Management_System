namespace SAIMS.Model
{
    public class SaleSummaryModel
    {
        public int SaleID { get; set; }
        public DateTime SaleDate { get; set; }
        public int CashierID { get; set; }
        public string CashierName { get; set; } = "";
        public int ItemCount { get; set; }
        public decimal Subtotal { get; set; }
        public decimal Discount { get; set; }
        public decimal VatAmount { get; set; }          // VAT that is inside the total
        public decimal Total { get; set; }
        public string PaymentMethod { get; set; } = "";
        public decimal AmountPaid { get; set; }
        public decimal ChangeAmount { get; set; }
    }
}