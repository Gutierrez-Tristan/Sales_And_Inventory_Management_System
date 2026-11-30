using System.ComponentModel;
using SAIMS.BusinessLogic;
using SAIMS.Model;

namespace SAIMS.UI
{
    // Designer controls needed for the reference number (in the payment panel):
    //   lblReference (Label), txtReference (TextBox)
    public partial class POS : Form
    {
        private readonly ProductController _productController = new();
        private readonly SaleController _saleController = new();
        private readonly BindingList<SaleItemModel> _cart = new();
        private decimal _total = 0;

        // last completed sale (used for the receipt)
        private SaleModel? _lastSale;
        private int _lastSaleId;
        private DateTime _lastDate;

        public POS()
        {
            InitializeComponent();
            SessionHelper.RequireRole(this, "Cashier");

            numQty.Minimum = 1;
            numQty.Maximum = 10000;
            numQty.Value = 1;

            txtSubtotal.ReadOnly = true;
            txtDiscount.ReadOnly = true;     // shows the computed discount amount
            txtVat.ReadOnly = true;
            txtTotal.ReadOnly = true;
            txtPayTotal.ReadOnly = true;
            txtPayChange.ReadOnly = true;
            txtReference.ReadOnly = true;     // filled by the system

            // unit: Piece / Box (needs a ComboBox named cboUnit in the designer)
            cboUnit.DropDownStyle = ComboBoxStyle.DropDownList;

            // discount type: None / Senior Citizen / PWD
            cboDiscount.DropDownStyle = ComboBoxStyle.DropDownList;
            cboDiscount.Items.AddRange(SaleCalculator.DiscountTypes);
            cboDiscount.SelectedIndex = 0;

            // mode of payment: Cash / GCash / Card
            cboPayMethod.DropDownStyle = ComboBoxStyle.DropDownList;
            cboPayMethod.Items.AddRange(PaymentTypes.All);
            cboPayMethod.SelectedIndex = 0;

            pnlPayment.Visible = false;

            SetupGrids();
            LoadProducts();
            RecalcTotals();

            // main screen
            txtSearch.TextChanged += (s, e) => LoadProducts();
            btnAddToCart.Click += (s, e) => AddToCart();
            dgvProducts.CellDoubleClick += (s, e) => { if (e.RowIndex >= 0) AddToCart(); };
            dgvProducts.SelectionChanged += (s, e) => LoadUnits();     // NEW
            btnRemoveItem.Click += btnRemoveItem_Click;
            btnClear.Click += btnClear_Click;
            btnCheckout.Click += btnCheckout_Click;
            cboDiscount.SelectedIndexChanged += (s, e) => RecalcTotals();

            // payment panel
            cboPayMethod.SelectedIndexChanged += (s, e) => ApplyPayMethod();
            txtPayAmount.TextChanged += (s, e) => RecalcChange();
            txtPayAmount.KeyPress += MoneyOnly;
            btnPayConfirm.Click += btnPayConfirm_Click;
            btnPayCancel.Click += (s, e) => ClosePayment();

            LoadUnits();    // NEW: fill the unit box for the first product
        }

        // =============== GRIDS ===============
        private void SetupGrids()
        {
            foreach (var dgv in new[] { dgvProducts, dgvCart })
            {
                dgv.AutoGenerateColumns = false;
                dgv.AllowUserToAddRows = false;
                dgv.ReadOnly = true;
                dgv.MultiSelect = false;
                dgv.RowHeadersVisible = false;
                dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            }

            // Products (stock is in pieces; price is the piece price)
            AddText(dgvProducts, "ItemName", "Product", 200);
            AddText(dgvProducts, "CategoryName", "Category", 110);
            AddText(dgvProducts, "SellingPrice", "Price (pc)", 80, "N2");
            AddText(dgvProducts, "Stock", "In Stock (pcs)", 80);

            // Cart
            AddText(dgvCart, "ItemName", "Item", 180);
            AddText(dgvCart, "UnitName", "Unit", 60);            // NEW
            AddText(dgvCart, "UnitPrice", "Price", 80, "N2");
            AddText(dgvCart, "Quantity", "Qty", 50);
            AddText(dgvCart, "LineTotal", "Amount", 90, "N2");
            dgvCart.DataSource = _cart;
        }

