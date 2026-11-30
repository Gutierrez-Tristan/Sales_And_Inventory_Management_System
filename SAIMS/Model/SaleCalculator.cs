namespace SAIMS.Model
{
    // Everything a sale needs, worked out from the VAT-inclusive subtotal
    public readonly record struct SaleTotals(
        decimal Subtotal,    // sum of the price tags (VAT already inside)
        decimal Discount,    // the 20% Senior/PWD discount (0 for a normal sale)
        decimal VatRemoved,  // VAT taken out of the price for VAT-exempt sales
        decimal Vat,         // VAT that is inside the total (0 for VAT-exempt sales)
        decimal Total,       // what the customer pays
        decimal VatRate);    // 0.12 for a normal sale, 0 for a VAT-exempt sale

    public static class SaleCalculator
    {
        public const decimal DefaultVatRate = 0.12m;
        public const decimal SeniorPwdRate = 0.20m;

        public static readonly string[] DiscountTypes = { "None", "Senior Citizen", "PWD" };

        // Senior Citizen and PWD purchases are VAT-exempt
        public static bool IsVatExempt(string? type) => type == "Senior Citizen" || type == "PWD";

        private static decimal Round2(decimal v) => Math.Round(v, 2, MidpointRounding.AwayFromZero);

        // Prices already include VAT, so the total never goes above the price tags.
        //
        // Normal sale:   Total = Subtotal            (VAT shown is the part inside the total)
        // Senior / PWD:  Net      = Subtotal / 1.12  (take the VAT out first)
        //                Discount = 20% of Net
        //                Total    = Net - Discount
        public static SaleTotals Compute(decimal subtotal, string? discountType)
        {
            subtotal = Math.Max(subtotal, 0);

            if (IsVatExempt(discountType))
            {
                decimal net = Round2(subtotal / (1 + DefaultVatRate));
                decimal discount = Round2(net * SeniorPwdRate);
                return new SaleTotals(subtotal, discount, subtotal - net, 0m, net - discount, 0m);
            }

            decimal vat = Round2(subtotal * DefaultVatRate / (1 + DefaultVatRate));
            return new SaleTotals(subtotal, 0m, 0m, vat, subtotal, DefaultVatRate);
        }
    }
}