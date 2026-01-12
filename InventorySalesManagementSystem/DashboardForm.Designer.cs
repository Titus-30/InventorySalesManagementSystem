namespace InventorySalesManagementSystem
{
    partial class DashboardForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        // UI Controls
        private System.Windows.Forms.MenuStrip menuStrip;
        private System.Windows.Forms.ToolStripMenuItem fileMenu;
        private System.Windows.Forms.ToolStripMenuItem equipmentMenu;
        private System.Windows.Forms.ToolStripMenuItem transactionsMenu;
        private System.Windows.Forms.ToolStripMenuItem receivingMenu;
        private System.Windows.Forms.ToolStripMenuItem membersMenu;
        private System.Windows.Forms.ToolStripMenuItem reportsMenu;
        private System.Windows.Forms.ToolStripMenuItem usersMenu;
        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblWelcome;
        private System.Windows.Forms.Panel pnlStats;
        private System.Windows.Forms.Panel pnlProductCard;
        private System.Windows.Forms.Panel pnlSalesCard;
        private System.Windows.Forms.Panel pnlStockCard;
        private System.Windows.Forms.Label lblTotalProducts;
        private System.Windows.Forms.Label lblTotalProductsValue;
        private System.Windows.Forms.Label lblTotalSales;
        private System.Windows.Forms.Label lblTotalSalesValue;
        private System.Windows.Forms.Label lblLowStockAlert;
        private System.Windows.Forms.Label lblLowStockValue;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.Panel pnlLowStock;
        private System.Windows.Forms.Label lblLowStockTitle;
        private System.Windows.Forms.DataGridView dataGridViewLowStock;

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
            this.components = new System.ComponentModel.Container();
            this.menuStrip = new System.Windows.Forms.MenuStrip();
            this.fileMenu = new System.Windows.Forms.ToolStripMenuItem();
            this.equipmentMenu = new System.Windows.Forms.ToolStripMenuItem();
            this.transactionsMenu = new System.Windows.Forms.ToolStripMenuItem();
            this.receivingMenu = new System.Windows.Forms.ToolStripMenuItem();
            this.membersMenu = new System.Windows.Forms.ToolStripMenuItem();
            this.reportsMenu = new System.Windows.Forms.ToolStripMenuItem();
            this.usersMenu = new System.Windows.Forms.ToolStripMenuItem();
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.lblWelcome = new System.Windows.Forms.Label();
            this.pnlStats = new System.Windows.Forms.Panel();
            this.pnlStockCard = new System.Windows.Forms.Panel();
            this.lblLowStockValue = new System.Windows.Forms.Label();
            this.lblLowStockAlert = new System.Windows.Forms.Label();
            this.pnlSalesCard = new System.Windows.Forms.Panel();
            this.lblTotalSalesValue = new System.Windows.Forms.Label();
            this.lblTotalSales = new System.Windows.Forms.Label();
            this.pnlProductCard = new System.Windows.Forms.Panel();
            this.lblTotalProductsValue = new System.Windows.Forms.Label();
            this.lblTotalProducts = new System.Windows.Forms.Label();
            this.pnlLowStock = new System.Windows.Forms.Panel();
            this.dataGridViewLowStock = new System.Windows.Forms.DataGridView();
            this.lblLowStockTitle = new System.Windows.Forms.Label();
            this.menuStrip.SuspendLayout();
            this.pnlHeader.SuspendLayout();
            this.pnlStats.SuspendLayout();
            this.pnlStockCard.SuspendLayout();
            this.pnlSalesCard.SuspendLayout();
            this.pnlProductCard.SuspendLayout();
            this.pnlLowStock.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewLowStock)).BeginInit();
            this.SuspendLayout();
            // 
            // menuStrip
            // 
            this.menuStrip.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(128)))), ((int)(((byte)(185)))));
            this.menuStrip.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.menuStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.fileMenu,
            this.equipmentMenu,
            this.transactionsMenu,
            this.receivingMenu,
            this.membersMenu,
            this.reportsMenu,
            this.usersMenu});
            this.menuStrip.Location = new System.Drawing.Point(0, 0);
            this.menuStrip.Name = "menuStrip";
            this.menuStrip.Padding = new System.Windows.Forms.Padding(8, 4, 0, 4);
            this.menuStrip.Size = new System.Drawing.Size(1284, 31);
            this.menuStrip.TabIndex = 0;
            // 
            // fileMenu
            // 
            this.fileMenu.ForeColor = System.Drawing.Color.White;
            this.fileMenu.Name = "fileMenu";
            this.fileMenu.Size = new System.Drawing.Size(45, 23);
            this.fileMenu.Text = "File";
            // 
            // equipmentMenu
            // 
            this.equipmentMenu.ForeColor = System.Drawing.Color.White;
            this.equipmentMenu.Name = "equipmentMenu";
            this.equipmentMenu.Size = new System.Drawing.Size(95, 23);
            this.equipmentMenu.Text = "Equipment";
            // 
            // transactionsMenu
            // 
            this.transactionsMenu.ForeColor = System.Drawing.Color.White;
            this.transactionsMenu.Name = "transactionsMenu";
            this.transactionsMenu.Size = new System.Drawing.Size(108, 23);
            this.transactionsMenu.Text = "Transactions";
            // 
            // receivingMenu
            // 
            this.receivingMenu.ForeColor = System.Drawing.Color.White;
            this.receivingMenu.Name = "receivingMenu";
            this.receivingMenu.Size = new System.Drawing.Size(88, 23);
            this.receivingMenu.Text = "Receiving";
            // 
            // membersMenu
            // 
            this.membersMenu.ForeColor = System.Drawing.Color.White;
            this.membersMenu.Name = "membersMenu";
            this.membersMenu.Size = new System.Drawing.Size(85, 23);
            this.membersMenu.Text = "Members";
            // 
            // reportsMenu
            // 
            this.reportsMenu.ForeColor = System.Drawing.Color.White;
            this.reportsMenu.Name = "reportsMenu";
            this.reportsMenu.Size = new System.Drawing.Size(72, 23);
            this.reportsMenu.Text = "Reports";
            // 
            // usersMenu
            // 
            this.usersMenu.ForeColor = System.Drawing.Color.White;
            this.usersMenu.Name = "usersMenu";
            this.usersMenu.Size = new System.Drawing.Size(57, 23);
            this.usersMenu.Text = "Users";
            // 
            // pnlHeader
            // 
            this.pnlHeader.BackColor = System.Drawing.Color.White;
            this.pnlHeader.Controls.Add(this.btnRefresh);
            this.pnlHeader.Controls.Add(this.lblWelcome);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Location = new System.Drawing.Point(0, 31);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Padding = new System.Windows.Forms.Padding(30, 20, 30, 20);
            this.pnlHeader.Size = new System.Drawing.Size(1284, 80);
            this.pnlHeader.TabIndex = 1;
            // 
            // btnRefresh
            // 
            this.btnRefresh.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnRefresh.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(128)))), ((int)(((byte)(185)))));
            this.btnRefresh.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRefresh.FlatAppearance.BorderSize = 0;
            this.btnRefresh.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRefresh.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnRefresh.ForeColor = System.Drawing.Color.White;
            this.btnRefresh.Location = new System.Drawing.Point(1134, 20);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(120, 40);
            this.btnRefresh.TabIndex = 1;
            this.btnRefresh.Text = "🔄 REFRESH";
            this.btnRefresh.UseVisualStyleBackColor = false;
            // 
            // lblWelcome
            // 
            this.lblWelcome.AutoSize = true;
            this.lblWelcome.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            this.lblWelcome.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(73)))), ((int)(((byte)(94)))));
            this.lblWelcome.Location = new System.Drawing.Point(30, 20);
            this.lblWelcome.Name = "lblWelcome";
            this.lblWelcome.Size = new System.Drawing.Size(289, 37);
            this.lblWelcome.TabIndex = 0;
            this.lblWelcome.Text = "Welcome, Username!";
            // 
            // pnlStats
            // 
            this.pnlStats.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(236)))), ((int)(((byte)(240)))), ((int)(((byte)(245)))));
            this.pnlStats.Controls.Add(this.pnlStockCard);
            this.pnlStats.Controls.Add(this.pnlSalesCard);
            this.pnlStats.Controls.Add(this.pnlProductCard);
            this.pnlStats.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlStats.Location = new System.Drawing.Point(0, 111);
            this.pnlStats.Name = "pnlStats";
            this.pnlStats.Padding = new System.Windows.Forms.Padding(30, 20, 30, 20);
            this.pnlStats.Size = new System.Drawing.Size(1284, 160);
            this.pnlStats.TabIndex = 2;
            // 
            // pnlStockCard
            // 
            this.pnlStockCard.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(76)))), ((int)(((byte)(60)))));
            this.pnlStockCard.Controls.Add(this.lblLowStockValue);
            this.pnlStockCard.Controls.Add(this.lblLowStockAlert);
            this.pnlStockCard.Location = new System.Drawing.Point(854, 20);
            this.pnlStockCard.Name = "pnlStockCard";
            this.pnlStockCard.Padding = new System.Windows.Forms.Padding(20);
            this.pnlStockCard.Size = new System.Drawing.Size(380, 120);
            this.pnlStockCard.TabIndex = 2;
            // 
            // lblLowStockValue
            // 
            this.lblLowStockValue.Font = new System.Drawing.Font("Segoe UI", 28F, System.Drawing.FontStyle.Bold);
            this.lblLowStockValue.ForeColor = System.Drawing.Color.White;
            this.lblLowStockValue.Location = new System.Drawing.Point(20, 50);
            this.lblLowStockValue.Name = "lblLowStockValue";
            this.lblLowStockValue.Size = new System.Drawing.Size(340, 50);
            this.lblLowStockValue.TabIndex = 1;
            this.lblLowStockValue.Text = "0";
            // 
            // lblLowStockAlert
            // 
            this.lblLowStockAlert.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblLowStockAlert.ForeColor = System.Drawing.Color.White;
            this.lblLowStockAlert.Location = new System.Drawing.Point(20, 20);
            this.lblLowStockAlert.Name = "lblLowStockAlert";
            this.lblLowStockAlert.Size = new System.Drawing.Size(340, 25);
            this.lblLowStockAlert.TabIndex = 0;
            this.lblLowStockAlert.Text = "⚠️ LOW STOCK ALERT";
            // 
            // pnlSalesCard
            // 
            this.pnlSalesCard.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(204)))), ((int)(((byte)(113)))));
            this.pnlSalesCard.Controls.Add(this.lblTotalSalesValue);
            this.pnlSalesCard.Controls.Add(this.lblTotalSales);
            this.pnlSalesCard.Location = new System.Drawing.Point(442, 20);
            this.pnlSalesCard.Name = "pnlSalesCard";
            this.pnlSalesCard.Padding = new System.Windows.Forms.Padding(20);
            this.pnlSalesCard.Size = new System.Drawing.Size(380, 120);
            this.pnlSalesCard.TabIndex = 1;
            // 
            // lblTotalSalesValue
            // 
            this.lblTotalSalesValue.Font = new System.Drawing.Font("Segoe UI", 28F, System.Drawing.FontStyle.Bold);
            this.lblTotalSalesValue.ForeColor = System.Drawing.Color.White;
            this.lblTotalSalesValue.Location = new System.Drawing.Point(20, 50);
            this.lblTotalSalesValue.Name = "lblTotalSalesValue";
            this.lblTotalSalesValue.Size = new System.Drawing.Size(340, 50);
            this.lblTotalSalesValue.TabIndex = 1;
            this.lblTotalSalesValue.Text = "$0.00";
            // 
            // lblTotalSales
            // 
            this.lblTotalSales.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblTotalSales.ForeColor = System.Drawing.Color.White;
            this.lblTotalSales.Location = new System.Drawing.Point(20, 20);
            this.lblTotalSales.Name = "lblTotalSales";
            this.lblTotalSales.Size = new System.Drawing.Size(340, 25);
            this.lblTotalSales.TabIndex = 0;
            this.lblTotalSales.Text = "💰 TOTAL SALES TODAY";
            // 
            // pnlProductCard
            // 
            this.pnlProductCard.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(128)))), ((int)(((byte)(185)))));
            this.pnlProductCard.Controls.Add(this.lblTotalProductsValue);
            this.pnlProductCard.Controls.Add(this.lblTotalProducts);
            this.pnlProductCard.Location = new System.Drawing.Point(30, 20);
            this.pnlProductCard.Name = "pnlProductCard";
            this.pnlProductCard.Padding = new System.Windows.Forms.Padding(20);
            this.pnlProductCard.Size = new System.Drawing.Size(380, 120);
            this.pnlProductCard.TabIndex = 0;
            // 
            // lblTotalProductsValue
            // 
            this.lblTotalProductsValue.Font = new System.Drawing.Font("Segoe UI", 28F, System.Drawing.FontStyle.Bold);
            this.lblTotalProductsValue.ForeColor = System.Drawing.Color.White;
            this.lblTotalProductsValue.Location = new System.Drawing.Point(20, 50);
            this.lblTotalProductsValue.Name = "lblTotalProductsValue";
            this.lblTotalProductsValue.Size = new System.Drawing.Size(340, 50);
            this.lblTotalProductsValue.TabIndex = 1;
            this.lblTotalProductsValue.Text = "0";
            // 
            // lblTotalProducts
            // 
            this.lblTotalProducts.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblTotalProducts.ForeColor = System.Drawing.Color.White;
            this.lblTotalProducts.Location = new System.Drawing.Point(20, 20);
            this.lblTotalProducts.Name = "lblTotalProducts";
            this.lblTotalProducts.Size = new System.Drawing.Size(340, 25);
            this.lblTotalProducts.TabIndex = 0;
            this.lblTotalProducts.Text = "📦 TOTAL PRODUCTS";
            // 
            // pnlLowStock
            // 
            this.pnlLowStock.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(236)))), ((int)(((byte)(240)))), ((int)(((byte)(245)))));
            this.pnlLowStock.Controls.Add(this.dataGridViewLowStock);
            this.pnlLowStock.Controls.Add(this.lblLowStockTitle);
            this.pnlLowStock.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlLowStock.Location = new System.Drawing.Point(0, 271);
            this.pnlLowStock.Name = "pnlLowStock";
            this.pnlLowStock.Padding = new System.Windows.Forms.Padding(30, 20, 30, 30);
            this.pnlLowStock.Size = new System.Drawing.Size(1284, 390);
            this.pnlLowStock.TabIndex = 3;
            // 
            // dataGridViewLowStock
            // 
            this.dataGridViewLowStock.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridViewLowStock.BackgroundColor = System.Drawing.Color.White;
            this.dataGridViewLowStock.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dataGridViewLowStock.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewLowStock.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dataGridViewLowStock.Location = new System.Drawing.Point(30, 60);
            this.dataGridViewLowStock.Name = "dataGridViewLowStock";
            this.dataGridViewLowStock.ReadOnly = true;
            this.dataGridViewLowStock.RowTemplate.Height = 35;
            this.dataGridViewLowStock.Size = new System.Drawing.Size(1224, 300);
            this.dataGridViewLowStock.TabIndex = 1;
            // 
            // lblLowStockTitle
            // 
            this.lblLowStockTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblLowStockTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblLowStockTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(73)))), ((int)(((byte)(94)))));
            this.lblLowStockTitle.Location = new System.Drawing.Point(30, 20);
            this.lblLowStockTitle.Name = "lblLowStockTitle";
            this.lblLowStockTitle.Size = new System.Drawing.Size(1224, 40);
            this.lblLowStockTitle.TabIndex = 0;
            this.lblLowStockTitle.Text = "📊 Low Stock Products";
            // 
            // DashboardForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(236)))), ((int)(((byte)(240)))), ((int)(((byte)(245)))));
            this.ClientSize = new System.Drawing.Size(1284, 661);
            this.Controls.Add(this.pnlLowStock);
            this.Controls.Add(this.pnlStats);
            this.Controls.Add(this.pnlHeader);
            this.Controls.Add(this.menuStrip);
            this.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.MainMenuStrip = this.menuStrip;
            this.MinimumSize = new System.Drawing.Size(1100, 650);
            this.Name = "DashboardForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Dashboard - Inventory & Sales Management System";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.DashboardForm_Load);
            this.menuStrip.ResumeLayout(false);
            this.menuStrip.PerformLayout();
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.pnlStats.ResumeLayout(false);
            this.pnlStockCard.ResumeLayout(false);
            this.pnlSalesCard.ResumeLayout(false);
            this.pnlProductCard.ResumeLayout(false);
            this.pnlLowStock.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewLowStock)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
    }
}