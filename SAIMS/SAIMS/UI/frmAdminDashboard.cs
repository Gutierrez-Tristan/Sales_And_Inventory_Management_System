using SAIMS.BusinessLogic;

namespace SAIMS.UI
{
    public partial class frmAdminDashboard : Form
    {
        private readonly DashboardController _controller = new();
        private const int Rows = 3;      // rows shown in each table

        public frmAdminDashboard()
        {
            InitializeComponent();
            SessionHelper.RequireRole(this, "Admin");

            LoadDashboard();

            btnRestock.Click += btnRestock_Click;
            Activated += (s, e) => LoadDashboard();    // refresh when you come back to this screen
        }

        // =============== LOAD EVERYTHING ===============
        private void LoadDashboard()
        {
            try
            {
                // ----- cards (a card you deleted in the Designer is simply skipped) -----
                var summary = _controller.GetSummary();
                SetText("lblSuppliersCount", summary.ActiveSuppliers.ToString());
                SetText("lblProductsCount", summary.ProductsInStore.ToString());
                SetText("lblLowStockCount", summary.LowStockCount.ToString());
                SetText("lblInventoryValue", summary.InventoryValue.ToString("N0"));
                SetText("lblSalesToday", "₱ " + summary.SalesToday.ToString("N2"));
                SetText("lblTransactionsToday", summary.TransactionsToday.ToString());

                // ----- low stock alerts -----
                var low = _controller.GetLowStock(Rows);
                for (int i = 1; i <= Rows; i++)
                {
                    var p = i <= low.Count ? low[i - 1] : null;
                    Lbl($"lblLowProduct{i}").Text = p?.ItemName ?? "";
                    Lbl($"lblLowStock{i}").Text = p?.Stock.ToString() ?? "";
                    Lbl($"lblLowReorder{i}").Text = p?.ReorderLevel.ToString() ?? "";
                }
                if (low.Count == 0)
                    Lbl("lblLowProduct1").Text = "All products are stocked";
                btnRestock.Enabled = low.Count > 0;

                // ----- recent stocks -----
                var recent = _controller.GetRecentStocks(Rows);
                for (int i = 1; i <= Rows; i++)
                {
                    var s = i <= recent.Count ? recent[i - 1] : null;
                    Lbl($"lblRecentDate{i}").Text = s?.PurchaseDate.ToString("dd/MM/yy") ?? "";
                    Lbl($"lblRecentItem{i}").Text = s?.ItemName ?? "";
                    Lbl($"lblRecentQty{i}").Text = s?.Quantity.ToString() ?? "";
                }
                if (recent.Count == 0)
                    Lbl("lblRecentItem1").Text = "No restocks yet";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not load the dashboard: " + ex.Message, "Dashboard");
            }
        }

        // finds a label by name, so we can fill rows in a loop
        private Label Lbl(string name) => (Label)Controls.Find(name, true)[0];

        // fills a card's label by name; does nothing if that label does not exist
        private void SetText(string name, string text)
        {
            if (Controls.Find(name, true).FirstOrDefault() is Label label)
                label.Text = text;
        }

        // =============== BUTTONS ===============
        // RESTOCK: opens Product Inventory already filtered to the low-stock products
        private void btnRestock_Click(object? sender, EventArgs e)
        {
            frmProductManagement productManagement = new frmProductManagement(true);
            productManagement.Show();
            this.Hide();
        }

        private void btnSuppliers_Click(object sender, EventArgs e)
        {
            frmSuppliers supplierModule = new frmSuppliers();
            supplierModule.Show();
            this.Hide();
        }

        private void btnProductManagement_Click(object sender, EventArgs e)
        {
            frmProductManagement productManagement = new frmProductManagement();
            productManagement.Show();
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

        private void btnTransactions_Click_1(object sender, EventArgs e)
        {
            frmAdminTransactions adminTransactions = new frmAdminTransactions();
            adminTransactions.Show();
            this.Hide();
        }
    }
}