        private static void AddText(DataGridView dgv, string prop, string header,
                                    float weight, string? format = null)
        {
            var col = new DataGridViewTextBoxColumn
            { DataPropertyName = prop, HeaderText = header, FillWeight = weight };
            if (format != null) col.DefaultCellStyle.Format = format;
            dgv.Columns.Add(col);
        }

        private void LoadProducts() =>
            dgvProducts.DataSource = new BindingList<ProductModel>(
                _productController.GetForSale(txtSearch.Text));

        // NEW: show the units (Piece, Box...) of the selected product
        private void LoadUnits()
        {
            if (dgvProducts.CurrentRow?.DataBoundItem is not ProductModel p)
            {
                cboUnit.DataSource = null;
                return;
            }
            cboUnit.DataSource = _productController.GetUnits(p.ProductID);
        }

        // =============== CART ===============
        private void AddToCart()
        {
            if (dgvProducts.CurrentRow?.DataBoundItem is not ProductModel p ||
                cboUnit.SelectedItem is not ProductUnitModel u)
            {
                MessageBox.Show("Select a product first.", "POS");
                return;
            }

            int qty = (int)numQty.Value;
            int piecesNeeded = qty * u.PiecesPerUnit;

            // Stock is in pieces. Count every unit of this product already in the cart.
            int piecesInCart = _cart.Where(c => c.ProductID == p.ProductID).Sum(c => c.PiecesSold);

            if (piecesInCart + piecesNeeded > p.Stock)
            {
                MessageBox.Show($"Only {p.Stock} pcs in stock ({piecesInCart} pcs already in the cart).",
                                "Not enough stock", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var line = _cart.FirstOrDefault(c => c.ProductID == p.ProductID && c.UnitName == u.UnitName);

            if (line == null)
            {
                _cart.Add(new SaleItemModel
                {
                    ProductID = p.ProductID,
                    ItemName = p.ItemName,
                    UnitName = u.UnitName,
                    PiecesPerUnit = u.PiecesPerUnit,
                    UnitPrice = u.Price,
                    Quantity = qty
                });
            }
            else
            {
                line.Quantity += qty;
                _cart.ResetBindings();      // refresh Qty and Amount in the grid
            }

            numQty.Value = 1;
            RecalcTotals();
        }

        private void btnRemoveItem_Click(object? sender, EventArgs e)
        {
            if (dgvCart.CurrentRow?.DataBoundItem is not SaleItemModel item)
            {
                MessageBox.Show("Select an item in the cart first.", "POS");
                return;
            }
            _cart.Remove(item);
            RecalcTotals();
        }

        private void btnClear_Click(object? sender, EventArgs e)
        {
            if (_cart.Count == 0) return;
            var ask = MessageBox.Show("Clear the whole cart?", "Confirm",
                                      MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (ask == DialogResult.Yes) ResetSale();
        }

        // =============== TOTALS ===============
        private string SelectedDiscountType => cboDiscount.SelectedItem?.ToString() ?? "None";
        private string SelectedPayMethod => cboPayMethod.SelectedItem?.ToString() ?? "Cash";

        // Prices already include VAT (see SaleCalculator)
        private void RecalcTotals()
        {
            decimal subtotal = _cart.Sum(c => c.LineTotal);
            var t = SaleCalculator.Compute(subtotal, SelectedDiscountType);

            _total = t.Total;
            txtSubtotal.Text = t.Subtotal.ToString("N2");
            txtDiscount.Text = (t.VatRemoved + t.Discount).ToString("N2");   // everything taken off the subtotal
            txtVat.Text = t.Vat.ToString("N2");                              // VAT that is inside the total
            txtTotal.Text = _total.ToString("N2");
        }

        private void RecalcChange()
        {
            decimal paid = ParseMoney(txtPayAmount.Text);
            txtPayChange.Text = paid >= _total ? (paid - _total).ToString("N2") : "0.00";
        }

        private static decimal ParseMoney(string text) =>
            decimal.TryParse(text.Trim(), out var v) ? v : 0;

        // =============== PAYMENT PANEL ===============
        // Cash: the cashier types the amount received. No reference number.
        // GCash / Card: the exact total is paid, and the system fills in a reference number.
        // (It is NOT the real GCash / card reference, because the system is not connected to them.
        //  A real store would type the number from the customer's receipt or terminal slip.)
        private void ApplyPayMethod()
        {
            bool cash = PaymentTypes.IsCash(SelectedPayMethod);
            txtPayAmount.Enabled = cash;

            lblReference.Visible = !cash;
            txtReference.Visible = !cash;
            txtReference.Text = cash ? "" : GenerateReference();

            if (cash)
            {
                txtPayAmount.Clear();
                txtPayAmount.Focus();
            }
            else
            {
                txtPayAmount.Text = _total.ToString("0.00");
            }
            RecalcChange();
        }

        // Example: GC261201034512487 (GCash) or CD261201034512487 (Card)
        private string GenerateReference()
        {
            string prefix = SelectedPayMethod.Equals("GCash", StringComparison.OrdinalIgnoreCase) ? "GC" : "CD";
            string reference;
            do
            {
                reference = $"{prefix}{DateTime.Now:yyMMddHHmmss}{Random.Shared.Next(100, 1000)}";
            }
            while (SaleReferenceStore.Exists(SelectedPayMethod, reference));
            return reference;
        }

        private void btnCheckout_Click(object? sender, EventArgs e)
        {
            if (_cart.Count == 0)
            {
                MessageBox.Show("The cart is empty.", "POS");
                return;
            }
            if (UserSession.Current == null)
            {
                MessageBox.Show("No cashier is logged in.", "POS");
                return;
            }

            txtPayTotal.Text = _total.ToString("N2");
            txtPayChange.Text = "0.00";

            pnlPayment.Visible = true;
            pnlPayment.BringToFront();
            SetBusy(true);

            cboPayMethod.SelectedIndex = 0;     // every sale starts on Cash
            ApplyPayMethod();
        }

        private void ClosePayment()
        {
            pnlPayment.Visible = false;
            SetBusy(false);
        }

        private void btnPayConfirm_Click(object? sender, EventArgs e)
        {
            string? reference = PaymentTypes.IsCash(SelectedPayMethod) ? null : txtReference.Text;

            var sale = new SaleModel
            {
                CashierID = (int)(UserSession.Current?.Id ?? 0),
                DiscountType = SelectedDiscountType,   // the controller works out the discount and VAT
                PaymentMethod = SelectedPayMethod,
                ReferenceNo = reference,
                AmountPaid = ParseMoney(txtPayAmount.Text),
                Items = _cart.ToList()
            };

            string? error = _saleController.Checkout(sale, out int saleId);
            if (error != null)
            {
                MessageBox.Show(error, "Cannot checkout", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;      // stay on the payment panel
            }

            // Keep the sale for the receipt BEFORE the cart is cleared
            _lastSale = sale;
            _lastSaleId = saleId;
            _lastDate = DateTime.Now;

            // Get the screen ready for the next customer
            pnlPayment.Visible = false;
            SetBusy(false);
            ResetSale();
            LoadProducts();                 // show the updated stock

            ReceiptPrinter.ShowPreview(this, _lastSale!, _lastSaleId, _lastDate,
                                       UserSession.Current?.Username ?? "");   // the receipt opens in Print Preview
            txtSearch.Focus();
        }

        // =============== HELPERS ===============
        private void ResetSale()
        {
            _cart.Clear();
            cboDiscount.SelectedIndex = 0;
            numQty.Value = 1;
            txtReference.Clear();
            RecalcTotals();
        }

        // Lock the main screen while the payment popup is open
        private void SetBusy(bool busy)
        {
            txtSearch.Enabled = !busy;
            dgvProducts.Enabled = !busy;
            dgvCart.Enabled = !busy;
            numQty.Enabled = !busy;
            cboUnit.Enabled = !busy;          // NEW
            btnAddToCart.Enabled = !busy;
            btnRemoveItem.Enabled = !busy;
            btnClear.Enabled = !busy;
            btnCheckout.Enabled = !busy;
            cboDiscount.Enabled = !busy;
        }

        private void MoneyOnly(object? sender, KeyPressEventArgs e)
        {
            bool ok = char.IsControl(e.KeyChar) || char.IsDigit(e.KeyChar) ||
                      (e.KeyChar == '.' && sender is TextBox tb && !tb.Text.Contains('.'));
            if (!ok) e.Handled = true;
        }

        // =============== NAVIGATION ===============
        private void btnDashboard_Click(object sender, EventArgs e)
        {
            CashierDashboard frmCashierDashboard = new CashierDashboard();
            frmCashierDashboard.Show();
            this.Hide();
        }
        private void btnTransaction_Click(object sender, EventArgs e)
        {
            Transaction frmTransaction = new Transaction();
            frmTransaction.Show();
            this.Hide();
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            SessionHelper.Logout(this);
        }
    }
}