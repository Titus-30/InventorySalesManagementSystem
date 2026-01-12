namespace InventorySalesManagementSystem
{
    partial class SalesForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        // UI Controls
        private System.Windows.Forms.ComboBox cmbProducts;
        private System.Windows.Forms.TextBox txtQuantity;
        private System.Windows.Forms.TextBox txtAvailableStock;
        private System.Windows.Forms.Button btnRecordSale;
        private System.Windows.Forms.DataGridView dataGridViewSales;
        private System.Windows.Forms.Label lblSelectProduct;
        private System.Windows.Forms.Label lblAvailableStock;
        private System.Windows.Forms.Label lblQuantity;
        private System.Windows.Forms.Label lblSalesHistory;
        private System.Windows.Forms.Panel salesPanel;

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
            this.salesPanel = new System.Windows.Forms.Panel();
            this.btnRecordSale = new System.Windows.Forms.Button();
            this.txtQuantity = new System.Windows.Forms.TextBox();
            this.lblQuantity = new System.Windows.Forms.Label();
            this.txtAvailableStock = new System.Windows.Forms.TextBox();
            this.lblAvailableStock = new System.Windows.Forms.Label();
            this.cmbProducts = new System.Windows.Forms.ComboBox();
            this.lblSelectProduct = new System.Windows.Forms.Label();
            this.lblSalesHistory = new System.Windows.Forms.Label();
            this.dataGridViewSales = new System.Windows.Forms.DataGridView();
            this.salesPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewSales)).BeginInit();
            this.SuspendLayout();
            // 
            // salesPanel
            // 
            this.salesPanel.BackColor = System.Drawing.Color.White;
            this.salesPanel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.salesPanel.Controls.Add(this.btnRecordSale);
            this.salesPanel.Controls.Add(this.txtQuantity);
            this.salesPanel.Controls.Add(this.lblQuantity);
            this.salesPanel.Controls.Add(this.txtAvailableStock);
            this.salesPanel.Controls.Add(this.lblAvailableStock);
            this.salesPanel.Controls.Add(this.cmbProducts);
            this.salesPanel.Controls.Add(this.lblSelectProduct);
            this.salesPanel.Location = new System.Drawing.Point(20, 20);
            this.salesPanel.Name = "salesPanel";
            this.salesPanel.Size = new System.Drawing.Size(750, 120);
            this.salesPanel.TabIndex = 0;
            // 
            // btnRecordSale
            // 
            this.btnRecordSale.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(204)))), ((int)(((byte)(113)))));
            this.btnRecordSale.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRecordSale.FlatAppearance.BorderSize = 0;
            this.btnRecordSale.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRecordSale.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnRecordSale.ForeColor = System.Drawing.Color.White;
            this.btnRecordSale.Location = new System.Drawing.Point(350, 55);
            this.btnRecordSale.Name = "btnRecordSale";
            this.btnRecordSale.Size = new System.Drawing.Size(100, 30);
            this.btnRecordSale.TabIndex = 6;
            this.btnRecordSale.Text = "Record Sale";
            this.btnRecordSale.UseVisualStyleBackColor = false;
            this.btnRecordSale.Click += new System.EventHandler(this.BtnRecordSale_Click);
            // 
            // txtQuantity
            // 
            this.txtQuantity.Location = new System.Drawing.Point(120, 55);
            this.txtQuantity.Name = "txtQuantity";
            this.txtQuantity.Size = new System.Drawing.Size(100, 29);
            this.txtQuantity.TabIndex = 5;
            // 
            // lblQuantity
            // 
            this.lblQuantity.Location = new System.Drawing.Point(20, 55);
            this.lblQuantity.Name = "lblQuantity";
            this.lblQuantity.Size = new System.Drawing.Size(100, 20);
            this.lblQuantity.TabIndex = 4;
            this.lblQuantity.Text = "Quantity:";
            // 
            // txtAvailableStock
            // 
            this.txtAvailableStock.Location = new System.Drawing.Point(460, 20);
            this.txtAvailableStock.Name = "txtAvailableStock";
            this.txtAvailableStock.ReadOnly = true;
            this.txtAvailableStock.Size = new System.Drawing.Size(100, 29);
            this.txtAvailableStock.TabIndex = 3;
            // 
            // lblAvailableStock
            // 
            this.lblAvailableStock.Location = new System.Drawing.Point(350, 20);
            this.lblAvailableStock.Name = "lblAvailableStock";
            this.lblAvailableStock.Size = new System.Drawing.Size(100, 20);
            this.lblAvailableStock.TabIndex = 2;
            this.lblAvailableStock.Text = "Available Stock:";
            // 
            // cmbProducts
            // 
            this.cmbProducts.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbProducts.FormattingEnabled = true;
            this.cmbProducts.Location = new System.Drawing.Point(120, 20);
            this.cmbProducts.Name = "cmbProducts";
            this.cmbProducts.Size = new System.Drawing.Size(200, 31);
            this.cmbProducts.TabIndex = 1;
            this.cmbProducts.SelectedIndexChanged += new System.EventHandler(this.CmbProducts_SelectedIndexChanged);
            // 
            // lblSelectProduct
            // 
            this.lblSelectProduct.Location = new System.Drawing.Point(20, 20);
            this.lblSelectProduct.Name = "lblSelectProduct";
            this.lblSelectProduct.Size = new System.Drawing.Size(100, 20);
            this.lblSelectProduct.TabIndex = 0;
            this.lblSelectProduct.Text = "Select Product:";
            // 
            // lblSalesHistory
            // 
            this.lblSalesHistory.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblSalesHistory.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(73)))), ((int)(((byte)(94)))));
            this.lblSalesHistory.Location = new System.Drawing.Point(15, 153);
            this.lblSalesHistory.Name = "lblSalesHistory";
            this.lblSalesHistory.Size = new System.Drawing.Size(200, 34);
            this.lblSalesHistory.TabIndex = 1;
            this.lblSalesHistory.Text = "💰 Sales History";
            // 
            // dataGridViewSales
            // 
            this.dataGridViewSales.AllowUserToAddRows = false;
            this.dataGridViewSales.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridViewSales.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewSales.Location = new System.Drawing.Point(20, 190);
            this.dataGridViewSales.Name = "dataGridViewSales";
            this.dataGridViewSales.ReadOnly = true;
            this.dataGridViewSales.RowHeadersWidth = 62;
            this.dataGridViewSales.Size = new System.Drawing.Size(750, 350);
            this.dataGridViewSales.TabIndex = 2;
            // 
            // SalesForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 23F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(236)))), ((int)(((byte)(240)))), ((int)(((byte)(245)))));
            this.ClientSize = new System.Drawing.Size(800, 600);
            this.Controls.Add(this.dataGridViewSales);
            this.Controls.Add(this.lblSalesHistory);
            this.Controls.Add(this.salesPanel);
            this.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.Name = "SalesForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Sales Management - Inventory & Sales System";
            this.Load += new System.EventHandler(this.SalesForm_Load);
            this.salesPanel.ResumeLayout(false);
            this.salesPanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewSales)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion
    }
}