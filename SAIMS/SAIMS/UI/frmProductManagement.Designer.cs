namespace SAIMS.UI
{
    partial class frmProductManagement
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmProductManagement));
            panel2 = new Panel();
            btnTransactions = new Button();
            btnCategories = new Button();
            pictureBox1 = new PictureBox();
            label2 = new Label();
            btnLogout = new Button();
            btnProducts = new Button();
            btnSuppliers = new Button();
            btnDashboard = new Button();
            label1 = new Label();
            dgvMain = new DataGridView();
            txtSearch = new TextBox();
            panel1 = new Panel();
            lblProducts = new Label();
            label3 = new Label();
            panel3 = new Panel();
            lblLowStock = new Label();
            label4 = new Label();
            panel6 = new Panel();
            lblInventoryLevel = new Label();
            label8 = new Label();
            cboAllCategories = new ComboBox();
            chkLowStockOnly = new CheckBox();
            btnAddProduct = new Button();
            btnEdit = new Button();
            BtnRestock = new Button();
            btnDelete = new Button();
            pnlAddProduct = new Panel();
            panel5 = new Panel();
            txtUnitPieces = new TextBox();
            cboUnit = new ComboBox();
            comboBox1 = new ComboBox();
            label24 = new Label();
            label23 = new Label();
            label5 = new Label();
            btnSaveProduct = new Button();
            btnCancelAddProduct = new Button();
            txtReorderLevel = new TextBox();
            label15 = new Label();
            txtOpeningStock = new TextBox();
            label14 = new Label();
            txtMargin = new TextBox();
            label13 = new Label();
            txtSellingPrice = new TextBox();
            label12 = new Label();
            txtMarkup = new TextBox();
            label11 = new Label();
            txtCostPrice = new TextBox();
            label10 = new Label();
            cboCategory = new ComboBox();
            label9 = new Label();
            cboSupplier = new ComboBox();
            label7 = new Label();
            txtProductName = new TextBox();
            label6 = new Label();
            lblAddTitle = new Label();
            pnlRestock = new Panel();
            panel8 = new Panel();
            btnConfirmRestock = new Button();
            btnCancelRestock = new Button();
            lblRsAfter = new Label();
            dtpRsDate = new DateTimePicker();
            label22 = new Label();
            txtRsCost = new TextBox();
            label21 = new Label();
            txtRsQty = new TextBox();
            label20 = new Label();
            label19 = new Label();
            txtRsReorder = new TextBox();
            txtRsStock = new TextBox();
            label18 = new Label();
            txtRsProduct = new TextBox();
            label17 = new Label();
            label16 = new Label();
            txtUnitPrice = new TextBox();
            panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvMain).BeginInit();
            panel1.SuspendLayout();
            panel3.SuspendLayout();
            panel6.SuspendLayout();
            pnlAddProduct.SuspendLayout();
            panel5.SuspendLayout();
            pnlRestock.SuspendLayout();
            panel8.SuspendLayout();
            SuspendLayout();
            // 
            // panel2
            // 
            panel2.BackColor = Color.OrangeRed;
            panel2.Controls.Add(btnTransactions);
            panel2.Controls.Add(btnCategories);
            panel2.Controls.Add(pictureBox1);
            panel2.Controls.Add(label2);
            panel2.Controls.Add(btnLogout);
            panel2.Controls.Add(btnProducts);
            panel2.Controls.Add(btnSuppliers);
            panel2.Controls.Add(btnDashboard);
            panel2.Dock = DockStyle.Left;
            panel2.ForeColor = Color.White;
            panel2.Location = new Point(0, 0);
            panel2.Margin = new Padding(3, 2, 3, 2);
            panel2.Name = "panel2";
            panel2.Size = new Size(319, 729);
            panel2.TabIndex = 3;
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
            btnTransactions.TabIndex = 10;
            btnTransactions.Text = "TRANSACTIONS";
            btnTransactions.UseVisualStyleBackColor = false;
            btnTransactions.Click += btnTransactions_Click_1;
            // 
            // btnCategories
            // 
            btnCategories.BackColor = Color.OrangeRed;
            btnCategories.FlatStyle = FlatStyle.Flat;
            btnCategories.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold);
            btnCategories.Location = new Point(39, 303);
            btnCategories.Margin = new Padding(3, 2, 3, 2);
            btnCategories.Name = "btnCategories";
            btnCategories.Size = new Size(245, 47);
            btnCategories.TabIndex = 9;
            btnCategories.Text = "CATEGORIES";
            btnCategories.UseVisualStyleBackColor = false;
            btnCategories.Click += btnCategories_Click;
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
            btnLogout.Click += btnLogout_Click;
            // 
            // btnProducts
            // 
            btnProducts.BackColor = Color.OrangeRed;
            btnProducts.FlatStyle = FlatStyle.Flat;
            btnProducts.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold);
            btnProducts.Location = new Point(39, 354);
            btnProducts.Margin = new Padding(3, 2, 3, 2);
            btnProducts.Name = "btnProducts";
            btnProducts.Size = new Size(245, 47);
            btnProducts.TabIndex = 3;
            btnProducts.Text = "PRODUCT INVENTORY";
            btnProducts.UseVisualStyleBackColor = false;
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
            btnSuppliers.Click += btnSuppliers_Click;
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
            btnDashboard.Click += btnDashboard_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(368, 22);
            label1.Name = "label1";
            label1.Size = new Size(575, 37);
            label1.TabIndex = 4;
            label1.Text = "PRODUCT AND INVENTORY MAINTENANCE";
            // 
            // dgvMain
            // 
            dgvMain.BackgroundColor = Color.White;
            dgvMain.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvMain.Location = new Point(379, 252);
            dgvMain.Name = "dgvMain";
            dgvMain.Size = new Size(931, 395);
            dgvMain.TabIndex = 24;
            // 
            // txtSearch
            // 
            txtSearch.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtSearch.Location = new Point(379, 217);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(233, 29);
            txtSearch.TabIndex = 23;
            txtSearch.TextChanged += txtSearch_TextChanged_1;
            // 
            // panel1
            // 
            panel1.BackColor = Color.White;
            panel1.Controls.Add(lblProducts);
            panel1.Controls.Add(label3);
            panel1.Location = new Point(379, 81);
            panel1.Name = "panel1";
            panel1.Size = new Size(311, 118);
            panel1.TabIndex = 28;
            // 
            // lblProducts
            // 
            lblProducts.AutoSize = true;
            lblProducts.Font = new Font("Segoe UI", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblProducts.Location = new Point(19, 46);
            lblProducts.Name = "lblProducts";
            lblProducts.Size = new Size(33, 37);
            lblProducts.TabIndex = 1;
            lblProducts.Text = "0";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.Location = new Point(16, 16);
            label3.Name = "label3";
            label3.Size = new Size(71, 21);
            label3.TabIndex = 0;
            label3.Text = "Products";
            // 
            // panel3
            // 
            panel3.BackColor = Color.White;
            panel3.Controls.Add(lblLowStock);
            panel3.Controls.Add(label4);
            panel3.Location = new Point(696, 81);
            panel3.Name = "panel3";
            panel3.Size = new Size(307, 118);
            panel3.TabIndex = 29;
            // 
            // lblLowStock
            // 
            lblLowStock.AutoSize = true;
            lblLowStock.Font = new Font("Segoe UI", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblLowStock.Location = new Point(18, 46);
            lblLowStock.Name = "lblLowStock";
            lblLowStock.Size = new Size(33, 37);
            lblLowStock.TabIndex = 2;
            lblLowStock.Text = "0";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.Location = new Point(18, 16);
            label4.Name = "label4";
            label4.Size = new Size(80, 21);
            label4.TabIndex = 0;
            label4.Text = "Low Stock";
            // 
            // panel6
            // 
            panel6.BackColor = Color.White;
            panel6.Controls.Add(lblInventoryLevel);
            panel6.Controls.Add(label8);
            panel6.Location = new Point(1009, 81);
            panel6.Name = "panel6";
            panel6.Size = new Size(301, 118);
            panel6.TabIndex = 30;
            // 
            // lblInventoryLevel
            // 
            lblInventoryLevel.AutoSize = true;
            lblInventoryLevel.Font = new Font("Segoe UI", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblInventoryLevel.Location = new Point(19, 46);
            lblInventoryLevel.Name = "lblInventoryLevel";
            lblInventoryLevel.Size = new Size(33, 37);
            lblInventoryLevel.TabIndex = 2;
            lblInventoryLevel.Text = "0";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label8.Location = new Point(19, 16);
            label8.Name = "label8";
            label8.Size = new Size(180, 21);
            label8.TabIndex = 0;
            label8.Text = "Inventory Level (At Cost)";
            // 
            // cboAllCategories
            // 
            cboAllCategories.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cboAllCategories.FormattingEnabled = true;
            cboAllCategories.Location = new Point(618, 217);
            cboAllCategories.Name = "cboAllCategories";
            cboAllCategories.Size = new Size(121, 28);
            cboAllCategories.TabIndex = 31;
            cboAllCategories.Text = "All Categories";
            // 
            // chkLowStockOnly
            // 
            chkLowStockOnly.AutoSize = true;
            chkLowStockOnly.Location = new Point(745, 223);
            chkLowStockOnly.Name = "chkLowStockOnly";
            chkLowStockOnly.Size = new Size(108, 19);
            chkLowStockOnly.TabIndex = 32;
            chkLowStockOnly.Text = "Low Stock Only";
            chkLowStockOnly.UseVisualStyleBackColor = true;
            // 
            // btnAddProduct
            // 
            btnAddProduct.BackColor = Color.FromArgb(128, 128, 255);
            btnAddProduct.FlatStyle = FlatStyle.Flat;
            btnAddProduct.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnAddProduct.Location = new Point(933, 216);
            btnAddProduct.Name = "btnAddProduct";
            btnAddProduct.Size = new Size(121, 28);
            btnAddProduct.TabIndex = 33;
            btnAddProduct.Text = "Add Product";
            btnAddProduct.UseVisualStyleBackColor = false;
            // 
            // btnEdit
            // 
            btnEdit.BackColor = Color.FromArgb(128, 255, 128);
            btnEdit.FlatStyle = FlatStyle.Flat;
            btnEdit.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnEdit.Location = new Point(1060, 216);
            btnEdit.Name = "btnEdit";
            btnEdit.Size = new Size(75, 28);
            btnEdit.TabIndex = 34;
            btnEdit.Text = "Edit";
            btnEdit.UseVisualStyleBackColor = false;
            // 
            // BtnRestock
            // 
            BtnRestock.BackColor = Color.FromArgb(255, 255, 192);
            BtnRestock.FlatStyle = FlatStyle.Flat;
            BtnRestock.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            BtnRestock.Location = new Point(1141, 216);
            BtnRestock.Name = "BtnRestock";
            BtnRestock.Size = new Size(88, 28);
            BtnRestock.TabIndex = 35;
            BtnRestock.Text = "Restock";
            BtnRestock.UseVisualStyleBackColor = false;
            // 
            // btnDelete
            // 
            btnDelete.BackColor = Color.FromArgb(255, 128, 128);
            btnDelete.FlatStyle = FlatStyle.Flat;
            btnDelete.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnDelete.Location = new Point(1235, 216);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(75, 29);
            btnDelete.TabIndex = 36;
            btnDelete.Text = "Delete";
            btnDelete.UseVisualStyleBackColor = false;
            // 
            // pnlAddProduct
            // 
            pnlAddProduct.BackColor = Color.OrangeRed;
            pnlAddProduct.Controls.Add(panel5);
            pnlAddProduct.Location = new Point(398, 201);
            pnlAddProduct.Name = "pnlAddProduct";
            pnlAddProduct.Size = new Size(426, 510);
            pnlAddProduct.TabIndex = 37;
            // 
            // panel5
            // 
            panel5.BackColor = Color.White;
            panel5.Controls.Add(txtUnitPrice);
            panel5.Controls.Add(txtUnitPieces);
            panel5.Controls.Add(cboUnit);
            panel5.Controls.Add(comboBox1);
            panel5.Controls.Add(label24);
            panel5.Controls.Add(label23);
            panel5.Controls.Add(label5);
            panel5.Controls.Add(btnSaveProduct);
            panel5.Controls.Add(btnCancelAddProduct);
            panel5.Controls.Add(txtReorderLevel);
            panel5.Controls.Add(label15);
            panel5.Controls.Add(txtOpeningStock);
            panel5.Controls.Add(label14);
            panel5.Controls.Add(txtMargin);
            panel5.Controls.Add(label13);
            panel5.Controls.Add(txtSellingPrice);
            panel5.Controls.Add(label12);
            panel5.Controls.Add(txtMarkup);
            panel5.Controls.Add(label11);
            panel5.Controls.Add(txtCostPrice);
            panel5.Controls.Add(label10);
            panel5.Controls.Add(cboCategory);
            panel5.Controls.Add(label9);
            panel5.Controls.Add(cboSupplier);
            panel5.Controls.Add(label7);
            panel5.Controls.Add(txtProductName);
            panel5.Controls.Add(label6);
            panel5.Controls.Add(lblAddTitle);
            panel5.Location = new Point(12, 14);
            panel5.Name = "panel5";
            panel5.Size = new Size(402, 483);
            panel5.TabIndex = 0;
            // 
            // txtUnitPieces
            // 
            txtUnitPieces.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtUnitPieces.Location = new Point(148, 367);
            txtUnitPieces.Name = "txtUnitPieces";
            txtUnitPieces.Size = new Size(125, 29);
            txtUnitPieces.TabIndex = 27;
            // 
            // cboUnit
            // 
            cboUnit.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cboUnit.FormattingEnabled = true;
            cboUnit.Location = new Point(22, 367);
            cboUnit.Name = "cboUnit";
            cboUnit.Size = new Size(120, 29);
            cboUnit.TabIndex = 26;
            // 
            // comboBox1
            // 
            comboBox1.FormattingEnabled = true;
            comboBox1.Location = new Point(474, 106);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(121, 23);
            comboBox1.TabIndex = 25;
            // 
            // label24
            // 
            label24.AutoSize = true;
            label24.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label24.Location = new Point(279, 349);
            label24.Name = "label24";
            label24.Size = new Size(58, 15);
            label24.TabIndex = 24;
            label24.Text = "Unit price";
            // 
            // label23
            // 
            label23.AutoSize = true;
            label23.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label23.Location = new Point(148, 349);
            label23.Name = "label23";
            label23.Size = new Size(84, 15);
            label23.TabIndex = 23;
            label23.Text = "Pieces per unit";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.Location = new Point(22, 349);
            label5.Name = "label5";
            label5.Size = new Size(47, 15);
            label5.TabIndex = 22;
            label5.Text = "Sold As";
            // 
            // btnSaveProduct
            // 
            btnSaveProduct.BackColor = Color.FromArgb(128, 128, 255);
            btnSaveProduct.FlatStyle = FlatStyle.Flat;
            btnSaveProduct.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSaveProduct.Location = new Point(250, 427);
            btnSaveProduct.Name = "btnSaveProduct";
            btnSaveProduct.Size = new Size(132, 39);
            btnSaveProduct.TabIndex = 21;
            btnSaveProduct.Text = "Save Product";
            btnSaveProduct.UseVisualStyleBackColor = false;
            // 
            // btnCancelAddProduct
            // 
            btnCancelAddProduct.BackColor = Color.FromArgb(255, 128, 128);
            btnCancelAddProduct.FlatStyle = FlatStyle.Flat;
            btnCancelAddProduct.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnCancelAddProduct.Location = new Point(169, 427);
            btnCancelAddProduct.Name = "btnCancelAddProduct";
            btnCancelAddProduct.Size = new Size(75, 39);
            btnCancelAddProduct.TabIndex = 20;
            btnCancelAddProduct.Text = "Cancel";
            btnCancelAddProduct.UseVisualStyleBackColor = false;
            // 
            // txtReorderLevel
            // 
            txtReorderLevel.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtReorderLevel.Location = new Point(207, 317);
            txtReorderLevel.Name = "txtReorderLevel";
            txtReorderLevel.Size = new Size(176, 29);
            txtReorderLevel.TabIndex = 19;
            // 
            // label15
            // 
            label15.AutoSize = true;
            label15.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label15.Location = new Point(207, 299);
            label15.Name = "label15";
            label15.Size = new Size(78, 15);
            label15.TabIndex = 18;
            label15.Text = "Reorder Level";
            // 
            // txtOpeningStock
            // 
            txtOpeningStock.AcceptsReturn = true;
            txtOpeningStock.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtOpeningStock.Location = new Point(22, 317);
            txtOpeningStock.Name = "txtOpeningStock";
            txtOpeningStock.Size = new Size(176, 29);
            txtOpeningStock.TabIndex = 17;
            // 
            // label14
            // 
            label14.AutoSize = true;
            label14.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label14.Location = new Point(21, 299);
            label14.Name = "label14";
            label14.Size = new Size(86, 15);
            label14.TabIndex = 16;
            label14.Text = "Opening Stock";
            // 
            // txtMargin
            // 
            txtMargin.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtMargin.Location = new Point(207, 267);
            txtMargin.Name = "txtMargin";
            txtMargin.Size = new Size(176, 29);
            txtMargin.TabIndex = 15;
            // 
            // label13
            // 
            label13.AutoSize = true;
            label13.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label13.Location = new Point(208, 249);
            label13.Name = "label13";
            label13.Size = new Size(45, 15);
            label13.TabIndex = 14;
            label13.Text = "Margin";
            // 
            // txtSellingPrice
            // 
            txtSellingPrice.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtSellingPrice.Location = new Point(22, 267);
            txtSellingPrice.Name = "txtSellingPrice";
            txtSellingPrice.Size = new Size(176, 29);
            txtSellingPrice.TabIndex = 13;
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label12.Location = new Point(22, 249);
            label12.Name = "label12";
            label12.Size = new Size(153, 15);
            label12.TabIndex = 12;
            label12.Text = "Selling Price (VAT included)";
            // 
            // txtMarkup
            // 
            txtMarkup.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtMarkup.Location = new Point(207, 217);
            txtMarkup.Name = "txtMarkup";
            txtMarkup.Size = new Size(176, 29);
            txtMarkup.TabIndex = 11;
            txtMarkup.TextChanged += textBox3_TextChanged;
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label11.Location = new Point(208, 199);
            label11.Name = "label11";
            label11.Size = new Size(61, 15);
            label11.TabIndex = 10;
            label11.Text = "Markup %";
            // 
            // txtCostPrice
            // 
            txtCostPrice.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtCostPrice.Location = new Point(21, 217);
            txtCostPrice.Name = "txtCostPrice";
            txtCostPrice.Size = new Size(176, 29);
            txtCostPrice.TabIndex = 9;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label10.Location = new Point(22, 199);
            label10.Name = "label10";
            label10.Size = new Size(59, 15);
            label10.TabIndex = 8;
            label10.Text = "Cost Price";
            // 
            // cboCategory
            // 
            cboCategory.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cboCategory.FormattingEnabled = true;
            cboCategory.Location = new Point(21, 167);
            cboCategory.Name = "cboCategory";
            cboCategory.Size = new Size(361, 29);
            cboCategory.TabIndex = 7;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label9.Location = new Point(21, 149);
            label9.Name = "label9";
            label9.Size = new Size(54, 15);
            label9.TabIndex = 6;
            label9.Text = "Category";
            // 
            // cboSupplier
            // 
            cboSupplier.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cboSupplier.FormattingEnabled = true;
            cboSupplier.Location = new Point(21, 117);
            cboSupplier.Name = "cboSupplier";
            cboSupplier.Size = new Size(361, 29);
            cboSupplier.TabIndex = 5;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.CausesValidation = false;
            label7.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label7.Location = new Point(21, 99);
            label7.Name = "label7";
            label7.Size = new Size(51, 15);
            label7.TabIndex = 4;
            label7.Text = "Supplier";
            // 
            // txtProductName
            // 
            txtProductName.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtProductName.Location = new Point(21, 67);
            txtProductName.Name = "txtProductName";
            txtProductName.Size = new Size(361, 29);
            txtProductName.TabIndex = 2;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.Location = new Point(21, 49);
            label6.Name = "label6";
            label6.Size = new Size(82, 15);
            label6.TabIndex = 1;
            label6.Text = "Product name";
            // 
            // lblAddTitle
            // 
            lblAddTitle.AutoSize = true;
            lblAddTitle.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblAddTitle.Location = new Point(22, 9);
            lblAddTitle.Name = "lblAddTitle";
            lblAddTitle.Size = new Size(147, 25);
            lblAddTitle.TabIndex = 0;
            lblAddTitle.Text = "ADD PRODUCT";
            // 
            // pnlRestock
            // 
            pnlRestock.BackColor = Color.OrangeRed;
            pnlRestock.Controls.Add(panel8);
            pnlRestock.Location = new Point(859, 201);
            pnlRestock.Name = "pnlRestock";
            pnlRestock.Size = new Size(375, 382);
            pnlRestock.TabIndex = 3;
            // 
            // panel8
            // 
            panel8.BackColor = Color.White;
            panel8.Controls.Add(btnConfirmRestock);
            panel8.Controls.Add(btnCancelRestock);
            panel8.Controls.Add(lblRsAfter);
            panel8.Controls.Add(dtpRsDate);
            panel8.Controls.Add(label22);
            panel8.Controls.Add(txtRsCost);
            panel8.Controls.Add(label21);
            panel8.Controls.Add(txtRsQty);
            panel8.Controls.Add(label20);
            panel8.Controls.Add(label19);
            panel8.Controls.Add(txtRsReorder);
            panel8.Controls.Add(txtRsStock);
            panel8.Controls.Add(label18);
            panel8.Controls.Add(txtRsProduct);
            panel8.Controls.Add(label17);
            panel8.Controls.Add(label16);
            panel8.Location = new Point(15, 14);
            panel8.Name = "panel8";
            panel8.Size = new Size(347, 354);
            panel8.TabIndex = 0;
            panel8.Paint += panel8_Paint;
            // 
            // btnConfirmRestock
            // 
            btnConfirmRestock.BackColor = Color.FromArgb(128, 128, 255);
            btnConfirmRestock.FlatStyle = FlatStyle.Flat;
            btnConfirmRestock.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnConfirmRestock.Location = new Point(177, 297);
            btnConfirmRestock.Name = "btnConfirmRestock";
            btnConfirmRestock.Size = new Size(151, 39);
            btnConfirmRestock.TabIndex = 22;
            btnConfirmRestock.Text = "Confirm Restock";
            btnConfirmRestock.UseVisualStyleBackColor = false;
            // 
            // btnCancelRestock
            // 
            btnCancelRestock.BackColor = Color.FromArgb(255, 128, 128);
            btnCancelRestock.FlatStyle = FlatStyle.Flat;
            btnCancelRestock.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnCancelRestock.Location = new Point(96, 297);
            btnCancelRestock.Name = "btnCancelRestock";
            btnCancelRestock.Size = new Size(75, 39);
            btnCancelRestock.TabIndex = 21;
            btnCancelRestock.Text = "Cancel";
            btnCancelRestock.UseVisualStyleBackColor = false;
            // 
            // lblRsAfter
            // 
            lblRsAfter.AutoSize = true;
            lblRsAfter.Location = new Point(18, 271);
            lblRsAfter.Name = "lblRsAfter";
            lblRsAfter.Size = new Size(116, 15);
            lblRsAfter.TabIndex = 13;
            lblRsAfter.Text = "Stock after restock: 0";
            // 
            // dtpRsDate
            // 
            dtpRsDate.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dtpRsDate.Location = new Point(18, 239);
            dtpRsDate.Name = "dtpRsDate";
            dtpRsDate.Size = new Size(310, 29);
            dtpRsDate.TabIndex = 12;
            // 
            // label22
            // 
            label22.AutoSize = true;
            label22.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label22.Location = new Point(18, 221);
            label22.Name = "label22";
            label22.Size = new Size(82, 15);
            label22.TabIndex = 11;
            label22.Text = "Date Received";
            // 
            // txtRsCost
            // 
            txtRsCost.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtRsCost.Location = new Point(177, 189);
            txtRsCost.Name = "txtRsCost";
            txtRsCost.Size = new Size(151, 29);
            txtRsCost.TabIndex = 10;
            // 
            // label21
            // 
            label21.AutoSize = true;
            label21.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label21.Location = new Point(177, 173);
            label21.Name = "label21";
            label21.Size = new Size(74, 15);
            label21.TabIndex = 9;
            label21.Text = "Cost per unit";
            // 
            // txtRsQty
            // 
            txtRsQty.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtRsQty.Location = new Point(18, 189);
            txtRsQty.Name = "txtRsQty";
            txtRsQty.Size = new Size(151, 29);
            txtRsQty.TabIndex = 8;
            // 
            // label20
            // 
            label20.AutoSize = true;
            label20.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label20.Location = new Point(18, 171);
            label20.Name = "label20";
            label20.Size = new Size(103, 15);
            label20.TabIndex = 7;
            label20.Text = "Quantity Received";
            // 
            // label19
            // 
            label19.AutoSize = true;
            label19.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label19.Location = new Point(177, 122);
            label19.Name = "label19";
            label19.Size = new Size(78, 15);
            label19.TabIndex = 6;
            label19.Text = "Reorder Level";
            // 
            // txtRsReorder
            // 
            txtRsReorder.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtRsReorder.Location = new Point(177, 140);
            txtRsReorder.Name = "txtRsReorder";
            txtRsReorder.Size = new Size(151, 29);
            txtRsReorder.TabIndex = 5;
            // 
            // txtRsStock
            // 
            txtRsStock.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtRsStock.Location = new Point(18, 140);
            txtRsStock.Name = "txtRsStock";
            txtRsStock.Size = new Size(151, 29);
            txtRsStock.TabIndex = 4;
            // 
            // label18
            // 
            label18.AutoSize = true;
            label18.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label18.Location = new Point(18, 122);
            label18.Name = "label18";
            label18.Size = new Size(79, 15);
            label18.TabIndex = 3;
            label18.Text = "Current Stock";
            // 
            // txtRsProduct
            // 
            txtRsProduct.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtRsProduct.Location = new Point(18, 89);
            txtRsProduct.Name = "txtRsProduct";
            txtRsProduct.Size = new Size(310, 29);
            txtRsProduct.TabIndex = 2;
            txtRsProduct.TextChanged += textBox8_TextChanged;
            // 
            // label17
            // 
            label17.AutoSize = true;
            label17.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label17.Location = new Point(18, 71);
            label17.Name = "label17";
            label17.Size = new Size(49, 15);
            label17.TabIndex = 1;
            label17.Text = "Product";
            label17.Click += label17_Click;
            // 
            // label16
            // 
            label16.AutoSize = true;
            label16.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label16.Location = new Point(18, 20);
            label16.Name = "label16";
            label16.Size = new Size(93, 25);
            label16.TabIndex = 0;
            label16.Text = "RESTOCK";
            // 
            // txtUnitPrice
            // 
            txtUnitPrice.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtUnitPrice.Location = new Point(279, 367);
            txtUnitPrice.Name = "txtUnitPrice";
            txtUnitPrice.Size = new Size(105, 29);
            txtUnitPrice.TabIndex = 28;
            // 
            // frmProductManagement
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 192, 128);
            ClientSize = new Size(1350, 729);
            Controls.Add(pnlRestock);
            Controls.Add(pnlAddProduct);
            Controls.Add(btnDelete);
            Controls.Add(BtnRestock);
            Controls.Add(btnEdit);
            Controls.Add(btnAddProduct);
            Controls.Add(chkLowStockOnly);
            Controls.Add(cboAllCategories);
            Controls.Add(panel6);
            Controls.Add(panel3);
            Controls.Add(panel1);
            Controls.Add(label1);
            Controls.Add(panel2);
            Controls.Add(dgvMain);
            Controls.Add(txtSearch);
            Name = "frmProductManagement";
            Text = "frmProductManagement";
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvMain).EndInit();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            panel6.ResumeLayout(false);
            panel6.PerformLayout();
            pnlAddProduct.ResumeLayout(false);
            panel5.ResumeLayout(false);
            panel5.PerformLayout();
            pnlRestock.ResumeLayout(false);
            panel8.ResumeLayout(false);
            panel8.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel panel2;
        private PictureBox pictureBox1;
        private Label label2;
        private Button btnLogout;
        private Button btnProducts;
        private Button btnSuppliers;
        private Button btnDashboard;
        private Label label1;
        private DataGridView dgvMain;
        private TextBox txtSearch;
        private Button button6;
        private Panel panel1;
        private Panel panel3;
        private Panel panel6;
        private ComboBox cboAllCategories;
        private CheckBox chkLowStockOnly;
        private Button btnAddProduct;
        private Button btnEdit;
        private Button BtnRestock;
        private Button btnDelete;
        private Label label3;
        private Label label4;
        private Label label8;
        private Label lblProducts;
        private Label lblLowStock;
        private Label lblInventoryLevel;
        private Panel pnlAddProduct;
        private Panel panel5;
        private TextBox txtProductName;
        private Label label6;
        private Label lblAddTitle;
        private Label label7;
        private Label label9;
        private ComboBox cboSupplier;
        private ComboBox cboCategory;
        private TextBox txtCostPrice;
        private Label label10;
        private TextBox txtMarkup;
        private Label label11;
        private Label label14;
        private TextBox txtMargin;
        private Label label13;
        private TextBox txtSellingPrice;
        private Label label12;
        private Button btnSaveProduct;
        private Button btnCancelAddProduct;
        private TextBox txtReorderLevel;
        private Label label15;
        private TextBox txtOpeningStock;
        private Panel pnlRestock;
        private Panel panel8;
        private Label label16;
        private TextBox txtRsProduct;
        private Label label17;
        private Label label19;
        private TextBox txtRsReorder;
        private TextBox txtRsStock;
        private Label label18;
        private TextBox txtRsCost;
        private Label label21;
        private TextBox txtRsQty;
        private Label label20;
        private Label lblRsAfter;
        private DateTimePicker dtpRsDate;
        private Label label22;
        private Button btnConfirmRestock;
        private Button btnCancelRestock;
        private Button btnCategories;
        private Button btnTransactions;
        private Label label24;
        private Label label23;
        private Label label5;
        private TextBox txtUnitPieces;
        private ComboBox cboUnit;
        private ComboBox comboBox1;
        private TextBox txtUnitPrice;
    }
}