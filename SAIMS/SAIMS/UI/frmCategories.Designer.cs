namespace SAIMS.UI
{
    partial class frmCategories
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmCategories));
            panel2 = new Panel();
            btnTransactions = new Button();
            button1 = new Button();
            pictureBox1 = new PictureBox();
            label2 = new Label();
            btnLogout = new Button();
            btnProductInventory = new Button();
            btnSuppliers = new Button();
            btnDashboard = new Button();
            label10 = new Label();
            dgvCategories = new DataGridView();
            txtSearch = new TextBox();
            btnAddCategory = new Button();
            btnEdit = new Button();
            btnDelete = new Button();
            pnlCategory = new Panel();
            panel3 = new Panel();
            btnCancelCategory = new Button();
            btnSaveCategory = new Button();
            txtCategoryName = new TextBox();
            label3 = new Label();
            lblCatTitle = new Label();
            panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvCategories).BeginInit();
            pnlCategory.SuspendLayout();
            panel3.SuspendLayout();
            SuspendLayout();
            // 
            // panel2
            // 
            panel2.BackColor = Color.OrangeRed;
            panel2.Controls.Add(btnTransactions);
            panel2.Controls.Add(button1);
            panel2.Controls.Add(pictureBox1);
            panel2.Controls.Add(label2);
            panel2.Controls.Add(btnLogout);
            panel2.Controls.Add(btnProductInventory);
            panel2.Controls.Add(btnSuppliers);
            panel2.Controls.Add(btnDashboard);
            panel2.Dock = DockStyle.Left;
            panel2.ForeColor = Color.White;
            panel2.Location = new Point(0, 0);
            panel2.Margin = new Padding(3, 2, 3, 2);
            panel2.Name = "panel2";
            panel2.Size = new Size(319, 729);
            panel2.TabIndex = 2;
            // 
            // btnTransactions
            // 
            btnTransactions.BackColor = Color.OrangeRed;
            btnTransactions.FlatStyle = FlatStyle.Flat;
            btnTransactions.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold);
            btnTransactions.Location = new Point(39, 405);
            btnTransactions.Margin = new Padding(3, 2, 3, 2);
            btnTransactions.Name = "btnTransactions";
            btnTransactions.Size = new Size(245, 47);
            btnTransactions.TabIndex = 9;
            btnTransactions.Text = "TRANSACTIONS";
            btnTransactions.UseVisualStyleBackColor = false;
            btnTransactions.Click += btnTransactions_Click_1;
            // 
            // button1
            // 
            button1.BackColor = Color.OrangeRed;
            button1.FlatStyle = FlatStyle.Flat;
            button1.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold);
            button1.Location = new Point(39, 303);
            button1.Margin = new Padding(3, 2, 3, 2);
            button1.Name = "button1";
            button1.Size = new Size(245, 47);
            button1.TabIndex = 8;
            button1.Text = "CATEGORIES";
            button1.UseVisualStyleBackColor = false;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(86, 22);
            pictureBox1.Margin = new Padding(3, 2, 3, 2);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(144, 116);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 7;
            pictureBox1.TabStop = false;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(18, 167);
            label2.Name = "label2";
            label2.Size = new Size(80, 32);
            label2.TabIndex = 6;
            label2.Text = "Menu";
            // 
            // btnLogout
            // 
            btnLogout.BackColor = Color.OrangeRed;
            btnLogout.FlatStyle = FlatStyle.Flat;
            btnLogout.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold);
            btnLogout.Location = new Point(39, 456);
            btnLogout.Margin = new Padding(3, 2, 3, 2);
            btnLogout.Name = "btnLogout";
            btnLogout.Size = new Size(245, 47);
            btnLogout.TabIndex = 5;
            btnLogout.Text = "LOGOUT";
            btnLogout.UseVisualStyleBackColor = false;
            btnLogout.Click += btnLogout_Click_1;
            // 
            // btnProductInventory
            // 
            btnProductInventory.BackColor = Color.OrangeRed;
            btnProductInventory.FlatStyle = FlatStyle.Flat;
            btnProductInventory.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold);
            btnProductInventory.Location = new Point(39, 354);
            btnProductInventory.Margin = new Padding(3, 2, 3, 2);
            btnProductInventory.Name = "btnProductInventory";
            btnProductInventory.Size = new Size(245, 47);
            btnProductInventory.TabIndex = 3;
            btnProductInventory.Text = "PRODUCT INVENTORY";
            btnProductInventory.UseVisualStyleBackColor = false;
            btnProductInventory.Click += btnProductInventory_Click;
            // 
            // btnSuppliers
            // 
            btnSuppliers.BackColor = Color.OrangeRed;
            btnSuppliers.FlatStyle = FlatStyle.Flat;
            btnSuppliers.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold);
            btnSuppliers.Location = new Point(39, 252);
            btnSuppliers.Margin = new Padding(3, 2, 3, 2);
            btnSuppliers.Name = "btnSuppliers";
            btnSuppliers.Size = new Size(245, 47);
            btnSuppliers.TabIndex = 2;
            btnSuppliers.Text = "SUPPLIERS";
            btnSuppliers.UseVisualStyleBackColor = false;
            btnSuppliers.Click += btnSuppliers_Click_1;
            // 
            // btnDashboard
            // 
            btnDashboard.BackColor = Color.OrangeRed;
            btnDashboard.FlatStyle = FlatStyle.Flat;
            btnDashboard.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold);
            btnDashboard.Location = new Point(39, 201);
            btnDashboard.Margin = new Padding(3, 2, 3, 2);
            btnDashboard.Name = "btnDashboard";
            btnDashboard.Size = new Size(245, 47);
            btnDashboard.TabIndex = 0;
            btnDashboard.Text = "DASHBOARD";
            btnDashboard.UseVisualStyleBackColor = false;
            btnDashboard.Click += btnDashboard_Click_1;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Segoe UI", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label10.Location = new Point(346, 22);
            label10.Name = "label10";
            label10.Size = new Size(176, 37);
            label10.TabIndex = 8;
            label10.Text = "CATEGORIES";
            // 
            // dgvCategories
            // 
            dgvCategories.BackgroundColor = Color.White;
            dgvCategories.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvCategories.Location = new Point(346, 167);
            dgvCategories.Name = "dgvCategories";
            dgvCategories.Size = new Size(969, 447);
            dgvCategories.TabIndex = 9;
            // 
            // txtSearch
            // 
            txtSearch.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtSearch.Location = new Point(346, 128);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(366, 29);
            txtSearch.TabIndex = 10;
            // 
            // btnAddCategory
            // 
            btnAddCategory.BackColor = Color.FromArgb(128, 255, 128);
            btnAddCategory.FlatStyle = FlatStyle.Flat;
            btnAddCategory.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnAddCategory.Location = new Point(948, 119);
            btnAddCategory.Name = "btnAddCategory";
            btnAddCategory.Size = new Size(147, 38);
            btnAddCategory.TabIndex = 11;
            btnAddCategory.Text = "Add Category";
            btnAddCategory.UseVisualStyleBackColor = false;
            // 
            // btnEdit
            // 
            btnEdit.BackColor = Color.FromArgb(128, 128, 255);
            btnEdit.FlatStyle = FlatStyle.Flat;
            btnEdit.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnEdit.Location = new Point(1101, 119);
            btnEdit.Name = "btnEdit";
            btnEdit.Size = new Size(104, 38);
            btnEdit.TabIndex = 12;
            btnEdit.Text = "Edit";
            btnEdit.UseVisualStyleBackColor = false;
            // 
            // btnDelete
            // 
            btnDelete.BackColor = Color.FromArgb(255, 128, 128);
            btnDelete.FlatStyle = FlatStyle.Flat;
            btnDelete.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnDelete.Location = new Point(1211, 119);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(104, 38);
            btnDelete.TabIndex = 13;
            btnDelete.Text = "Delete";
            btnDelete.UseVisualStyleBackColor = false;
            // 
            // pnlCategory
            // 
            pnlCategory.BackColor = Color.OrangeRed;
            pnlCategory.Controls.Add(panel3);
            pnlCategory.Location = new Point(666, 240);
            pnlCategory.Name = "pnlCategory";
            pnlCategory.Size = new Size(348, 198);
            pnlCategory.TabIndex = 14;
            // 
            // panel3
            // 
            panel3.BackColor = Color.White;
            panel3.Controls.Add(btnCancelCategory);
            panel3.Controls.Add(btnSaveCategory);
            panel3.Controls.Add(txtCategoryName);
            panel3.Controls.Add(label3);
            panel3.Controls.Add(lblCatTitle);
            panel3.Location = new Point(16, 18);
            panel3.Name = "panel3";
            panel3.Size = new Size(314, 168);
            panel3.TabIndex = 0;
            // 
            // btnCancelCategory
            // 
            btnCancelCategory.BackColor = Color.FromArgb(255, 128, 128);
            btnCancelCategory.FlatStyle = FlatStyle.Flat;
            btnCancelCategory.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnCancelCategory.Location = new Point(18, 124);
            btnCancelCategory.Name = "btnCancelCategory";
            btnCancelCategory.Size = new Size(140, 29);
            btnCancelCategory.TabIndex = 4;
            btnCancelCategory.Text = "Cancel";
            btnCancelCategory.UseVisualStyleBackColor = false;
            // 
            // btnSaveCategory
            // 
            btnSaveCategory.BackColor = Color.FromArgb(128, 255, 128);
            btnSaveCategory.FlatStyle = FlatStyle.Flat;
            btnSaveCategory.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSaveCategory.Location = new Point(161, 124);
            btnSaveCategory.Name = "btnSaveCategory";
            btnSaveCategory.Size = new Size(140, 29);
            btnSaveCategory.TabIndex = 3;
            btnSaveCategory.Text = "Save";
            btnSaveCategory.UseVisualStyleBackColor = false;
            // 
            // txtCategoryName
            // 
            txtCategoryName.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtCategoryName.Location = new Point(18, 73);
            txtCategoryName.Name = "txtCategoryName";
            txtCategoryName.Size = new Size(283, 29);
            txtCategoryName.TabIndex = 2;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(18, 55);
            label3.Name = "label3";
            label3.Size = new Size(89, 15);
            label3.TabIndex = 1;
            label3.Text = "Category Name";
            // 
            // lblCatTitle
            // 
            lblCatTitle.AutoSize = true;
            lblCatTitle.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblCatTitle.Location = new Point(18, 13);
            lblCatTitle.Name = "lblCatTitle";
            lblCatTitle.Size = new Size(155, 25);
            lblCatTitle.TabIndex = 0;
            lblCatTitle.Text = "ADD CATEGORY";
            // 
            // frmCategories
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 192, 128);
            ClientSize = new Size(1350, 729);
            Controls.Add(pnlCategory);
            Controls.Add(btnDelete);
            Controls.Add(btnEdit);
            Controls.Add(btnAddCategory);
            Controls.Add(txtSearch);
            Controls.Add(dgvCategories);
            Controls.Add(label10);
            Controls.Add(panel2);
            Name = "frmCategories";
            Text = "frmCategories";
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvCategories).EndInit();
            pnlCategory.ResumeLayout(false);
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel panel2;
        private PictureBox pictureBox1;
        private Label label2;
        private Button btnLogout;
        private Button btnProductInventory;
        private Button btnSuppliers;
        private Button btnDashboard;
        private Label label10;
        private Button button1;
        private DataGridView dgvCategories;
        private TextBox txtSearch;
        private Button btnAddCategory;
        private Button btnEdit;
        private Button btnDelete;
        private Panel pnlCategory;
        private Panel panel3;
        private TextBox txtCategoryName;
        private Label label3;
        private Label lblCatTitle;
        private Button btnCancelCategory;
        private Button btnSaveCategory;
        private Button btnTransactions;
    }
}