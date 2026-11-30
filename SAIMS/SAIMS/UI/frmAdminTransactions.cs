using System.ComponentModel;
using SAIMS.BusinessLogic;
using SAIMS.Model;

namespace SAIMS.UI
{
    public partial class frmAdminTransactions : Form
    {
        private readonly SaleController _controller = new();
        private bool _loading = false;      // stops the filters from reloading while we fill them

        public frmAdminTransactions()
        {
            InitializeComponent();
            SessionHelper.RequireRole(this, "Admin");

            SetupGrid();
            LoadCashiers();
            LoadTransactions();

            dtpFrom.ValueChanged += (s, e) => LoadTransactions();
            dtpTo.ValueChanged += (s, e) => LoadTransactions();
            cboCashier.SelectedIndexChanged += (s, e) => LoadTransactions();
            txtSearch.TextChanged += (s, e) => LoadTransactions();
            btnViewReceipt.Click += (s, e) => ViewReceipt();
            dgvTransactions.CellDoubleClick += (s, e) => { if (e.RowIndex >= 0) ViewReceipt(); };
        }

        // =============== GRID ===============
        private void SetupGrid()
        {
            dgvTransactions.AutoGenerateColumns = false;
            dgvTransactions.AllowUserToAddRows = false;
            dgvTransactions.ReadOnly = true;
            dgvTransactions.MultiSelect = false;
            dgvTransactions.RowHeadersVisible = false;
            dgvTransactions.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvTransactions.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            AddText("SaleID", "Sale #", 55);
            AddText("SaleDate", "Date", 120, "dd/MM/yyyy hh:mm tt");
            AddText("CashierName", "Cashier", 85);
            AddText("ItemCount", "Items", 45);
            AddText("Subtotal", "Subtotal", 75, "N2");
            AddText("Discount", "Discount", 70, "N2");
            AddText("VatAmount", "VAT incl.", 65, "N2");
            AddText("Total", "Total", 80, "N2");
            AddText("PaymentMethod", "Payment", 70);
            AddText("AmountPaid", "Paid", 75, "N2");
            AddText("ChangeAmount", "Change", 70, "N2");
        }

        private void AddText(string prop, string header, float weight, string? format = null)
        {
            var col = new DataGridViewTextBoxColumn
            { DataPropertyName = prop, HeaderText = header, FillWeight = weight };
            if (format != null) col.DefaultCellStyle.Format = format;
            dgvTransactions.Columns.Add(col);
        }

        // =============== LOAD ===============
        // The cashier list is built from the people who have actually made sales
        private void LoadCashiers()
        {
            _loading = true;
            var items = new List<LookupItem> { new() { Id = 0, Name = "All cashiers" } };
            items.AddRange(_controller.GetTransactions()
                .GroupBy(t => t.CashierID)
                .Select(g => new LookupItem { Id = g.Key, Name = g.First().CashierName })
                .OrderBy(i => i.Name));

            cboCashier.DisplayMember = "Name";
            cboCashier.ValueMember = "Id";
            cboCashier.DataSource = items;
            cboCashier.SelectedIndex = 0;
            _loading = false;
        }

        private void LoadTransactions()
        {
            if (_loading) return;

            int? cashierId = (cboCashier.SelectedItem is LookupItem c && c.Id > 0) ? c.Id : null;
            DateTime? from = dtpFrom.Checked ? dtpFrom.Value.Date : null;   // unticked = no limit
            DateTime? to = dtpTo.Checked ? dtpTo.Value.Date : null;

            var list = _controller.GetTransactions(txtSearch.Text, cashierId, from, to);
            dgvTransactions.DataSource = new BindingList<SaleSummaryModel>(list);

            lblCount.Text = list.Count.ToString();
            lblSales.Text = "₱ " + list.Sum(t => t.Total).ToString("N2");
            lblVat.Text = "₱ " + list.Sum(t => t.VatAmount).ToString("N2");
        }

        // =============== RECEIPT ===============
        private void ViewReceipt()
        {
            if (dgvTransactions.CurrentRow?.DataBoundItem is not SaleSummaryModel row)
            {
                MessageBox.Show("Select a transaction first.", "Transactions");
                return;
            }

            SaleModel? sale = _controller.GetSale(row.SaleID);
            if (sale == null)
            {
                MessageBox.Show("This sale could not be found.", "Transactions");
                return;
            }

            ReceiptPrinter.ShowPreview(this, sale, row.SaleID, row.SaleDate, row.CashierName);
        }

        // =============== NAVIGATION ==============
        private void btnDashboard_Click_1(object sender, EventArgs e)
        {
            frmAdminDashboard dashboard = new frmAdminDashboard();
            dashboard.Show();
            this.Hide();
        }

        private void btnSuppliers_Click_1(object sender, EventArgs e)
        {
            frmSuppliers suppliers = new frmSuppliers();
            suppliers.Show();
            this.Hide();
        }

        private void btnCategories_Click_1(object sender, EventArgs e)
        {
            frmCategories categories = new frmCategories();
            categories.Show();
            this.Hide();
        }

        private void btnInventory_Click_1(object sender, EventArgs e)
        {
            frmProductManagement inventory = new frmProductManagement();
            inventory.Show();
            this.Hide();
        }

        private void btnTransactions_Click(object sender, EventArgs e)
        {
            frmAdminTransactions adminTransactions = new frmAdminTransactions();
            adminTransactions.Show();
            this.Hide();
        }

        private void btnLogout_Click_1(object sender, EventArgs e)
        {
            SessionHelper.Logout(this);
        }
    }
}