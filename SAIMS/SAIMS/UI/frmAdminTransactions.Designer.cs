namespace SAIMS.UI
{
    partial class frmAdminTransactions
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmAdminTransactions));
            panel2 = new Panel();
            btnInventory = new Button();
            btnCategories = new Button();
            pictureBox1 = new PictureBox();
            label2 = new Label();
            btnLogout = new Button();
            btnTransactions = new Button();
            btnSuppliers = new Button();
            btnDashboard = new Button();
            label10 = new Label();
            panel1 = new Panel();
            lblCount = new Label();
            label3 = new Label();
            panel3 = new Panel();
            lblSales = new Label();
            label4 = new Label();
            panel6 = new Panel();
            lblVat = new Label();
            label8 = new Label();
            dtpFrom = new DateTimePicker();
            dtpTo = new DateTimePicker();
            cboCashier = new ComboBox();
            txtSearch = new TextBox();
            btnViewReceipt = new Button();
            dgvTransactions = new DataGridView();
            label1 = new Label();
            label5 = new Label();
            label6 = new Label();
            label7 = new Label();
            panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            panel1.SuspendLayout();
            panel3.SuspendLayout();
            panel6.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvTransactions).BeginInit();
            SuspendLayout();
            // 
            // panel2
            // 
            panel2.BackColor = Color.OrangeRed;
            panel2.Controls.Add(btnInventory);
            panel2.Controls.Add(btnCategories);
            panel2.Controls.Add(pictureBox1);
            panel2.Controls.Add(label2);
            panel2.Controls.Add(btnLogout);
            panel2.Controls.Add(btnTransactions);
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
            // btnInventory
            // 
            btnInventory.BackColor = Color.OrangeRed;
            btnInventory.FlatStyle = FlatStyle.Flat;
            btnInventory.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold);
            btnInventory.Location = new Point(39, 354);
            btnInventory.Margin = new Padding(3, 2, 3, 2);
            btnInventory.Name = "btnInventory";
            btnInventory.Size = new Size(245, 47);
            btnInventory.TabIndex = 10;
            btnInventory.Text = "PRODUCT INVENTORY";
            btnInventory.UseVisualStyleBackColor = false;
            btnInventory.Click += btnInventory_Click_1;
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
            btnCategories.Click += btnCategories_Click_1;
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
            // btnTransactions
            // 
            btnTransactions.BackColor = Color.OrangeRed;
            btnTransactions.FlatStyle = FlatStyle.Flat;
            btnTransactions.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold);
            btnTransactions.Location = new Point(39, 405);
            btnTransactions.Margin = new Padding(3, 2, 3, 2);
            btnTransactions.Name = "btnTransactions";
            btnTransactions.Size = new Size(245, 47);
            btnTransactions.TabIndex = 3;
            btnTransactions.Text = "TRANSACTIONS";
            btnTransactions.UseVisualStyleBackColor = false;
            btnTransactions.Click += btnTransactions_Click;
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
            label10.Location = new Point(359, 22);
            label10.Name = "label10";
            label10.Size = new Size(329, 37);
            label10.TabIndex = 8;
            label10.Text = "TRANSACTION HISTORY";
            // 
            // panel1
            // 
            panel1.BackColor = Color.White;
            panel1.Controls.Add(lblCount);
            panel1.Controls.Add(label3);
            panel1.Location = new Point(359, 81);
            panel1.Name = "panel1";
            panel1.Size = new Size(311, 118);
            panel1.TabIndex = 29;
            // 
            // lblCount
            // 
            lblCount.AutoSize = true;
            lblCount.Font = new Font("Segoe UI", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblCount.Location = new Point(19, 46);
            lblCount.Name = "lblCount";
            lblCount.Size = new Size(33, 37);
            lblCount.TabIndex = 1;
            lblCount.Text = "0";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.Location = new Point(16, 16);
            label3.Name = "label3";
            label3.Size = new Size(96, 21);
            label3.TabIndex = 0;
            label3.Text = "Transactions";
            // 
            // panel3
            // 
            panel3.BackColor = Color.White;
            panel3.Controls.Add(lblSales);
            panel3.Controls.Add(label4);
            panel3.Location = new Point(676, 81);
            panel3.Name = "panel3";
            panel3.Size = new Size(307, 118);
            panel3.TabIndex = 30;
            // 
            // lblSales
            // 
            lblSales.AutoSize = true;
            lblSales.Font = new Font("Segoe UI", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblSales.Location = new Point(18, 46);
            lblSales.Name = "lblSales";
            lblSales.Size = new Size(33, 37);
            lblSales.TabIndex = 2;
            lblSales.Text = "0";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.Location = new Point(18, 16);
            label4.Name = "label4";
            label4.Size = new Size(82, 21);
            label4.TabIndex = 0;
            label4.Text = "Total Sales";
            // 
            // panel6
            // 
            panel6.BackColor = Color.White;
            panel6.Controls.Add(lblVat);
            panel6.Controls.Add(label8);
            panel6.Location = new Point(989, 81);
            panel6.Name = "panel6";
            panel6.Size = new Size(301, 118);
            panel6.TabIndex = 31;
            // 
            // lblVat
            // 
            lblVat.AutoSize = true;
            lblVat.Font = new Font("Segoe UI", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblVat.Location = new Point(19, 46);
            lblVat.Name = "lblVat";
            lblVat.Size = new Size(33, 37);
            lblVat.TabIndex = 2;
            lblVat.Text = "0";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label8.Location = new Point(19, 16);
            label8.Name = "label8";
            label8.Size = new Size(154, 21);
            label8.TabIndex = 0;
            label8.Text = "VAT included in sales";
            // 
            // dtpFrom
            // 
            dtpFrom.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dtpFrom.Location = new Point(359, 225);
            dtpFrom.Name = "dtpFrom";
            dtpFrom.Size = new Size(200, 29);
            dtpFrom.TabIndex = 32;
            // 
            // dtpTo
            // 
            dtpTo.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dtpTo.Location = new Point(576, 225);
            dtpTo.Name = "dtpTo";
            dtpTo.Size = new Size(200, 29);
            dtpTo.TabIndex = 33;
            // 
            // cboCashier
            // 
            cboCashier.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cboCashier.FormattingEnabled = true;
            cboCashier.Location = new Point(799, 225);
            cboCashier.Name = "cboCashier";
            cboCashier.Size = new Size(121, 29);
            cboCashier.TabIndex = 34;
            // 
            // txtSearch
            // 
            txtSearch.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtSearch.Location = new Point(941, 225);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(152, 29);
            txtSearch.TabIndex = 35;
            // 
            // btnViewReceipt
            // 
            btnViewReceipt.BackColor = Color.FromArgb(128, 128, 255);
            btnViewReceipt.FlatStyle = FlatStyle.Flat;
            btnViewReceipt.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnViewReceipt.Location = new Point(1165, 225);
            btnViewReceipt.Name = "btnViewReceipt";
            btnViewReceipt.Size = new Size(125, 29);
            btnViewReceipt.TabIndex = 36;
            btnViewReceipt.Text = "View Receipt";
            btnViewReceipt.UseVisualStyleBackColor = false;
            // 
            // dgvTransactions
            // 
            dgvTransactions.BackgroundColor = Color.White;
            dgvTransactions.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvTransactions.Location = new Point(359, 269);
            dgvTransactions.Name = "dgvTransactions";
            dgvTransactions.Size = new Size(931, 424);
            dgvTransactions.TabIndex = 37;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(359, 207);
            label1.Name = "label1";
            label1.Size = new Size(35, 15);
            label1.TabIndex = 38;
            label1.Text = "From";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.Location = new Point(576, 207);
            label5.Name = "label5";
            label5.Size = new Size(20, 15);
            label5.TabIndex = 39;
            label5.Text = "To";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.Location = new Point(799, 207);
            label6.Name = "label6";
            label6.Size = new Size(45, 15);
            label6.TabIndex = 40;
            label6.Text = "Cashier";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label7.Location = new Point(941, 207);
            label7.Name = "label7";
            label7.Size = new Size(43, 15);
            label7.TabIndex = 41;
            label7.Text = "Search";
            // 
            // frmAdminTransactions
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 192, 128);
            ClientSize = new Size(1350, 729);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label1);
            Controls.Add(dgvTransactions);
            Controls.Add(btnViewReceipt);
            Controls.Add(txtSearch);
            Controls.Add(cboCashier);
            Controls.Add(dtpTo);
            Controls.Add(dtpFrom);
            Controls.Add(panel6);
            Controls.Add(panel3);
            Controls.Add(panel1);
            Controls.Add(label10);
            Controls.Add(panel2);
            Name = "frmAdminTransactions";
            Text = "frmAdminTransactions";
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            panel6.ResumeLayout(false);
            panel6.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvTransactions).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel panel2;
        private Button btnInventory;
        private Button btnCategories;
        private PictureBox pictureBox1;
        private Label label2;
        private Button btnLogout;
        private Button btnTransactions;
        private Button btnSuppliers;
        private Button btnDashboard;
        private Label label10;
        private Panel panel1;
        private Label lblCount;
        private Label label3;
        private Panel panel3;
        private Label lblSales;
        private Label label4;
        private Panel panel6;
        private Label lblVat;
        private Label label8;
        private DateTimePicker dtpFrom;
        private DateTimePicker dtpTo;
        private ComboBox cboCashier;
        private TextBox txtSearch;
        private Button btnViewReceipt;
        private DataGridView dgvTransactions;
        private Label label1;
        private Label label5;
        private Label label6;
        private Label label7;
    }
}