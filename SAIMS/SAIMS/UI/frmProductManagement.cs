using System.ComponentModel;
using SAIMS.BusinessLogic;
using SAIMS.Model;

namespace SAIMS.UI
{
    public partial class frmProductManagement : Form
    {
        private readonly SupplierController _supplierController = new();
        private readonly ProductController _productController = new();

        private List<ProductModel> _all = new();   // every product, before search / filters
        private ProductModel? _editing;            // product being edited (null = adding a new one)
        private ProductModel? _restocking;         // product being restocked
        private bool _loading = false;             // stops filters from reloading while we fill them
        private bool _calc = false;                // stops cost / markup / price from calling each other forever
        public frmProductManagement()
        {
            InitializeComponent();
            SessionHelper.RequireRole(this, "Admin");

            // Filled by the program, not typed
            txtMargin.ReadOnly = true;
            txtRsProduct.ReadOnly = true;
            txtRsStock.ReadOnly = true;
            txtRsReorder.ReadOnly = true;

            cboSupplier.DropDownStyle = ComboBoxStyle.DropDownList;
            cboCategory.DropDownStyle = ComboBoxStyle.DropDownList;
            cboAllCategories.DropDownStyle = ComboBoxStyle.DropDownList;
            cboUnit.DropDownStyle = ComboBoxStyle.DropDownList;
            cboUnit.Items.Clear();
            cboUnit.Items.AddRange(new object[] { "None", "Box", "Pack", "Kg" });
            dtpRsDate.Format = DateTimePickerFormat.Short;

            SetupGrid();

            // Popup panels: centered, hidden until needed
            CenterPanels();
            pnlAddProduct.Visible = false;
            pnlRestock.Visible = false;
            Resize += (s, e) => CenterPanels();

            LoadCategoryFilter();
            LoadProducts();

            // toolbar
            txtSearch.TextChanged += (s, e) => { if (!_loading) ApplyFilters(); };
            cboAllCategories.SelectedIndexChanged += (s, e) => { if (!_loading) ApplyFilters(); };
            chkLowStockOnly.CheckedChanged += (s, e) => ApplyFilters();
            btnAddProduct.Click += (s, e) => OpenAddPanel(null);
            btnEdit.Click += (s, e) => { var p = SelectedProduct(); if (p != null) OpenAddPanel(p); };
            BtnRestock.Click += (s, e) => { var p = SelectedProduct(); if (p != null) OpenRestockPanel(p); };
            btnDelete.Click += btnDelete_Click;
            dgvMain.CellDoubleClick += (s, e) =>
            {
                if (e.RowIndex < 0) return;
                var p = SelectedProduct();
                if (p != null) OpenAddPanel(p);
            };
            dgvMain.CellFormatting += dgvMain_CellFormatting;

            // Add / Edit panel
            btnSaveProduct.Click += btnSaveProduct_Click;
            btnCancelAddProduct.Click += (s, e) => HidePanels();
            txtCostPrice.TextChanged += (s, e) => PriceChanged(txtCostPrice);
            txtMarkup.TextChanged += (s, e) => PriceChanged(txtMarkup);
            txtSellingPrice.TextChanged += (s, e) => PriceChanged(txtSellingPrice);
            txtCostPrice.KeyPress += MoneyOnly;
            txtMarkup.KeyPress += MoneyOnly;
            txtSellingPrice.KeyPress += MoneyOnly;
            txtOpeningStock.KeyPress += DigitsOnly;
            txtReorderLevel.KeyPress += DigitsOnly;
            cboUnit.SelectedIndexChanged += (s, e) => UnitChanged();
            txtUnitPieces.KeyPress += DigitsOnly;
            txtUnitPrice.KeyPress += MoneyOnly;

            // Restock panel
            btnConfirmRestock.Click += btnConfirmRestock_Click;
            btnCancelRestock.Click += (s, e) => HidePanels();
            txtRsQty.TextChanged += (s, e) => UpdateAfterStock();
            txtRsQty.KeyPress += DigitsOnly;
            txtRsCost.KeyPress += MoneyOnly;
        }

