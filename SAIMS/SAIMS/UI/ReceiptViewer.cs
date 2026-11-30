using System.Drawing.Printing;

namespace SAIMS.UI
{
    /// <summary>
    /// Shows a receipt inside a normal dialog (white receipt card, Print + Close buttons)
    /// instead of the built-in PrintPreviewDialog.
    /// It renders the SAME PrintDocument that ReceiptPrinter already builds,
    /// so the receipt design stays exactly the same on screen and on paper.
    /// </summary>
    public class ReceiptViewer : Form
    {
        private readonly PrintDocument _doc;
        private readonly PreviewPageInfo[] _pages;

        private readonly Panel pnlReceipt = new();
        private readonly Panel pnlButtons = new();
        private readonly Button btnPrint = new();
        private readonly Button btnClose = new();
        private readonly List<PictureBox> _pageBoxes = new();

        private const int PageGap = 12;   // space above/below/between pages

        public ReceiptViewer(PrintDocument doc, string title = "Sales Receipt")
        {
            _doc = doc;
            _pages = RenderPages(doc);

            // ---------- form ----------
            Text = title;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            StartPosition = FormStartPosition.CenterParent;
            MaximizeBox = false;
            MinimizeBox = false;
            ShowInTaskbar = false;
            BackColor = Color.FromArgb(240, 240, 240);
            Padding = new Padding(10, 10, 10, 0);
            Font = new Font("Segoe UI", 9F);

            // ---------- scrollable white receipt area ----------
            pnlReceipt.Dock = DockStyle.Fill;
            pnlReceipt.BackColor = Color.White;
            pnlReceipt.BorderStyle = BorderStyle.FixedSingle;
            pnlReceipt.AutoScroll = true;
            pnlReceipt.Resize += (s, e) => CenterPages();
            pnlReceipt.MouseEnter += (s, e) => pnlReceipt.Focus();   // mouse-wheel scrolling

            // ---------- bottom buttons ----------
            pnlButtons.Dock = DockStyle.Bottom;
            pnlButtons.Height = 56;

            StyleButton(btnPrint, "Print", Color.FromArgb(0, 110, 20));
            StyleButton(btnClose, "Close", Color.FromArgb(200, 35, 35));
            btnClose.DialogResult = DialogResult.Cancel;
            btnPrint.Click += btnPrint_Click;

            pnlButtons.Controls.Add(btnPrint);
            pnlButtons.Controls.Add(btnClose);
            pnlButtons.Resize += (s, e) => PlaceButtons();

            // Fill first, Bottom last (WinForms docks in reverse order)
            Controls.Add(pnlReceipt);
            Controls.Add(pnlButtons);
            CancelButton = btnClose;   // Esc closes

            BuildPages();
            SizeToReceipt();
        }

        // =============== RENDER THE RECEIPT ===============
        // Runs the PrintDocument through a preview controller (nothing is printed),
        // which gives back one image per page drawn by ReceiptPrinter's PrintPage code.
        private static PreviewPageInfo[] RenderPages(PrintDocument doc)
        {
            var previous = doc.PrintController;
            var preview = new PreviewPrintController { UseAntiAlias = true };
            doc.PrintController = preview;
            try { doc.Print(); }
            finally { doc.PrintController = previous; }
            return preview.GetPreviewPageInfo();
        }

        private void BuildPages()
        {
            foreach (var page in _pages)
            {
                // PhysicalSize is in 1/100 inch -> convert to screen pixels
                var size = new Size(
                    (int)Math.Round(page.PhysicalSize.Width * DeviceDpi / 100.0),
                    (int)Math.Round(page.PhysicalSize.Height * DeviceDpi / 100.0));

                var pic = new PictureBox
                {
                    Image = page.Image,
                    Size = size,
                    SizeMode = PictureBoxSizeMode.StretchImage,
                    BackColor = Color.White
                };
                pic.MouseEnter += (s, e) => pnlReceipt.Focus();
                _pageBoxes.Add(pic);
                pnlReceipt.Controls.Add(pic);
            }
            CenterPages();
        }

        private void CenterPages()
        {
            int top = PageGap - pnlReceipt.VerticalScroll.Value;
            foreach (var pic in _pageBoxes)
            {
                pic.Left = Math.Max(0, (pnlReceipt.ClientSize.Width - pic.Width) / 2);
                pic.Top = top;
                top += pic.Height + PageGap;
            }
        }

        private void SizeToReceipt()
        {
            int pageWidth = _pageBoxes.Count > 0 ? _pageBoxes.Max(p => p.Width) : 400;
            int pagesHeight = _pageBoxes.Sum(p => p.Height + PageGap) + PageGap;

            int width = pageWidth + SystemInformation.VerticalScrollBarWidth + 40
                        + Padding.Horizontal;
            int height = pagesHeight + pnlButtons.Height + Padding.Vertical + 4;

            var screen = Screen.FromPoint(Cursor.Position).WorkingArea;
            int maxHeight = (int)(screen.Height * 0.9) - (Height - ClientSize.Height);

            ClientSize = new Size(Math.Max(width, 360), Math.Min(height, maxHeight));
            PlaceButtons();
            CenterPages();
        }

        // =============== BUTTONS ===============
        private static void StyleButton(Button btn, string text, Color color)
        {
            btn.Text = text;
            btn.Size = new Size(105, 34);
            btn.BackColor = color;
            btn.ForeColor = Color.White;
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.Cursor = Cursors.Hand;
            btn.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        }

        private void PlaceButtons()
        {
            int y = (pnlButtons.Height - btnClose.Height) / 2;
            btnClose.Location = new Point(pnlButtons.ClientSize.Width - btnClose.Width, y);
            btnPrint.Location = new Point(btnClose.Left - btnPrint.Width - 4, y);
        }

        private void btnPrint_Click(object? sender, EventArgs e)
        {
            using var dlg = new PrintDialog { Document = _doc, UseEXDialog = true };
            if (dlg.ShowDialog(this) != DialogResult.OK) return;

            try
            {
                _doc.PrintController = new StandardPrintController(); // no "Printing..." popup
                _doc.Print();
                MessageBox.Show("Receipt sent to the printer.", "Print",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not print the receipt.\n\n" + ex.Message, "Print",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            foreach (var page in _pages) page.Image?.Dispose();
            base.OnFormClosed(e);
        }
    }
}
