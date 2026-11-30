using System.ComponentModel;
using SAIMS.BusinessLogic;
using SAIMS.Model;

namespace SAIMS.UI
{
    public partial class frmCategories : Form
    {
        private readonly CategoryController _controller = new();
        private CategoryModel? _editing;     // category being renamed (null = adding a new one)

        public frmCategories()
        {
            InitializeComponent();
            SessionHelper.RequireRole(this, "Admin");

            dgvCategories.AutoGenerateColumns = false;
            dgvCategories.AllowUserToAddRows = false;
            dgvCategories.ReadOnly = true;
            dgvCategories.MultiSelect = false;
            dgvCategories.RowHeadersVisible = false;
            dgvCategories.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvCategories.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            AddText("Name", "Category", 200);
            AddText("ProductCount", "Products", 60);

            // The add / rename popup is centered and hidden until needed
            pnlCategory.Visible = false;
            CenterPanel();
            Resize += (s, e) => CenterPanel();

            LoadCategories();

            txtSearch.TextChanged += (s, e) => LoadCategories();
            btnAddCategory.Click += (s, e) => OpenPanel(null);
            btnEdit.Click += (s, e) => { var c = SelectedCategory(); if (c != null) OpenPanel(c); };
            btnDelete.Click += btnDelete_Click;
            dgvCategories.CellDoubleClick += (s, e) =>
            {
                if (e.RowIndex < 0) return;
                var c = SelectedCategory();
                if (c != null) OpenPanel(c);
            };

            btnSaveCategory.Click += btnSaveCategory_Click;
            btnCancelCategory.Click += (s, e) => ClosePanel();
            txtCategoryName.KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.Enter) { e.SuppressKeyPress = true; btnSaveCategory.PerformClick(); }
                else if (e.KeyCode == Keys.Escape) { e.SuppressKeyPress = true; ClosePanel(); }
            };
        }

        private void AddText(string prop, string header, float weight)
        {
            dgvCategories.Columns.Add(new DataGridViewTextBoxColumn
            { DataPropertyName = prop, HeaderText = header, FillWeight = weight });
        }

        private void LoadCategories() =>
            dgvCategories.DataSource = new BindingList<CategoryModel>(
                _controller.GetAll(txtSearch.Text));

        private CategoryModel? SelectedCategory()
        {
            if (dgvCategories.CurrentRow?.DataBoundItem is CategoryModel c) return c;
            MessageBox.Show("Select a category first.", "Categories");
            return null;
        }

        // =============== ADD / RENAME ===============
        private void OpenPanel(CategoryModel? c)
        {
            _editing = c;
            lblCatTitle.Text = c == null ? "ADD CATEGORY" : "EDIT CATEGORY";
            btnSaveCategory.Text = c == null ? "Save" : "Save Changes";
            txtCategoryName.Text = c?.Name ?? "";

            CenterPanel();
            pnlCategory.Visible = true;
            pnlCategory.BringToFront();
            SetBusy(true);
            txtCategoryName.Focus();
            txtCategoryName.SelectAll();
        }

        private void btnSaveCategory_Click(object? sender, EventArgs e)
        {
            bool adding = _editing == null;
            string? error = adding
                ? _controller.Add(txtCategoryName.Text)
                : _controller.Update(_editing!.CategoryID, txtCategoryName.Text);

            if (error != null)
            {
                MessageBox.Show(error, "Cannot save", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            ClosePanel();
            LoadCategories();
            MessageBox.Show(adding ? "Category added." : "Category updated.", "Success");
        }

        private void ClosePanel()
        {
            pnlCategory.Visible = false;
            _editing = null;
            SetBusy(false);
        }

        // =============== DELETE ===============
        private void btnDelete_Click(object? sender, EventArgs e)
        {
            var c = SelectedCategory();
            if (c == null) return;

            var ask = MessageBox.Show($"Delete the category \"{c.Name}\"?",
                                      "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (ask != DialogResult.Yes) return;

            string? error = _controller.Delete(c.CategoryID);
            if (error != null)
            {
                MessageBox.Show(error, "Cannot delete", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            LoadCategories();
        }

        // =============== HELPERS ===============
        private void CenterPanel()
        {
            var host = pnlCategory.Parent ?? this;
            pnlCategory.Left = (host.ClientSize.Width - pnlCategory.Width) / 2;
            pnlCategory.Top = (host.ClientSize.Height - pnlCategory.Height) / 2;
        }

        // Lock the screen behind the popup
        private void SetBusy(bool busy)
        {
            txtSearch.Enabled = !busy;
            btnAddCategory.Enabled = !busy;
            btnEdit.Enabled = !busy;
            btnDelete.Enabled = !busy;
            dgvCategories.Enabled = !busy;
        }

        // =============== NAVIGATION ===============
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

        private void btnProductInventory_Click(object sender, EventArgs e)
        {
            frmProductManagement inventory = new frmProductManagement();
            inventory.Show();
            this.Hide();
        }

        private void btnTransactions_Click_1(object sender, EventArgs e)
        {
            frmAdminTransactions transactions = new frmAdminTransactions();
            transactions.Show();
            this.Hide();
        }

        private void btnLogout_Click_1(object sender, EventArgs e)
        {
            SessionHelper.Logout(this);
        }
    }
}