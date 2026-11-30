using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Drawing.Printing;
using SAIMS.Model;

namespace SAIMS.UI
{
    // Draws and previews a receipt. Used by the POS (after checkout)
    // and by the Transaction form (View Receipt / reprint).
    internal static class ReceiptPrinter
    {
        // ---- edit these for your store ----
        private const string StoreName = "INVEXA";
        private const string StoreTagline = "Sales and Inventory System";
        private const string StoreAddress = "123 Sample Street, City";
        private const string StoreContact = "Tel: 0900 000 0000";
        private const float LogoHeight = 80;        // printed logo height (1/100 inch)
        private const bool LogoGrayscale = false;   // true = grey logo (best for thermal printers)
        private const bool ThermalPaper = true;     // true = 80 mm roll, false = normal A4/Letter
        private const float ReceiptWidth = 315;     // 80 mm in 1/100 inch

        // Builds the receipt document (does not show anything).
        // Used by ShowPreview and by the Transaction form.
        public static PrintDocument CreateDocument(SaleModel sale, int saleId,
                                                   DateTime date, string cashier)
        {
            var doc = new PrintDocument { DocumentName = $"Receipt #{saleId}" };

            if (ThermalPaper)
            {
                // 80 mm roll. Height fits the content.
                int height = (int)Draw(null, sale, saleId, date, cashier) + 20;
                doc.DefaultPageSettings.PaperSize = new PaperSize("Receipt80mm", (int)ReceiptWidth, height);
                doc.DefaultPageSettings.Margins = new Margins(0, 0, 0, 0);
            }

            doc.PrintPage += (s, ev) =>
            {
                var g = ev.Graphics!;

                // Center the receipt on whatever paper the printer really uses
                float x = (ev.PageBounds.Width - ReceiptWidth) / 2f - ev.PageSettings.HardMarginX;
                g.TranslateTransform(Math.Max(x, 0), 0);

                Draw(g, sale, saleId, date, cashier);
                ev.HasMorePages = false;
            };

            return doc;
        }