        // Used by the dashboard's RESTOCK button: opens this screen already showing
        // only the products that need restocking (the "Low Stock Only" box is ticked).
        // ": this()" runs the normal constructor above first, so everything is set up.
        public frmProductManagement(bool lowStockOnly) : this()
        {
            chkLowStockOnly.Checked = lowStockOnly;     // its CheckedChanged handler reloads the grid
        }

        // =============== PANEL POSITION ===============
        private void CenterPanels()
        {
            CenterInParent(pnlAddProduct);
            CenterInParent(pnlRestock);
        }

        private void CenterInParent(Control panel)
        {
            var host = panel.Parent ?? this;
            panel.Left = (host.ClientSize.Width - panel.Width) / 2;
            panel.Top = (host.ClientSize.Height - panel.Height) / 2;
        }

        // =============== GRID ===============
        private void SetupGrid()
        {
            dgvMain.AutoGenerateColumns = false;
            dgvMain.AllowUserToAddRows = false;
            dgvMain.ReadOnly = true;
            dgvMain.MultiSelect = false;
            dgvMain.RowHeadersVisible = false;
            dgvMain.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvMain.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            AddText("ItemName", "Product", 150);
            AddText("CategoryName", "Category", 90);
            AddText("SupplierName", "Supplier", 110);
            AddText("CostPrice", "Cost", 60, "N2");
            AddText("SellingPrice", "Price (VAT incl.)", 80, "N2");
            AddText("Stock", "Stock", 50);
            AddText("ReorderLevel", "Reorder", 55);
            AddText("StockStatus", "Status", 70);
        }

        private void AddText(string prop, string header, float weight, string? format = null)
        {
            var col = new DataGridViewTextBoxColumn
            { DataPropertyName = prop, HeaderText = header, FillWeight = weight };
            if (format != null) col.DefaultCellStyle.Format = format;
            dgvMain.Columns.Add(col);
        }

        // Colour the Status cell (Low / Out of stock)
        private void dgvMain_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0) return;
            if (dgvMain.Columns[e.ColumnIndex].DataPropertyName != "StockStatus") return;

