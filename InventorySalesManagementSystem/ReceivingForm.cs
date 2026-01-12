using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace InventorySalesManagementSystem
{
    public partial class ReceivingForm : Form
    {
        private string connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["EquipmentCentreDB"].ConnectionString;
        private int currentBranchId;
        private int currentReceiptId = 0;
        private decimal totalCost = 0;

        public ReceivingForm()
        {
            InitializeComponent();
            currentBranchId = Properties.Settings.Default.CurrentBranchId;
            CheckUserAccess();
            LoadData();
            InitializeReceipt();
        }

        private void CheckUserAccess()
        {
            string userRole = Properties.Settings.Default.CurrentUserRole;
            
            // Only Admin and GearManager can receive stock
            if (userRole != "Admin" && userRole != "GearManager")
            {
                MessageBox.Show("You don't have permission to access Stock Receiving.", "Access Denied",
                              MessageBoxButtons.OK, MessageBoxIcon.Warning);
                this.Close();
                return;
            }
        }

        private void LoadData()
        {
            LoadSuppliers();
            LoadGear();
            LoadReceiptLines();
        }

        private void LoadSuppliers()
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                using (SqlCommand command = new SqlCommand("sp_GetAllSuppliers", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    SqlDataAdapter adapter = new SqlDataAdapter(command);
                    DataTable dataTable = new DataTable();
                    adapter.Fill(dataTable);

                    cmbSupplier.DataSource = dataTable;
                    cmbSupplier.DisplayMember = "Name";
                    cmbSupplier.ValueMember = "SupplierId";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading suppliers: {ex.Message}", "Error",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadGear()
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                using (SqlCommand command = new SqlCommand("sp_GetAllGear", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    SqlDataAdapter adapter = new SqlDataAdapter(command);
                    DataTable dataTable = new DataTable();
                    adapter.Fill(dataTable);

                    cmbGear.DataSource = dataTable;
                    cmbGear.DisplayMember = "Name";
                    cmbGear.ValueMember = "GearId";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading gear: {ex.Message}", "Error",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadReceiptLines()
        {
            if (currentReceiptId > 0)
            {
                try
                {
                    using (SqlConnection connection = new SqlConnection(connectionString))
                    using (SqlCommand command = new SqlCommand(
                        @"SELECT prl.ReceiptLineId, g.Name AS GearName, prl.Qty, prl.UnitCost, 
                                 (prl.Qty * prl.UnitCost) AS LineTotal
                          FROM PurchaseReceiptLines prl
                          INNER JOIN Gear g ON prl.GearId = g.GearId
                          WHERE prl.ReceiptId = @ReceiptId", connection))
                    {
                        command.Parameters.AddWithValue("@ReceiptId", currentReceiptId);
                        SqlDataAdapter adapter = new SqlDataAdapter(command);
                        DataTable dataTable = new DataTable();
                        adapter.Fill(dataTable);

                        dataGridView.DataSource = dataTable;
                        
                        // Calculate total cost
                        totalCost = 0;
                        foreach (DataRow row in dataTable.Rows)
                        {
                            totalCost += Convert.ToDecimal(row["LineTotal"]);
                        }
                        lblTotalCost.Text = $"Total Cost: ${totalCost:N2}";
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error loading receipt lines: {ex.Message}", "Error",
                                  MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void InitializeReceipt()
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                using (SqlCommand command = new SqlCommand("sp_ReceiveStock", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@SupplierId", Convert.ToInt32(cmbSupplier.SelectedValue));
                    command.Parameters.AddWithValue("@BranchId", currentBranchId);
                    command.Parameters.AddWithValue("@ReceiptDate", DateTime.Now);
                        command.Parameters.AddWithValue("@POId", (object)DBNull.Value);

                    connection.Open();
                    currentReceiptId = Convert.ToInt32(command.ExecuteScalar());
                    
                    lblReceiptId.Text = $"Receipt ID: {currentReceiptId}";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error initializing receipt: {ex.Message}", "Error",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnAddLine_Click(object sender, EventArgs e)
        {
            if (ValidateLineInputs())
            {
                try
                {
                    int gearId = Convert.ToInt32(cmbGear.SelectedValue);
                    int qty = int.Parse(txtQuantity.Text);
                    decimal unitCost = decimal.Parse(txtUnitCost.Text);

                    using (SqlConnection connection = new SqlConnection(connectionString))
                    using (SqlCommand command = new SqlCommand("sp_AddReceiptLine", connection))
                    {
                        command.CommandType = CommandType.StoredProcedure;
                        command.Parameters.AddWithValue("@ReceiptId", currentReceiptId);
                        command.Parameters.AddWithValue("@GearId", gearId);
                        command.Parameters.AddWithValue("@Qty", qty);
                        command.Parameters.AddWithValue("@UnitCost", unitCost);

                        connection.Open();
                        command.ExecuteNonQuery();

                        MessageBox.Show("Receipt line added successfully!", "Success",
                                      MessageBoxButtons.OK, MessageBoxIcon.Information);
                        ClearLineInputs();
                        LoadReceiptLines();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error adding receipt line: {ex.Message}", "Error",
                                  MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void BtnRemoveLine_Click(object sender, EventArgs e)
        {
            if (dataGridView.SelectedRows.Count > 0)
            {
                int receiptLineId = Convert.ToInt32(dataGridView.SelectedRows[0].Cells["ReceiptLineId"].Value);
                
                if (MessageBox.Show("Are you sure you want to remove this line?", "Confirm Remove",
                                  MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    try
                    {
                        using (SqlConnection connection = new SqlConnection(connectionString))
                        using (SqlCommand command = new SqlCommand("DELETE FROM PurchaseReceiptLines WHERE ReceiptLineId = @ReceiptLineId", connection))
                        {
                            command.Parameters.AddWithValue("@ReceiptLineId", receiptLineId);

                            connection.Open();
                            command.ExecuteNonQuery();

                            MessageBox.Show("Receipt line removed successfully!", "Success",
                                          MessageBoxButtons.OK, MessageBoxIcon.Information);
                            LoadReceiptLines();
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Error removing receipt line: {ex.Message}", "Error",
                                      MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            else
            {
                MessageBox.Show("Please select a line to remove.", "Warning",
                              MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void BtnComplete_Click(object sender, EventArgs e)
        {
            if (dataGridView.Rows.Count == 0)
            {
                MessageBox.Show("Please add at least one receipt line before completing.", "Warning",
                              MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show("Are you sure you want to complete this receipt?", "Confirm Complete",
                              MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                MessageBox.Show("Receipt completed successfully!", "Success",
                              MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Close();
            }
        }

        private void BtnCancel_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure you want to cancel this receipt?", "Confirm Cancel",
                              MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                // Delete the receipt and all its lines
                try
                {
                    using (SqlConnection connection = new SqlConnection(connectionString))
                    using (SqlCommand command = new SqlCommand("DELETE FROM PurchaseReceipts WHERE ReceiptId = @ReceiptId", connection))
                    {
                        command.Parameters.AddWithValue("@ReceiptId", currentReceiptId);

                        connection.Open();
                        command.ExecuteNonQuery();

                        MessageBox.Show("Receipt cancelled successfully!", "Success",
                                      MessageBoxButtons.OK, MessageBoxIcon.Information);
                        this.Close();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error cancelling receipt: {ex.Message}", "Error",
                                  MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private bool ValidateLineInputs()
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

            if (!decimal.TryParse(txtUnitCost.Text, out decimal unitCost) || unitCost < 0)
            {
                MessageBox.Show("Please enter valid unit cost.", "Validation Error",
                              MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            return true;
        }

        private void ClearLineInputs()
        {
            cmbGear.SelectedIndex = -1;
            txtQuantity.Clear();
            txtUnitCost.Clear();
        }
    }
}