        // Shows the receipt in the popup form (ReceiptViewer) with Print / Close buttons.
        public static void ShowPreview(IWin32Window owner, SaleModel sale, int saleId,
                                       DateTime date, string cashier)
        {
            try
            {
                using var doc = CreateDocument(sale, saleId, date, cashier);
                using var viewer = new ReceiptViewer(doc, $"Receipt - Sale #{saleId}");
                viewer.ShowDialog(owner);
            }
            catch (InvalidPrinterException)
            {
                MessageBox.Show("No printer is installed. Add a printer (e.g. Microsoft Print to PDF) to view receipts.",
                    "Receipt", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not show the receipt: " + ex.Message, "Print");
            }
        }

        // Short unit name for the receipt: "Piece" becomes "pc", the others stay the same
        private static string UnitLabel(string unitName) =>
            string.Equals(unitName, "Piece", StringComparison.OrdinalIgnoreCase) ? "pc" : unitName;

        // Draws the receipt. Pass g = null to only measure it. Returns the final height.
        // Units are 1/100 inch, which is what printers use.
        private static float Draw(Graphics? g, SaleModel sale, int saleId, DateTime date, string cashier)
        {
            // ----- values for the totals (printed from what was saved with the sale) -----
            decimal subtotal = sale.Items.Sum(i => i.UnitPrice * i.Quantity);
            bool exempt = SaleCalculator.IsVatExempt(sale.DiscountType);
            decimal vatRemoved = exempt ? subtotal - sale.Discount - sale.Total : 0;   // VAT taken out of the price
            string discLabel = $"Discount ({sale.DiscountType} 20%)";
            string payMethod = string.IsNullOrWhiteSpace(sale.PaymentMethod) ? "Cash" : sale.PaymentMethod;

            const float L = 10, CW = 295;   // left margin, content width
            float y = 10;

            using var fBody = new Font("Consolas", 8);
            using var fBold = new Font("Consolas", 8, FontStyle.Bold);
            using var fSmall = new Font("Consolas", 7);
            using var fTitle = new Font("Consolas", 14, FontStyle.Bold);
            using var fTotal = new Font("Consolas", 11, FontStyle.Bold);

            void Put(string s, Font f, StringAlignment a, float h,
                     float x = L, float w = CW, Brush? b = null)
            {
                if (g == null) return;
                using var sf = new StringFormat
                {
                    Alignment = a,
                    Trimming = StringTrimming.EllipsisCharacter,
                    FormatFlags = StringFormatFlags.NoWrap
                };
                g.DrawString(s, f, b ?? Brushes.Black, new RectangleF(x, y, w, h), sf);
            }

            void Center(string s, Font f, float h) { Put(s, f, StringAlignment.Center, h); y += h; }

            void Pair(string left, string right, Font f, float h = 14)
            {
                Put(left, f, StringAlignment.Near, h);
                Put(right, f, StringAlignment.Far, h);
                y += h;
            }

            void Dash()
            {
                if (g != null)
                {
                    using var pen = new Pen(Color.Black) { DashStyle = DashStyle.Dash };
                    g.DrawLine(pen, L, y + 4, L + CW, y + 4);
                }
                y += 10;
            }

            // ----- header with logo (Resources/ddd.png) -----
            using (var logo = Properties.Resources.ddd)
            {
                if (logo != null)
                {
                    float logoW = LogoHeight * logo.Width / logo.Height;   // keep the proportions
                    if (g != null)
                    {
                        var dest = new Rectangle((int)((ReceiptWidth - logoW) / 2f), (int)y,
                                                 (int)logoW, (int)LogoHeight);
                        using var attrs = new ImageAttributes();
                        if (LogoGrayscale)
                        {
                            attrs.SetColorMatrix(new ColorMatrix(new[]
                            {
                                new[] { 0.30f, 0.30f, 0.30f, 0f, 0f },
                                new[] { 0.59f, 0.59f, 0.59f, 0f, 0f },
                                new[] { 0.11f, 0.11f, 0.11f, 0f, 0f },
                                new[] { 0f,    0f,    0f,    1f, 0f },
                                new[] { 0f,    0f,    0f,    0f, 1f }
                            }));
                        }
                        g.DrawImage(logo, dest, 0, 0, logo.Width, logo.Height, GraphicsUnit.Pixel, attrs);
                    }
                    y += LogoHeight + 6;
                }
            }

            Center(StoreName, fTitle, 26);
            Center(StoreTagline, fSmall, 12);
            Center(StoreAddress, fSmall, 12);
            Center(StoreContact, fSmall, 12);
            Dash();

            // ----- sale info -----
            Pair("Sale #", saleId.ToString(), fBody);
            Pair("Date", date.ToString("dd/MM/yyyy hh:mm tt"), fBody);
            Pair("Cashier", cashier, fBody);
            Dash();

            // ----- items (QTY now shows the unit, for example "2 Box" or "5 pc") -----
            Put("ITEM", fBold, StringAlignment.Near, 14, L, 150);
            Put("QTY", fBold, StringAlignment.Center, 14, 160, 55);
            Put("AMOUNT", fBold, StringAlignment.Far, 14, 215, 90);
            y += 16;

            foreach (var i in sale.Items)
            {
                Put(i.ItemName, fBody, StringAlignment.Near, 14, L, 150);
                Put($"{i.Quantity} {UnitLabel(i.UnitName)}", fBody, StringAlignment.Center, 14, 160, 55);
                Put((i.UnitPrice * i.Quantity).ToString("N2"), fBody, StringAlignment.Far, 14, 215, 90);
                y += 14;

                if (i.Quantity > 1)
                {
                    Put($"  @ {i.UnitPrice:N2} / {UnitLabel(i.UnitName)}", fSmall,
                        StringAlignment.Near, 12, L, CW, Brushes.Gray);
                    y += 12;
                }
            }
            Dash();

            // ----- totals (prices already include VAT) -----
            Pair("Subtotal", subtotal.ToString("N2"), fBody);
            if (exempt)
            {
                Pair("Less: VAT", "-" + vatRemoved.ToString("N2"), fBody);
                Pair(discLabel, "-" + sale.Discount.ToString("N2"), fBody);
            }
            Pair("TOTAL", sale.Total.ToString("N2"), fTotal, 22);
            if (exempt)
                Pair("VAT", "EXEMPT", fSmall, 12);
            else if (sale.VatRate > 0)
                Pair($"VAT ({sale.VatRate:P0})", sale.VatAmount.ToString("N2"), fSmall, 12);
            Pair("Payment Mode", payMethod, fBody);
            if (!string.IsNullOrWhiteSpace(sale.ReferenceNo))
            {
                if (sale.ReferenceNo.Length <= 30)
                {
                    Pair("Reference No.", sale.ReferenceNo, fBody);
                }
                else      // long numbers get their own line
                {
                    Pair("Reference No.", "", fBody);
                    Pair("", sale.ReferenceNo, fSmall, 12);
                }
            }
            Pair("Amount Paid", sale.AmountPaid.ToString("N2"), fBody);
            Pair("Change", sale.ChangeAmount.ToString("N2"), fBody);
            Dash();

            // ----- footer -----
            Center("Thank you for shopping!", fBold, 16);
            Center("Please come again", fSmall, 12);

            return y;
        }
    }
}