            string text = e.Value?.ToString() ?? "";
            if (text == "Low") e.CellStyle.ForeColor = Color.DarkOrange;
            else if (text == "Out of stock") e.CellStyle.ForeColor = Color.Red;
        }

        // =============== LOAD / FILTER ===============
        private void LoadCategoryFilter()
        {
            _loading = true;
            var items = new List<LookupItem> { new() { Id = 0, Name = "All Categories" } };
            items.AddRange(_productController.GetCategories());
            cboAllCategories.DisplayMember = "Name";
            cboAllCategories.ValueMember = "Id";
            cboAllCategories.DataSource = items;
            cboAllCategories.SelectedIndex = 0;
            _loading = false;
        }

        private void LoadProducts()
        {
            _all = _productController.GetAll(null);
            ApplyFilters();
        }

        // Search + category + "low stock only", all done on the loaded list
        private void ApplyFilters()
        {
            string q = txtSearch.Text.Trim();
            IEnumerable<ProductModel> rows = _all;

            if (q.Length > 0)
                rows = rows.Where(p => Has(p.ItemName, q) || Has(p.CategoryName, q) || Has(p.SupplierName, q));
            if (cboAllCategories.SelectedItem is LookupItem c && c.Id > 0)
                rows = rows.Where(p => p.CategoryID == c.Id);
            if (chkLowStockOnly.Checked)
                rows = rows.Where(p => p.Stock <= p.ReorderLevel);

            dgvMain.DataSource = new BindingList<ProductModel>(rows.ToList());
            UpdateSummary();
        }

        private static bool Has(string text, string q) =>
            text.Contains(q, StringComparison.OrdinalIgnoreCase);

        private void UpdateSummary()
        {
            lblProducts.Text = _all.Count.ToString();
            lblLowStock.Text = _all.Count(p => p.Stock <= p.ReorderLevel).ToString();
            lblInventoryLevel.Text = "₱ " + _all.Sum(p => p.Stock * p.CostPrice).ToString("N2");
        }

        private ProductModel? SelectedProduct()
        {
            if (dgvMain.CurrentRow?.DataBoundItem is ProductModel p) return p;
            MessageBox.Show("Select a product first.", "Product Management");
            return null;
        }

        // =============== ADD / EDIT PRODUCT ===============
        private void OpenAddPanel(ProductModel? p)
        {
            _editing = p;
            bool edit = p != null;

            // suppliers (active ones, plus the product's own supplier when editing)
            var suppliers = _supplierController.GetAll("")
                .Where(s => s.IsActive || (p != null && s.SupplierID == p.SupplierID))
                .ToList();
            cboSupplier.DisplayMember = "Name";
            cboSupplier.ValueMember = "SupplierID";
            cboSupplier.DataSource = suppliers;

            cboCategory.DisplayMember = "Name";
            cboCategory.ValueMember = "Id";
            cboCategory.DataSource = _productController.GetCategories();

            lblAddTitle.Text = edit ? "EDIT PRODUCT" : "ADD PRODUCT";
            btnSaveProduct.Text = edit ? "Save Changes" : "Save Product";
            label14.Text = edit ? "Current Stock (use Restock)" : "Opening Stock";
            txtOpeningStock.Enabled = !edit;

            _calc = true;      // fill the boxes without triggering the price calculation
            txtProductName.Text = p?.ItemName ?? "";
            if (p == null)
            {
                cboSupplier.SelectedIndex = -1;
                cboCategory.SelectedIndex = -1;
            }
            else
            {
                cboSupplier.SelectedValue = p.SupplierID;
                if (p.CategoryID.HasValue) cboCategory.SelectedValue = p.CategoryID.Value;
                else cboCategory.SelectedIndex = -1;
            }
            txtCostPrice.Text = p == null ? "" : p.CostPrice.ToString("0.00");
            txtSellingPrice.Text = p == null ? "" : p.SellingPrice.ToString("0.00");
            txtMarkup.Text = p != null && p.CostPrice > 0
                ? ((p.SellingPrice - p.CostPrice) / p.CostPrice * 100).ToString("0.##") : "";
            txtOpeningStock.Text = p == null ? "0" : p.Stock.ToString();
            txtReorderLevel.Text = p == null ? "0" : p.ReorderLevel.ToString();
            _calc = false;
            UpdateMargin();

            // Box / Pack / Kg
            var unit = p == null ? null : ProductUnitStore.Get(p.ProductID);
            cboUnit.SelectedItem = unit?.Name ?? "None";
            txtUnitPieces.Text = unit?.Pieces.ToString() ?? "";
            txtUnitPrice.Text = unit?.Price.ToString("0.00") ?? "";
            UnitChanged();

            pnlRestock.Visible = false;
            CenterPanels();
            pnlAddProduct.Visible = true;
            pnlAddProduct.BringToFront();
            SetBusy(true);
            txtProductName.Focus();
        }

        // Pieces and price are only needed when a unit is chosen
        private void UnitChanged()
        {
            bool hasUnit = cboUnit.SelectedIndex > 0;
            txtUnitPieces.Enabled = hasUnit;
            txtUnitPrice.Enabled = hasUnit;
            if (!hasUnit)
            {
                txtUnitPieces.Clear();
                txtUnitPrice.Clear();
            }
        }

        // Cost, markup % and selling price follow each other
        private void PriceChanged(Control source)
        {
            if (_calc) return;
            _calc = true;

            decimal cost = ParseMoney(txtCostPrice.Text);
            if (source == txtSellingPrice)
            {
                decimal sell = ParseMoney(txtSellingPrice.Text);
                txtMarkup.Text = cost > 0 && sell > 0 ? ((sell - cost) / cost * 100).ToString("0.##") : "";
            }
            else if (txtMarkup.Text.Trim() != "")          // cost or markup changed
            {
                decimal markup = ParseMoney(txtMarkup.Text);
                txtSellingPrice.Text = Math.Round(cost * (1 + markup / 100), 2,
                                                  MidpointRounding.AwayFromZero).ToString("0.00");
            }
            else                                           // cost changed, no markup yet
            {
                decimal sell = ParseMoney(txtSellingPrice.Text);
                if (cost > 0 && sell > 0)
                    txtMarkup.Text = ((sell - cost) / cost * 100).ToString("0.##");
            }

            _calc = false;
            UpdateMargin();
        }

        private void UpdateMargin()
        {
            decimal cost = ParseMoney(txtCostPrice.Text);
            decimal sell = ParseMoney(txtSellingPrice.Text);
            decimal margin = sell - cost;
            decimal pct = sell > 0 ? margin / sell * 100 : 0;
            txtMargin.Text = $"{margin:N2} ({pct:0.#}%)";
        }

        private void btnSaveProduct_Click(object? sender, EventArgs e)
        {
            if (cboSupplier.SelectedValue is not int supplierId)
            {
                MessageBox.Show("Select a supplier.", "Cannot save", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (cboCategory.SelectedValue is not int categoryId)
            {
                MessageBox.Show("Select a category.", "Cannot save", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int opening = 0;
            if (!int.TryParse(txtReorderLevel.Text.Trim(), out int reorder) ||
                (_editing == null && !int.TryParse(txtOpeningStock.Text.Trim(), out opening)))
            {
                MessageBox.Show("Opening stock and reorder level must be whole numbers.",
                                "Cannot save", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string unitName = cboUnit.SelectedItem?.ToString() ?? "None";
            int.TryParse(txtUnitPieces.Text.Trim(), out int pieces);
            decimal unitPrice = ParseMoney(txtUnitPrice.Text);
            if (unitName != "None" && (pieces < 2 || unitPrice <= 0))
            {
                MessageBox.Show("Enter at least 2 pieces per unit and a unit price.",
                                "Cannot save", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            decimal cost = ParseMoney(txtCostPrice.Text);
            decimal sell = ParseMoney(txtSellingPrice.Text);
            if (sell > 0 && sell < cost)
            {
                var ask = MessageBox.Show("The selling price is below the cost price. Save anyway?",
                                          "Check the price", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (ask != DialogResult.Yes) return;
            }

            var product = new ProductModel
            {
                ProductID = _editing?.ProductID ?? 0,
                ItemName = txtProductName.Text,
                SupplierID = supplierId,
                CategoryID = categoryId,
                CostPrice = cost,
                SellingPrice = sell,
                ReorderLevel = reorder
            };

            bool adding = _editing == null;
            string? error = adding ? _productController.Add(product, opening)
                                   : _productController.Update(product);
            if (error != null)
            {
                MessageBox.Show(error, "Cannot save", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                // A new product has no ID yet, so look it up
                int id = _editing?.ProductID ?? _productController.GetAll(null)
                    .Where(x => x.SupplierID == supplierId &&
                                x.ItemName.Trim().Equals(product.ItemName.Trim(), StringComparison.OrdinalIgnoreCase))
                    .Max(x => x.ProductID);
                ProductUnitStore.Save(id, unitName, pieces, unitPrice);
                MessageBox.Show(adding ? "Product added." : "Product updated.", "Success");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Product saved, but the unit was not: " + ex.Message,
                                "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

            HidePanels();
            LoadProducts();
        }

        // =============== RESTOCK ===============
        private void OpenRestockPanel(ProductModel p)
        {
            _restocking = p;
            txtRsProduct.Text = p.ItemName;
            txtRsStock.Text = p.Stock.ToString();
            txtRsReorder.Text = p.ReorderLevel.ToString();
            txtRsQty.Clear();
            txtRsCost.Text = p.CostPrice.ToString("0.00");
            // Date received: today at the latest, and no more than MaxBackdateDays back
            dtpRsDate.MinDate = DateTimePicker.MinimumDateTime;    // reset first so the new limits never clash
            dtpRsDate.MaxDate = DateTime.Today;
            dtpRsDate.MinDate = DateTime.Today.AddDays(-ProductController.MaxBackdateDays);
            dtpRsDate.Value = DateTime.Today;
            UpdateAfterStock();

            pnlAddProduct.Visible = false;
            CenterPanels();
            pnlRestock.Visible = true;
            pnlRestock.BringToFront();
            SetBusy(true);
            txtRsQty.Focus();
        }

        private void UpdateAfterStock()
        {
            int.TryParse(txtRsQty.Text.Trim(), out int qty);
            lblRsAfter.Text = $"Stock after restock: {(_restocking?.Stock ?? 0) + qty}";
        }

        private void btnConfirmRestock_Click(object? sender, EventArgs e)
        {
            if (_restocking == null) return;

            if (!int.TryParse(txtRsQty.Text.Trim(), out int qty))
            {
                MessageBox.Show("Quantity received must be a whole number.",
                                "Cannot restock", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string? error = _productController.Restock(_restocking.ProductID, qty,
                                                       ParseMoney(txtRsCost.Text), dtpRsDate.Value.Date);
            if (error != null)
            {
                MessageBox.Show(error, "Cannot restock", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            MessageBox.Show($"Restocked {qty} piece(s) of {_restocking.ItemName}.", "Success");
            HidePanels();
            LoadProducts();
        }

        // =============== DELETE ===============
        private void btnDelete_Click(object? sender, EventArgs e)
        {
            var p = SelectedProduct();
            if (p == null) return;

            var ask = MessageBox.Show($"Delete \"{p.ItemName}\"? This cannot be undone.",
                                      "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (ask != DialogResult.Yes) return;

            string? error = _productController.Delete(p.ProductID);
            if (error != null)
            {
                MessageBox.Show(error, "Cannot delete", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            LoadProducts();
        }

        // =============== HELPERS ===============
        private void HidePanels()
        {
            pnlAddProduct.Visible = false;
            pnlRestock.Visible = false;
            _editing = null;
            _restocking = null;
            SetBusy(false);
        }

        // Lock the screen behind a popup panel
        private void SetBusy(bool busy)
        {
            txtSearch.Enabled = !busy;
            cboAllCategories.Enabled = !busy;
            chkLowStockOnly.Enabled = !busy;
            btnAddProduct.Enabled = !busy;
            btnEdit.Enabled = !busy;
            BtnRestock.Enabled = !busy;
            btnDelete.Enabled = !busy;
            dgvMain.Enabled = !busy;
        }

        private static decimal ParseMoney(string text) =>
            decimal.TryParse(text.Trim(), out var v) ? v : 0;

        private void DigitsOnly(object? sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
                e.Handled = true;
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
            frmAdminDashboard adminDashboard = new frmAdminDashboard();
            adminDashboard.Show();
            this.Hide();
        }

        private void btnSuppliers_Click(object sender, EventArgs e)
        {
            frmSuppliers suppliers = new frmSuppliers();
            suppliers.Show();
            this.Hide();
        }

        private void btnCategories_Click(object sender, EventArgs e)
        {
            frmCategories categories = new frmCategories();
            categories.Show();
            this.Hide();
        }

        private void btnTransactions_Click(object sender, EventArgs e)
        {
            frmAdminTransactions transactions = new frmAdminTransactions();
            transactions.Show();
            this.Hide();
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            SessionHelper.Logout(this);
        }

        // Empty handlers kept because the Designer still points to them
        private void txtSearch_TextChanged_1(object sender, EventArgs e) { }
        private void textBox3_TextChanged(object sender, EventArgs e) { }
        private void textBox8_TextChanged(object sender, EventArgs e) { }
        private void label17_Click(object sender, EventArgs e) { }
        private void panel8_Paint(object sender, PaintEventArgs e) { }

        private void btnTransactions_Click_1(object sender, EventArgs e)
        {
            frmAdminTransactions adminTransactions = new frmAdminTransactions();
            adminTransactions.Show();
            this.Hide();
        }
    }
}