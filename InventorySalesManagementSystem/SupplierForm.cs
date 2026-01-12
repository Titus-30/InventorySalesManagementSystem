using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace InventorySalesManagementSystem
{
    public partial class SupplierForm : Form
    {
        private string connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["EquipmentCentreDB"].ConnectionString;
        private int selectedSupplierId = 0;

        public SupplierForm()
        {
            InitializeComponent();
            CheckUserAccess();
            LoadSuppliers();
        }

        private void CheckUserAccess()
        {
            string userRole = Properties.Settings.Default.CurrentUserRole;
            
            // Only Admin and GearManager can access supplier management
            if (userRole != "Admin" && userRole != "GearManager")
            {
                MessageBox.Show("You don't have permission to access Supplier Management.", "Access Denied",
                              MessageBoxButtons.OK, MessageBoxIcon.Warning);
                this.Close();
                return;
            }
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

                    dataGridView.DataSource = dataTable;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading suppliers: {ex.Message}", "Error",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DataGridView_SelectionChanged(object sender, EventArgs e)
        {
            if (dataGridView.SelectedRows.Count > 0)
            {
                DataGridViewRow row = dataGridView.SelectedRows[0];
                selectedSupplierId = Convert.ToInt32(row.Cells["SupplierId"].Value);
                txtName.Text = row.Cells["Name"].Value.ToString();
                txtPhone.Text = row.Cells["Phone"].Value?.ToString() ?? "";
                txtEmail.Text = row.Cells["Email"].Value?.ToString() ?? "";
            }
        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            if (ValidateInputs())
            {
                try
                {
                    using (SqlConnection connection = new SqlConnection(connectionString))
                    using (SqlCommand command = new SqlCommand("sp_ManageSupplier", connection))
                    {
                        command.CommandType = CommandType.StoredProcedure;
                        command.Parameters.AddWithValue("@SupplierId", DBNull.Value);
                        command.Parameters.AddWithValue("@Name", txtName.Text);
                        command.Parameters.AddWithValue("@Phone", string.IsNullOrEmpty(txtPhone.Text) ? (object)DBNull.Value : txtPhone.Text);
                        command.Parameters.AddWithValue("@Email", string.IsNullOrEmpty(txtEmail.Text) ? (object)DBNull.Value : txtEmail.Text);

                        connection.Open();
                        command.ExecuteNonQuery();

                        MessageBox.Show("Supplier added successfully!", "Success",
                                      MessageBoxButtons.OK, MessageBoxIcon.Information);
                        ClearInputs();
                        LoadSuppliers();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error adding supplier: {ex.Message}", "Error",
                                  MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void BtnEdit_Click(object sender, EventArgs e)
        {
            if (selectedSupplierId == 0)
            {
                MessageBox.Show("Please select a supplier to update.", "Warning",
                              MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (ValidateInputs())
            {
                try
                {
                    using (SqlConnection connection = new SqlConnection(connectionString))
                    using (SqlCommand command = new SqlCommand("sp_ManageSupplier", connection))
                    {
                        command.CommandType = CommandType.StoredProcedure;
                        command.Parameters.AddWithValue("@SupplierId", selectedSupplierId);
                        command.Parameters.AddWithValue("@Name", txtName.Text);
                        command.Parameters.AddWithValue("@Phone", string.IsNullOrEmpty(txtPhone.Text) ? (object)DBNull.Value : txtPhone.Text);
                        command.Parameters.AddWithValue("@Email", string.IsNullOrEmpty(txtEmail.Text) ? (object)DBNull.Value : txtEmail.Text);

                        connection.Open();
                        command.ExecuteNonQuery();

                        MessageBox.Show("Supplier updated successfully!", "Success",
                                      MessageBoxButtons.OK, MessageBoxIcon.Information);
                        ClearInputs();
                        LoadSuppliers();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error updating supplier: {ex.Message}", "Error",
                                  MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (selectedSupplierId == 0)
            {
                MessageBox.Show("Please select a supplier to delete.", "Warning",
                              MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show("Are you sure you want to delete this supplier?", "Confirm Delete",
                              MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                try
                {
                    using (SqlConnection connection = new SqlConnection(connectionString))
                    using (SqlCommand command = new SqlCommand("DELETE FROM Suppliers WHERE SupplierId = @SupplierId", connection))
                    {
                        command.Parameters.AddWithValue("@SupplierId", selectedSupplierId);

                        connection.Open();
                        command.ExecuteNonQuery();

                        MessageBox.Show("Supplier deleted successfully!", "Success",
                                      MessageBoxButtons.OK, MessageBoxIcon.Information);
                        ClearInputs();
                        LoadSuppliers();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error deleting supplier: {ex.Message}", "Error",
                                  MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void BtnRefresh_Click(object sender, EventArgs e)
        {
            LoadSuppliers();
            ClearInputs();
        }

        private bool ValidateInputs()
        {
            if (string.IsNullOrEmpty(txtName.Text))
            {
                MessageBox.Show("Please enter supplier name.", "Validation Error",
                              MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            return true;
        }

        private void ClearInputs()
        {
            selectedSupplierId = 0;
            txtName.Clear();
            txtPhone.Clear();
            txtEmail.Clear();
        }
    }
}


