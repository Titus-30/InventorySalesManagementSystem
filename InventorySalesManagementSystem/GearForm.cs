using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace InventorySalesManagementSystem
{
    public partial class GearForm : Form
    {
        private string connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["EquipmentCentreDB"].ConnectionString;
        private int selectedGearId = 0;

        public GearForm()
        {
            InitializeComponent();
            CheckUserAccess();
            LoadCategories();
            LoadGear();
        }

        private void CheckUserAccess()
        {
            string userRole = Properties.Settings.Default.CurrentUserRole;
            
            // Only Admin and GearManager can access gear management
            if (userRole != "Admin" && userRole != "GearManager")
            {
                MessageBox.Show("You don't have permission to access Gear Management.", "Access Denied",
                              MessageBoxButtons.OK, MessageBoxIcon.Warning);
                this.Close();
                return;
            }
        }

        private void LoadCategories()
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                using (SqlCommand command = new SqlCommand("sp_GetAllCategories", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    SqlDataAdapter adapter = new SqlDataAdapter(command);
                    DataTable dataTable = new DataTable();
                    adapter.Fill(dataTable);

                    cmbCategory.DataSource = dataTable;
                    cmbCategory.DisplayMember = "Name";
                    cmbCategory.ValueMember = "CategoryId";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading categories: {ex.Message}", "Error",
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

                    dataGridView.DataSource = dataTable;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading gear: {ex.Message}", "Error",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DataGridView_SelectionChanged(object sender, EventArgs e)
        {
            if (dataGridView.SelectedRows.Count > 0)
            {
                DataGridViewRow row = dataGridView.SelectedRows[0];
                selectedGearId = Convert.ToInt32(row.Cells["GearId"].Value);
                txtGearName.Text = row.Cells["Name"].Value.ToString();
                txtCode.Text = row.Cells["Code"].Value.ToString();
                txtUnitValue.Text = row.Cells["UnitValue"].Value.ToString();
                txtDefaultReorderLevel.Text = row.Cells["DefaultReorderLevel"].Value.ToString();
                
                // Set category
                int categoryId = Convert.ToInt32(row.Cells["CategoryId"].Value);
                cmbCategory.SelectedValue = categoryId;
            }
        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            if (ValidateInputs())
            {
                try
                {
                    using (SqlConnection connection = new SqlConnection(connectionString))
                    using (SqlCommand command = new SqlCommand("sp_ManageGear", connection))
                    {
                        command.CommandType = CommandType.StoredProcedure;
                        command.Parameters.AddWithValue("@GearId", DBNull.Value);
                        command.Parameters.AddWithValue("@CategoryId", Convert.ToInt32(cmbCategory.SelectedValue));
                        command.Parameters.AddWithValue("@Name", txtGearName.Text);
                        command.Parameters.AddWithValue("@Code", txtCode.Text);
                        command.Parameters.AddWithValue("@UnitValue", decimal.Parse(txtUnitValue.Text));
                        command.Parameters.AddWithValue("@DefaultReorderLevel", int.Parse(txtDefaultReorderLevel.Text));

                        connection.Open();
                        command.ExecuteNonQuery();

                        MessageBox.Show("Gear added successfully!", "Success",
                                      MessageBoxButtons.OK, MessageBoxIcon.Information);
                        ClearInputs();
                        LoadGear();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error adding gear: {ex.Message}", "Error",
                                  MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void BtnEdit_Click(object sender, EventArgs e)
        {
            if (selectedGearId == 0)
            {
                MessageBox.Show("Please select a gear item to update.", "Warning",
                              MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (ValidateInputs())
            {
                try
                {
                    using (SqlConnection connection = new SqlConnection(connectionString))
                    using (SqlCommand command = new SqlCommand("sp_ManageGear", connection))
                    {
                        command.CommandType = CommandType.StoredProcedure;
                        command.Parameters.AddWithValue("@GearId", selectedGearId);
                        command.Parameters.AddWithValue("@CategoryId", Convert.ToInt32(cmbCategory.SelectedValue));
                        command.Parameters.AddWithValue("@Name", txtGearName.Text);
                        command.Parameters.AddWithValue("@Code", txtCode.Text);
                        command.Parameters.AddWithValue("@UnitValue", decimal.Parse(txtUnitValue.Text));
                        command.Parameters.AddWithValue("@DefaultReorderLevel", int.Parse(txtDefaultReorderLevel.Text));

                        connection.Open();
                        command.ExecuteNonQuery();

                        MessageBox.Show("Gear updated successfully!", "Success",
                                      MessageBoxButtons.OK, MessageBoxIcon.Information);
                        ClearInputs();
                        LoadGear();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error updating gear: {ex.Message}", "Error",
                                  MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (selectedGearId == 0)
            {
                MessageBox.Show("Please select a gear item to delete.", "Warning",
                              MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show("Are you sure you want to delete this gear item?", "Confirm Delete",
                              MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                try
                {
                    using (SqlConnection connection = new SqlConnection(connectionString))
                    using (SqlCommand command = new SqlCommand("DELETE FROM Gear WHERE GearId = @GearId", connection))
                    {
                        command.Parameters.AddWithValue("@GearId", selectedGearId);

                        connection.Open();
                        command.ExecuteNonQuery();

                        MessageBox.Show("Gear deleted successfully!", "Success",
                                      MessageBoxButtons.OK, MessageBoxIcon.Information);
                        ClearInputs();
                        LoadGear();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error deleting gear: {ex.Message}", "Error",
                                  MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void BtnRefresh_Click(object sender, EventArgs e)
        {
            LoadGear();
            LoadCategories();
            ClearInputs();
        }

        private bool ValidateInputs()
        {
            if (string.IsNullOrEmpty(txtGearName.Text))
            {
                MessageBox.Show("Please enter gear name.", "Validation Error",
                              MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (string.IsNullOrEmpty(txtCode.Text))
            {
                MessageBox.Show("Please enter gear code.", "Validation Error",
                              MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (!decimal.TryParse(txtUnitValue.Text, out decimal unitValue) || unitValue <= 0)
            {
                MessageBox.Show("Please enter valid unit value.", "Validation Error",
                              MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (!int.TryParse(txtDefaultReorderLevel.Text, out int reorderLevel) || reorderLevel < 0)
            {
                MessageBox.Show("Please enter valid default reorder level.", "Validation Error",
                              MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (cmbCategory.SelectedValue == null)
            {
                MessageBox.Show("Please select a category.", "Validation Error",
                              MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            return true;
        }

        private void ClearInputs()
        {
            selectedGearId = 0;
            txtGearName.Clear();
            txtCode.Clear();
            txtUnitValue.Clear();
            txtDefaultReorderLevel.Clear();
            cmbCategory.SelectedIndex = -1;
        }
    }
}





