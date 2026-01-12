namespace InventorySalesManagementSystem
{
    partial class ReceivingForm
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
            this.groupBoxReceipt = new System.Windows.Forms.GroupBox();
            this.lblTotalCost = new System.Windows.Forms.Label();
            this.lblReceiptId = new System.Windows.Forms.Label();
            this.cmbSupplier = new System.Windows.Forms.ComboBox();
            this.lblSupplier = new System.Windows.Forms.Label();
            this.groupBoxLineItem = new System.Windows.Forms.GroupBox();
            this.txtUnitCost = new System.Windows.Forms.TextBox();
            this.lblUnitCost = new System.Windows.Forms.Label();
            this.txtQuantity = new System.Windows.Forms.TextBox();
            this.lblQuantity = new System.Windows.Forms.Label();
            this.cmbGear = new System.Windows.Forms.ComboBox();
            this.lblGear = new System.Windows.Forms.Label();
            this.btnAddLine = new System.Windows.Forms.Button();
            this.dataGridView = new System.Windows.Forms.DataGridView();
            this.groupBoxActions = new System.Windows.Forms.GroupBox();
            this.btnCancel = new System.Windows.Forms.Button();
            this.btnComplete = new System.Windows.Forms.Button();
            this.btnRemoveLine = new System.Windows.Forms.Button();
            this.lblTitle = new System.Windows.Forms.Label();
            this.groupBoxReceipt.SuspendLayout();
            this.groupBoxLineItem.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView)).BeginInit();
            this.groupBoxActions.SuspendLayout();
            this.SuspendLayout();
            // 
            // groupBoxReceipt
            // 
            this.groupBoxReceipt.Controls.Add(this.lblTotalCost);
            this.groupBoxReceipt.Controls.Add(this.lblReceiptId);
            this.groupBoxReceipt.Controls.Add(this.cmbSupplier);
            this.groupBoxReceipt.Controls.Add(this.lblSupplier);
            this.groupBoxReceipt.Location = new System.Drawing.Point(12, 50);
            this.groupBoxReceipt.Name = "groupBoxReceipt";
            this.groupBoxReceipt.Size = new System.Drawing.Size(760, 80);
            this.groupBoxReceipt.TabIndex = 0;
            this.groupBoxReceipt.TabStop = false;
            this.groupBoxReceipt.Text = "Receipt Information";
            // 
            // lblTotalCost
            // 
            this.lblTotalCost.AutoSize = true;
            this.lblTotalCost.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotalCost.ForeColor = System.Drawing.Color.Green;
            this.lblTotalCost.Location = new System.Drawing.Point(400, 50);
            this.lblTotalCost.Name = "lblTotalCost";
            this.lblTotalCost.Size = new System.Drawing.Size(90, 17);
            this.lblTotalCost.TabIndex = 3;
            this.lblTotalCost.Text = "Total Cost: $0";
            // 
            // lblReceiptId
            // 
            this.lblReceiptId.AutoSize = true;
            this.lblReceiptId.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblReceiptId.Location = new System.Drawing.Point(20, 50);
            this.lblReceiptId.Name = "lblReceiptId";
            this.lblReceiptId.Size = new System.Drawing.Size(80, 15);
            this.lblReceiptId.TabIndex = 2;
            this.lblReceiptId.Text = "Receipt ID: 0";
            // 
            // cmbSupplier
            // 
            this.cmbSupplier.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbSupplier.FormattingEnabled = true;
            this.cmbSupplier.Location = new System.Drawing.Point(100, 25);
            this.cmbSupplier.Name = "cmbSupplier";
            this.cmbSupplier.Size = new System.Drawing.Size(300, 21);
            this.cmbSupplier.TabIndex = 1;
            // 
            // lblSupplier
            // 
            this.lblSupplier.AutoSize = true;
            this.lblSupplier.Location = new System.Drawing.Point(20, 28);
            this.lblSupplier.Name = "lblSupplier";
            this.lblSupplier.Size = new System.Drawing.Size(45, 13);
            this.lblSupplier.TabIndex = 0;
            this.lblSupplier.Text = "Supplier";
            // 
            // groupBoxLineItem
            // 
            this.groupBoxLineItem.Controls.Add(this.txtUnitCost);
            this.groupBoxLineItem.Controls.Add(this.lblUnitCost);
            this.groupBoxLineItem.Controls.Add(this.txtQuantity);
            this.groupBoxLineItem.Controls.Add(this.lblQuantity);
            this.groupBoxLineItem.Controls.Add(this.cmbGear);
            this.groupBoxLineItem.Controls.Add(this.lblGear);
            this.groupBoxLineItem.Controls.Add(this.btnAddLine);
            this.groupBoxLineItem.Location = new System.Drawing.Point(12, 150);
            this.groupBoxLineItem.Name = "groupBoxLineItem";
            this.groupBoxLineItem.Size = new System.Drawing.Size(760, 80);
            this.groupBoxLineItem.TabIndex = 1;
            this.groupBoxLineItem.TabStop = false;
            this.groupBoxLineItem.Text = "Add Line Item";
            // 
            // txtUnitCost
            // 
            this.txtUnitCost.Location = new System.Drawing.Point(500, 25);
            this.txtUnitCost.Name = "txtUnitCost";
            this.txtUnitCost.Size = new System.Drawing.Size(100, 20);
            this.txtUnitCost.TabIndex = 4;
            // 
            // lblUnitCost
            // 
            this.lblUnitCost.AutoSize = true;
            this.lblUnitCost.Location = new System.Drawing.Point(450, 28);
            this.lblUnitCost.Name = "lblUnitCost";
            this.lblUnitCost.Size = new System.Drawing.Size(50, 13);
            this.lblUnitCost.TabIndex = 3;
            this.lblUnitCost.Text = "Unit Cost";
            // 
            // txtQuantity
            // 
            this.txtQuantity.Location = new System.Drawing.Point(350, 25);
            this.txtQuantity.Name = "txtQuantity";
            this.txtQuantity.Size = new System.Drawing.Size(80, 20);
            this.txtQuantity.TabIndex = 2;
            // 
            // lblQuantity
            // 
            this.lblQuantity.AutoSize = true;
            this.lblQuantity.Location = new System.Drawing.Point(300, 28);
            this.lblQuantity.Name = "lblQuantity";
            this.lblQuantity.Size = new System.Drawing.Size(46, 13);
            this.lblQuantity.TabIndex = 1;
            this.lblQuantity.Text = "Quantity";
            // 
            // cmbGear
            // 
            this.cmbGear.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbGear.FormattingEnabled = true;
            this.cmbGear.Location = new System.Drawing.Point(100, 25);
            this.cmbGear.Name = "cmbGear";
            this.cmbGear.Size = new System.Drawing.Size(180, 21);
            this.cmbGear.TabIndex = 1;
            // 
            // lblGear
            // 
            this.lblGear.AutoSize = true;
            this.lblGear.Location = new System.Drawing.Point(20, 28);
            this.lblGear.Name = "lblGear";
            this.lblGear.Size = new System.Drawing.Size(29, 13);
            this.lblGear.TabIndex = 0;
            this.lblGear.Text = "Gear";
            // 
            // btnAddLine
            // 
            this.btnAddLine.Location = new System.Drawing.Point(650, 25);
            this.btnAddLine.Name = "btnAddLine";
            this.btnAddLine.Size = new System.Drawing.Size(75, 30);
            this.btnAddLine.TabIndex = 5;
            this.btnAddLine.Text = "Add Line";
            this.btnAddLine.UseVisualStyleBackColor = true;
            this.btnAddLine.Click += new System.EventHandler(this.BtnAddLine_Click);
            // 
            // dataGridView
            // 
            this.dataGridView.AllowUserToAddRows = false;
            this.dataGridView.AllowUserToDeleteRows = false;
            this.dataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView.Location = new System.Drawing.Point(12, 250);
            this.dataGridView.Name = "dataGridView";
            this.dataGridView.ReadOnly = true;
            this.dataGridView.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridView.Size = new System.Drawing.Size(760, 200);
            this.dataGridView.TabIndex = 2;
            // 
            // groupBoxActions
            // 
            this.groupBoxActions.Controls.Add(this.btnCancel);
            this.groupBoxActions.Controls.Add(this.btnComplete);
            this.groupBoxActions.Controls.Add(this.btnRemoveLine);
            this.groupBoxActions.Location = new System.Drawing.Point(12, 470);
            this.groupBoxActions.Name = "groupBoxActions";
            this.groupBoxActions.Size = new System.Drawing.Size(760, 60);
            this.groupBoxActions.TabIndex = 3;
            this.groupBoxActions.TabStop = false;
            this.groupBoxActions.Text = "Actions";
            // 
            // btnCancel
            // 
            this.btnCancel.Location = new System.Drawing.Point(650, 20);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(75, 30);
            this.btnCancel.TabIndex = 2;
            this.btnCancel.Text = "Cancel";
            this.btnCancel.UseVisualStyleBackColor = true;
            this.btnCancel.Click += new System.EventHandler(this.BtnCancel_Click);
            // 
            // btnComplete
            // 
            this.btnComplete.Location = new System.Drawing.Point(550, 20);
            this.btnComplete.Name = "btnComplete";
            this.btnComplete.Size = new System.Drawing.Size(75, 30);
            this.btnComplete.TabIndex = 1;
            this.btnComplete.Text = "Complete";
            this.btnComplete.UseVisualStyleBackColor = true;
            this.btnComplete.Click += new System.EventHandler(this.BtnComplete_Click);
            // 
            // btnRemoveLine
            // 
            this.btnRemoveLine.Location = new System.Drawing.Point(20, 20);
            this.btnRemoveLine.Name = "btnRemoveLine";
            this.btnRemoveLine.Size = new System.Drawing.Size(100, 30);
            this.btnRemoveLine.TabIndex = 0;
            this.btnRemoveLine.Text = "Remove Line";
            this.btnRemoveLine.UseVisualStyleBackColor = true;
            this.btnRemoveLine.Click += new System.EventHandler(this.BtnRemoveLine_Click);
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitle.Location = new System.Drawing.Point(12, 15);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(120, 24);
            this.lblTitle.TabIndex = 4;
            this.lblTitle.Text = "Receive Stock";
            // 
            // ReceivingForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(784, 550);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.groupBoxActions);
            this.Controls.Add(this.dataGridView);
            this.Controls.Add(this.groupBoxLineItem);
            this.Controls.Add(this.groupBoxReceipt);
            this.Name = "ReceivingForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Stock Receiving";
            this.groupBoxReceipt.ResumeLayout(false);
            this.groupBoxReceipt.PerformLayout();
            this.groupBoxLineItem.ResumeLayout(false);
            this.groupBoxLineItem.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView)).EndInit();
            this.groupBoxActions.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.GroupBox groupBoxReceipt;
        private System.Windows.Forms.Label lblTotalCost;
        private System.Windows.Forms.Label lblReceiptId;
        private System.Windows.Forms.ComboBox cmbSupplier;
        private System.Windows.Forms.Label lblSupplier;
        private System.Windows.Forms.GroupBox groupBoxLineItem;
        private System.Windows.Forms.TextBox txtUnitCost;
        private System.Windows.Forms.Label lblUnitCost;
        private System.Windows.Forms.TextBox txtQuantity;
        private System.Windows.Forms.Label lblQuantity;
        private System.Windows.Forms.ComboBox cmbGear;
        private System.Windows.Forms.Label lblGear;
        private System.Windows.Forms.Button btnAddLine;
        private System.Windows.Forms.DataGridView dataGridView;
        private System.Windows.Forms.GroupBox groupBoxActions;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Button btnComplete;
        private System.Windows.Forms.Button btnRemoveLine;
        private System.Windows.Forms.Label lblTitle;
    }
}





