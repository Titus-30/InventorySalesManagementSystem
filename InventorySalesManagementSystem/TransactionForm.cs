using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace InventorySalesManagementSystem
{
    public partial class TransactionForm : Form
    {
        private string connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["EquipmentCentreDB"].ConnectionString;
        private string transactionType;
        private int currentBranchId;

        public TransactionForm(string txnType)
        {
            InitializeComponent();
            transactionType = txnType;
            currentBranchId = Properties.Settings.Default.CurrentBranchId;
            CheckUserAccess();
            SetupForm();
            LoadData();
        }

        private void CheckUserAccess()
        {
            string userRole = Properties.Settings.Default.CurrentUserRole;
            
            // Check specific permissions for different transaction types
            switch (transactionType)
            {
                case "WriteOff":
                case "Transfer":
                    if (userRole != "Admin" && userRole != "GearManager")
                    {
                        MessageBox.Show($"You don't have permission to perform {transactionType} operations.", "Access Denied",
                                      MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        this.Close();
                        return;
                    }
                    break;
                case "Issue":
                case "Return":
                    // All roles can issue and return gear
                    break;
            }
        }

        private void SetupForm()
        {
            this.Text = $"{transactionType} Gear";
            lblTitle.Text = $"{transactionType} Gear";
            
            // Hide/show controls based on transaction type
            switch (transactionType)
            {
                case "Issue":
                    lblMember.Visible = true;
                    cmbMember.Visible = true;
                    lblToBranch.Visible = false;
                    cmbToBranch.Visible = false;
                    break;
                case "Return":
                    lblMember.Visible = true;
                    cmbMember.Visible = true;
                    lblToBranch.Visible = false;
                    cmbToBranch.Visible = false;
                    break;
                case "WriteOff":
                    lblMember.Visible = false;
                    cmbMember.Visible = false;
                    lblToBranch.Visible = false;
                    cmbToBranch.Visible = false;
                    break;
                case "Transfer":
                    lblMember.Visible = false;
                    cmbMember.Visible = false;
                    lblToBranch.Visible = true;
                    cmbToBranch.Visible = true;
                    break;
            }
        }

        private void LoadData()
        {
            LoadGear();
            LoadMembers();
            LoadBranches();
        }

        private void LoadGear()
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                using (SqlCommand command = new SqlCommand("sp_GetStockByBranch", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@BranchId", currentBranchId);
                    SqlDataAdapter adapter = new SqlDataAdapter(command);
                    DataTable dataTable = new DataTable();
                    adapter.Fill(dataTable);

                    cmbGear.DataSource = dataTable;
                    cmbGear.DisplayMember = "GearName";
                    cmbGear.ValueMember = "GearId";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading gear: {ex.Message}", "Error",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadMembers()
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                using (SqlCommand command = new SqlCommand("sp_GetAllMembers", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    SqlDataAdapter adapter = new SqlDataAdapter(command);
                    DataTable dataTable = new DataTable();
                    adapter.Fill(dataTable);

                    cmbMember.DataSource = dataTable;
                    cmbMember.DisplayMember = "Name";
                    cmbMember.ValueMember = "MemberId";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading members: {ex.Message}", "Error",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadBranches()
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                using (SqlCommand command = new SqlCommand("sp_GetAllBranches", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    SqlDataAdapter adapter = new SqlDataAdapter(command);
                    DataTable dataTable = new DataTable();
                    adapter.Fill(dataTable);

                    cmbToBranch.DataSource = dataTable;
                    cmbToBranch.DisplayMember = "Name";
                    cmbToBranch.ValueMember = "BranchId";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading branches: {ex.Message}", "Error",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CmbGear_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbGear.SelectedValue != null)
            {
                // Show current stock for selected gear
                try
                {
                    using (SqlConnection connection = new SqlConnection(connectionString))
                    using (SqlCommand command = new SqlCommand("sp_GetStockByBranch", connection))
                    {
                        command.CommandType = CommandType.StoredProcedure;
                        command.Parameters.AddWithValue("@BranchId", currentBranchId);
                        SqlDataAdapter adapter = new SqlDataAdapter(command);
                        DataTable dataTable = new DataTable();
                        adapter.Fill(dataTable);

                        foreach (DataRow row in dataTable.Rows)
                        {
                            if (Convert.ToInt32(row["GearId"]) == Convert.ToInt32(cmbGear.SelectedValue))
                            {
                                lblCurrentStock.Text = $"Current Stock: {row["StockQty"]}";
                                break;
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error loading stock info: {ex.Message}", "Error",
                                  MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void BtnProcess_Click(object sender, EventArgs e)
        {
            if (ValidateInputs())
            {
                try
                {
                    int gearId = Convert.ToInt32(cmbGear.SelectedValue);
                    int qty = int.Parse(txtQuantity.Text);
                    string notes = txtNotes.Text;
                    int userId = Properties.Settings.Default.CurrentUserID;

                    switch (transactionType)
                    {
                        case "Issue":
                            ProcessIssue(gearId, qty, notes, userId);
                            break;
                        case "Return":
                            ProcessReturn(gearId, qty, notes, userId);
                            break;
                        case "WriteOff":
                            ProcessWriteOff(gearId, qty, notes, userId);
                            break;
                        case "Transfer":
                            ProcessTransfer(gearId, qty, notes, userId);
                            break;
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error processing transaction: {ex.Message}", "Error",
                                  MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void ProcessIssue(int gearId, int qty, string notes, int userId)
        {
            int memberId = Convert.ToInt32(cmbMember.SelectedValue);
            
            using (SqlConnection connection = new SqlConnection(connectionString))
            using (SqlCommand command = new SqlCommand("sp_IssueGear", connection))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.AddWithValue("@BranchId", currentBranchId);
                command.Parameters.AddWithValue("@GearId", gearId);
                command.Parameters.AddWithValue("@MemberId", memberId);
                command.Parameters.AddWithValue("@UserId", userId);
                command.Parameters.AddWithValue("@Qty", qty);
                command.Parameters.AddWithValue("@Notes", string.IsNullOrEmpty(notes) ? (object)DBNull.Value : notes);

                connection.Open();
                command.ExecuteNonQuery();

                MessageBox.Show("Gear issued successfully!", "Success",
                              MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearInputs();
            }
        }

        private void ProcessReturn(int gearId, int qty, string notes, int userId)
        {
            int memberId = Convert.ToInt32(cmbMember.SelectedValue);
            
            using (SqlConnection connection = new SqlConnection(connectionString))
            using (SqlCommand command = new SqlCommand("sp_ReturnGear", connection))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.AddWithValue("@BranchId", currentBranchId);
                command.Parameters.AddWithValue("@GearId", gearId);
                command.Parameters.AddWithValue("@MemberId", memberId);
                command.Parameters.AddWithValue("@UserId", userId);
                command.Parameters.AddWithValue("@Qty", qty);
                command.Parameters.AddWithValue("@Notes", string.IsNullOrEmpty(notes) ? (object)DBNull.Value : notes);

                connection.Open();
                command.ExecuteNonQuery();

                MessageBox.Show("Gear returned successfully!", "Success",
                              MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearInputs();
            }
        }

        private void ProcessWriteOff(int gearId, int qty, string notes, int userId)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            using (SqlCommand command = new SqlCommand("sp_WriteOffGear", connection))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.AddWithValue("@BranchId", currentBranchId);
                command.Parameters.AddWithValue("@GearId", gearId);
                command.Parameters.AddWithValue("@UserId", userId);
                command.Parameters.AddWithValue("@Qty", qty);
                command.Parameters.AddWithValue("@Notes", string.IsNullOrEmpty(notes) ? (object)DBNull.Value : notes);

                connection.Open();
                command.ExecuteNonQuery();

                MessageBox.Show("Gear written off successfully!", "Success",
                              MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearInputs();
            }
        }

        private void ProcessTransfer(int gearId, int qty, string notes, int userId)
        {
            int toBranchId = Convert.ToInt32(cmbToBranch.SelectedValue);
            
            using (SqlConnection connection = new SqlConnection(connectionString))
            using (SqlCommand command = new SqlCommand("sp_TransferGear", connection))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.AddWithValue("@FromBranchId", currentBranchId);
                command.Parameters.AddWithValue("@ToBranchId", toBranchId);
                command.Parameters.AddWithValue("@GearId", gearId);
                command.Parameters.AddWithValue("@UserId", userId);
                command.Parameters.AddWithValue("@Qty", qty);
                command.Parameters.AddWithValue("@Notes", string.IsNullOrEmpty(notes) ? (object)DBNull.Value : notes);

                connection.Open();
                command.ExecuteNonQuery();

                MessageBox.Show("Gear transferred successfully!", "Success",
                              MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearInputs();
            }
        }

        private bool ValidateInputs()
        {
            if (cmbGear.SelectedValue == null)
            {
                MessageBox.Show("Please select gear.", "Validation Error",
                              MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (!int.TryParse(txtQuantity.Text, out int qty) || qty <= 0)
            {
                MessageBox.Show("Please enter valid quantity.", "Validation Error",
                              MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if ((transactionType == "Issue" || transactionType == "Return") && cmbMember.SelectedValue == null)
            {
                MessageBox.Show("Please select member.", "Validation Error",
                              MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (transactionType == "Transfer" && cmbToBranch.SelectedValue == null)
            {
                MessageBox.Show("Please select destination branch.", "Validation Error",
                              MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            return true;
        }

        private void ClearInputs()
        {
            cmbGear.SelectedIndex = -1;
            cmbMember.SelectedIndex = -1;
            cmbToBranch.SelectedIndex = -1;
            txtQuantity.Clear();
            txtNotes.Clear();
            lblCurrentStock.Text = "Current Stock: 0";
        }

        private void BtnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}


