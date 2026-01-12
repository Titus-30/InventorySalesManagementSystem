using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace InventorySalesManagementSystem
{
    public partial class DashboardForm : Form
    {
        private string connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["EquipmentCentreDB"].ConnectionString;

        public DashboardForm()
        {
            InitializeComponent();
            SetupMenuEvents();
            SetupRoleBasedAccess();
            LoadDashboardData();
        }

        private void DashboardForm_Load(object sender, EventArgs e)
        {
            // Update welcome message with current user and branch
            string branchInfo = !string.IsNullOrEmpty(Properties.Settings.Default.CurrentBranchName) 
                ? $" - {Properties.Settings.Default.CurrentBranchName}" 
                : "";
            lblWelcome.Text = $"Welcome, {Properties.Settings.Default.CurrentUserFullName}{branchInfo}!";
            
            // Load branch selector if user has access to multiple branches
            LoadBranchSelector();
        }

        private void SetupMenuEvents()
        {
            // File Menu
            fileMenu.DropDownItems.Add("Logout", null, Logout_Click);
            fileMenu.DropDownItems.Add("-");
            fileMenu.DropDownItems.Add("Exit", null, Exit_Click);

            // Equipment Menu
            equipmentMenu.DropDownItems.Add("Manage Gear", null, Gear_Click);
            equipmentMenu.DropDownItems.Add("Manage Categories", null, Categories_Click);
            equipmentMenu.DropDownItems.Add("Manage Suppliers", null, Suppliers_Click);

            // Transactions Menu
            transactionsMenu.DropDownItems.Add("Issue Gear", null, IssueGear_Click);
            transactionsMenu.DropDownItems.Add("Return Gear", null, ReturnGear_Click);
            transactionsMenu.DropDownItems.Add("Write Off Gear", null, WriteOffGear_Click);
            transactionsMenu.DropDownItems.Add("Transfer Gear", null, TransferGear_Click);

            // Receiving Menu
            receivingMenu.DropDownItems.Add("Receive Stock", null, ReceiveStock_Click);

            // Members Menu
            membersMenu.DropDownItems.Add("Manage Members", null, Members_Click);

            // Reports Menu
            reportsMenu.DropDownItems.Add("View Reports", null, Reports_Click);

            // Users Menu
            usersMenu.DropDownItems.Add("Manage Users", null, ManageUsers_Click);

            // Refresh Button
            btnRefresh.Click += BtnRefresh_Click;
        }

        private void SetupRoleBasedAccess()
        {
            string userRole = Properties.Settings.Default.CurrentUserRole;

            // Hide/Show menu items based on role
            switch (userRole)
            {
                case "Admin":
                    // Admin has access to everything
                    break;
                case "GearManager":
                    // GearManager can't manage users
                    usersMenu.Visible = false;
                    break;
                case "CounterStaff":
                    // CounterStaff can only issue/return gear and view members
                    equipmentMenu.Visible = false;
                    receivingMenu.Visible = false;
                    reportsMenu.Visible = false;
                    usersMenu.Visible = false;
                    // Hide write-off and transfer for counter staff
                    transactionsMenu.DropDownItems.RemoveByKey("Write Off Gear");
                    transactionsMenu.DropDownItems.RemoveByKey("Transfer Gear");
                    break;
            }
        }

        private void LoadDashboardData()
        {
            try
            {
                using (var connection = new System.Data.SqlClient.SqlConnection(connectionString))
                {
                    connection.Open();

                    // Load total gear count
                    using (var command = new System.Data.SqlClient.SqlCommand("SELECT COUNT(*) FROM Gear", connection))
                    {
                        int totalGear = Convert.ToInt32(command.ExecuteScalar());
                        lblTotalProductsValue.Text = totalGear.ToString();
                    }

                    // Load today's transactions count
                    using (var command = new System.Data.SqlClient.SqlCommand(
                        "SELECT COUNT(*) FROM Transactions WHERE CAST(TxnTime AS DATE) = CAST(GETDATE() AS DATE)", connection))
                    {
                        int todayTransactions = Convert.ToInt32(command.ExecuteScalar());
                        lblTotalSalesValue.Text = todayTransactions.ToString();
                    }

                    // Load low stock gear for current branch
                    using (var command = new System.Data.SqlClient.SqlCommand("sp_GetLowStockByBranch", connection))
                    {
                        command.CommandType = CommandType.StoredProcedure;
                        command.Parameters.AddWithValue("@BranchId", Properties.Settings.Default.CurrentBranchId);
                        var adapter = new System.Data.SqlClient.SqlDataAdapter(command);
                        var dataTable = new DataTable();
                        adapter.Fill(dataTable);

                        dataGridViewLowStock.DataSource = dataTable;
                        lblLowStockValue.Text = dataTable.Rows.Count.ToString();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading dashboard data: {ex.Message}", "Error",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnRefresh_Click(object sender, EventArgs e)
        {
            LoadDashboardData();
            MessageBox.Show("Dashboard refreshed successfully!", "Refresh",
                          MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void LoadBranchSelector()
        {
            // Only show branch selector for Admin and GearManager roles
            string userRole = Properties.Settings.Default.CurrentUserRole;
            if (userRole == "Admin" || userRole == "GearManager")
            {
                // Load branches into a combo box or similar control
                // This would be implemented in the designer
            }
        }

        private void Gear_Click(object sender, EventArgs e)
        {
            GearForm gearForm = new GearForm();
            gearForm.ShowDialog();
            LoadDashboardData(); // Refresh after closing
        }

        private void Categories_Click(object sender, EventArgs e)
        {
            CategoryForm categoryForm = new CategoryForm();
            categoryForm.ShowDialog();
            LoadDashboardData(); // Refresh after closing
        }

        private void Suppliers_Click(object sender, EventArgs e)
        {
            SupplierForm supplierForm = new SupplierForm();
            supplierForm.ShowDialog();
            LoadDashboardData(); // Refresh after closing
        }

        private void IssueGear_Click(object sender, EventArgs e)
        {
            TransactionForm transactionForm = new TransactionForm("Issue");
            transactionForm.ShowDialog();
            LoadDashboardData(); // Refresh after closing
        }

        private void ReturnGear_Click(object sender, EventArgs e)
        {
            TransactionForm transactionForm = new TransactionForm("Return");
            transactionForm.ShowDialog();
            LoadDashboardData(); // Refresh after closing
        }

        private void WriteOffGear_Click(object sender, EventArgs e)
        {
            TransactionForm transactionForm = new TransactionForm("WriteOff");
            transactionForm.ShowDialog();
            LoadDashboardData(); // Refresh after closing
        }

        private void TransferGear_Click(object sender, EventArgs e)
        {
            TransactionForm transactionForm = new TransactionForm("Transfer");
            transactionForm.ShowDialog();
            LoadDashboardData(); // Refresh after closing
        }

        private void ReceiveStock_Click(object sender, EventArgs e)
        {
            ReceivingForm receivingForm = new ReceivingForm();
            receivingForm.ShowDialog();
            LoadDashboardData(); // Refresh after closing
        }

        private void Members_Click(object sender, EventArgs e)
        {
            MemberForm memberForm = new MemberForm();
            memberForm.ShowDialog();
        }

        private void Reports_Click(object sender, EventArgs e)
        {
            ReportsForm reportsForm = new ReportsForm();
            reportsForm.ShowDialog();
        }

        private void ManageUsers_Click(object sender, EventArgs e)
        {
            RegisterForm registerForm = new RegisterForm();
            registerForm.ShowDialog();
        }

        private void Logout_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure you want to logout?", "Logout",
                              MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                // Clear user settings
                Properties.Settings.Default.CurrentUserID = 0;
                Properties.Settings.Default.CurrentUserName = "";
                Properties.Settings.Default.CurrentUserRole = "";
                Properties.Settings.Default.CurrentUserFullName = "";
                Properties.Settings.Default.CurrentBranchId = 0;
                Properties.Settings.Default.CurrentBranchName = "";
                Properties.Settings.Default.Save();

                this.Hide();
                LoginForm loginForm = new LoginForm();
                loginForm.Show();
            }
        }

        private void Exit_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure you want to exit?", "Exit",
                              MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                Application.Exit();
            }
        }
    }
}