namespace InventorySalesManagementSystem
{
    partial class TransactionForm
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
            this.groupBoxTransaction = new System.Windows.Forms.GroupBox();
            this.txtNotes = new System.Windows.Forms.TextBox();
            this.lblNotes = new System.Windows.Forms.Label();
            this.txtQuantity = new System.Windows.Forms.TextBox();
            this.lblQuantity = new System.Windows.Forms.Label();
            this.cmbToBranch = new System.Windows.Forms.ComboBox();
            this.lblToBranch = new System.Windows.Forms.Label();
            this.cmbMember = new System.Windows.Forms.ComboBox();
            this.lblMember = new System.Windows.Forms.Label();
            this.cmbGear = new System.Windows.Forms.ComboBox();
            this.lblGear = new System.Windows.Forms.Label();
            this.lblCurrentStock = new System.Windows.Forms.Label();
            this.btnProcess = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.lblTitle = new System.Windows.Forms.Label();
            this.groupBoxTransaction.SuspendLayout();
            this.SuspendLayout();
            // 
            // groupBoxTransaction
            // 
            this.groupBoxTransaction.Controls.Add(this.txtNotes);
            this.groupBoxTransaction.Controls.Add(this.lblNotes);
            this.groupBoxTransaction.Controls.Add(this.txtQuantity);
            this.groupBoxTransaction.Controls.Add(this.lblQuantity);
            this.groupBoxTransaction.Controls.Add(this.cmbToBranch);
            this.groupBoxTransaction.Controls.Add(this.lblToBranch);
            this.groupBoxTransaction.Controls.Add(this.cmbMember);
            this.groupBoxTransaction.Controls.Add(this.lblMember);
            this.groupBoxTransaction.Controls.Add(this.cmbGear);
            this.groupBoxTransaction.Controls.Add(this.lblGear);
            this.groupBoxTransaction.Controls.Add(this.lblCurrentStock);
            this.groupBoxTransaction.Location = new System.Drawing.Point(12, 50);
            this.groupBoxTransaction.Name = "groupBoxTransaction";
            this.groupBoxTransaction.Size = new System.Drawing.Size(500, 300);
            this.groupBoxTransaction.TabIndex = 0;
            this.groupBoxTransaction.TabStop = false;
            this.groupBoxTransaction.Text = "Transaction Details";
            // 
            // txtNotes
            // 
            this.txtNotes.Location = new System.Drawing.Point(100, 250);
            this.txtNotes.Multiline = true;
            this.txtNotes.Name = "txtNotes";
            this.txtNotes.Size = new System.Drawing.Size(350, 40);
            this.txtNotes.TabIndex = 10;
            // 
            // lblNotes
            // 
            this.lblNotes.AutoSize = true;
            this.lblNotes.Location = new System.Drawing.Point(20, 253);
            this.lblNotes.Name = "lblNotes";
            this.lblNotes.Size = new System.Drawing.Size(35, 13);
            this.lblNotes.TabIndex = 9;
            this.lblNotes.Text = "Notes";
            // 
            // txtQuantity
            // 
            this.txtQuantity.Location = new System.Drawing.Point(100, 220);
            this.txtQuantity.Name = "txtQuantity";
            this.txtQuantity.Size = new System.Drawing.Size(100, 20);
            this.txtQuantity.TabIndex = 8;
            // 
            // lblQuantity
            // 
            this.lblQuantity.AutoSize = true;
            this.lblQuantity.Location = new System.Drawing.Point(20, 223);
            this.lblQuantity.Name = "lblQuantity";
            this.lblQuantity.Size = new System.Drawing.Size(46, 13);
            this.lblQuantity.TabIndex = 7;
            this.lblQuantity.Text = "Quantity";
            // 
            // cmbToBranch
            // 
            this.cmbToBranch.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbToBranch.FormattingEnabled = true;
            this.cmbToBranch.Location = new System.Drawing.Point(100, 190);
            this.cmbToBranch.Name = "cmbToBranch";
            this.cmbToBranch.Size = new System.Drawing.Size(350, 21);
            this.cmbToBranch.TabIndex = 6;
            // 
            // lblToBranch
            // 
            this.lblToBranch.AutoSize = true;
            this.lblToBranch.Location = new System.Drawing.Point(20, 193);
            this.lblToBranch.Name = "lblToBranch";
            this.lblToBranch.Size = new System.Drawing.Size(60, 13);
            this.lblToBranch.TabIndex = 5;
            this.lblToBranch.Text = "To Branch";
            // 
            // cmbMember
            // 
            this.cmbMember.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbMember.FormattingEnabled = true;
            this.cmbMember.Location = new System.Drawing.Point(100, 160);
            this.cmbMember.Name = "cmbMember";
            this.cmbMember.Size = new System.Drawing.Size(350, 21);
            this.cmbMember.TabIndex = 4;
            // 
            // lblMember
            // 
            this.lblMember.AutoSize = true;
            this.lblMember.Location = new System.Drawing.Point(20, 163);
            this.lblMember.Name = "lblMember";
            this.lblMember.Size = new System.Drawing.Size(48, 13);
            this.lblMember.TabIndex = 3;
            this.lblMember.Text = "Member";
            // 
            // cmbGear
            // 
            this.cmbGear.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbGear.FormattingEnabled = true;
            this.cmbGear.Location = new System.Drawing.Point(100, 25);
            this.cmbGear.Name = "cmbGear";
            this.cmbGear.Size = new System.Drawing.Size(350, 21);
            this.cmbGear.TabIndex = 1;
            this.cmbGear.SelectedIndexChanged += new System.EventHandler(this.CmbGear_SelectedIndexChanged);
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
            // lblCurrentStock
            // 
            this.lblCurrentStock.AutoSize = true;
            this.lblCurrentStock.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCurrentStock.ForeColor = System.Drawing.Color.Blue;
            this.lblCurrentStock.Location = new System.Drawing.Point(100, 60);
            this.lblCurrentStock.Name = "lblCurrentStock";
            this.lblCurrentStock.Size = new System.Drawing.Size(95, 15);
            this.lblCurrentStock.TabIndex = 2;
            this.lblCurrentStock.Text = "Current Stock: 0";
            // 
            // btnProcess
            // 
            this.btnProcess.Location = new System.Drawing.Point(350, 370);
            this.btnProcess.Name = "btnProcess";
            this.btnProcess.Size = new System.Drawing.Size(100, 35);
            this.btnProcess.TabIndex = 1;
            this.btnProcess.Text = "Process";
            this.btnProcess.UseVisualStyleBackColor = true;
            this.btnProcess.Click += new System.EventHandler(this.BtnProcess_Click);
            // 
            // btnCancel
            // 
            this.btnCancel.Location = new System.Drawing.Point(460, 370);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(75, 35);
            this.btnCancel.TabIndex = 2;
            this.btnCancel.Text = "Cancel";
            this.btnCancel.UseVisualStyleBackColor = true;
            this.btnCancel.Click += new System.EventHandler(this.BtnCancel_Click);
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitle.Location = new System.Drawing.Point(12, 15);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(120, 24);
            this.lblTitle.TabIndex = 3;
            this.lblTitle.Text = "Transaction";
            // 
            // TransactionForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(550, 420);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.btnProcess);
            this.Controls.Add(this.groupBoxTransaction);
            this.Name = "TransactionForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Transaction";
            this.groupBoxTransaction.ResumeLayout(false);
            this.groupBoxTransaction.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.GroupBox groupBoxTransaction;
        private System.Windows.Forms.TextBox txtNotes;
        private System.Windows.Forms.Label lblNotes;
        private System.Windows.Forms.TextBox txtQuantity;
        private System.Windows.Forms.Label lblQuantity;
        private System.Windows.Forms.ComboBox cmbToBranch;
        private System.Windows.Forms.Label lblToBranch;
        private System.Windows.Forms.ComboBox cmbMember;
        private System.Windows.Forms.Label lblMember;
        private System.Windows.Forms.ComboBox cmbGear;
        private System.Windows.Forms.Label lblGear;
        private System.Windows.Forms.Label lblCurrentStock;
        private System.Windows.Forms.Button btnProcess;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Label lblTitle;
    }
}





