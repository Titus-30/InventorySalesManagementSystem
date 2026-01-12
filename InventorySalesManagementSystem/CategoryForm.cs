using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace InventorySalesManagementSystem
{
    public partial class CategoryForm : Form
    {
        private string connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["EquipmentCentreDB"].ConnectionString;
        private int selectedCategoryId = 0;

        public CategoryForm()
        {
            InitializeComponent();
            CheckUserAccess();
            LoadCategories();
        }

        private void CheckUserAccess()
        {
            string userRole = Properties.Settings.Default.CurrentUserRole;
            
            // Only Admin and GearManager can access category management
            if (userRole != "Admin" && userRole != "GearManager")
            {
                MessageBox.Show("You don't have permission to access Category Management.", "Access Denied",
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

                    dataGridView.DataSource = dataTable;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading categories: {ex.Message}", "Error",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DataGridView_SelectionChanged(object sender, EventArgs e)
        {
            if (dataGridView.SelectedRows.Count > 0)
            {
                DataGridViewRow row = dataGridView.SelectedRows[0];
                selectedCategoryId = Convert.ToInt32(row.Cells["CategoryId"].Value);
                txtName.Text = row.Cells["Name"].Value.ToString();
                txtDescription.Text = row.Cells["Description"].Value?.ToString() ?? "";
            }
        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            if (ValidateInputs())
            {
                try
                {
                    using (SqlConnection connection = new SqlConnection(connectionString))
                    using (SqlCommand command = new SqlCommand("sp_ManageCategory", connection))
                    {
                        command.CommandType = CommandType.StoredProcedure;
                        command.Parameters.AddWithValue("@CategoryId", DBNull.Value);
                        command.Parameters.AddWithValue("@Name", txtName.Text);
                        command.Parameters.AddWithValue("@Description", string.IsNullOrEmpty(txtDescription.Text) ? (object)DBNull.Value : txtDescription.Text);

                        connection.Open();
                        command.ExecuteNonQuery();

                        MessageBox.Show("Category added successfully!", "Success",
                                      MessageBoxButtons.OK, MessageBoxIcon.Information);
                        ClearInputs();
                        LoadCategories();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error adding category: {ex.Message}", "Error",
                                  MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void BtnEdit_Click(object sender, EventArgs e)
        {
            if (selectedCategoryId == 0)
            {
                MessageBox.Show("Please select a category to update.", "Warning",
                              MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (ValidateInputs())
            {
                try
                {
                    using (SqlConnection connection = new SqlConnection(connectionString))
                    using (SqlCommand command = new SqlCommand("sp_ManageCategory", connection))
                    {
                        command.CommandType = CommandType.StoredProcedure;
                        command.Parameters.AddWithValue("@CategoryId", selectedCategoryId);
                        command.Parameters.AddWithValue("@Name", txtName.Text);
                        command.Parameters.AddWithValue("@Description", string.IsNullOrEmpty(txtDescription.Text) ? (object)DBNull.Value : txtDescription.Text);

                        connection.Open();
                        command.ExecuteNonQuery();

                        MessageBox.Show("Category updated successfully!", "Success",
                                      MessageBoxButtons.OK, MessageBoxIcon.Information);
                        ClearInputs();
                        LoadCategories();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error updating category: {ex.Message}", "Error",
                                  MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (selectedCategoryId == 0)
            {
                MessageBox.Show("Please select a category to delete.", "Warning",
                              MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show("Are you sure you want to delete this category?", "Confirm Delete",
                              MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                try
                {
                    using (SqlConnection connection = new SqlConnection(connectionString))
                    using (SqlCommand command = new SqlCommand("DELETE FROM GearCategories WHERE CategoryId = @CategoryId", connection))
                    {
                        command.Parameters.AddWithValue("@CategoryId", selectedCategoryId);

                        connection.Open();
                        command.ExecuteNonQuery();

                        MessageBox.Show("Category deleted successfully!", "Success",
                                      MessageBoxButtons.OK, MessageBoxIcon.Information);
                        ClearInputs();
                        LoadCategories();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error deleting category: {ex.Message}", "Error",
                                  MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void BtnRefresh_Click(object sender, EventArgs e)
        {
            LoadCategories();
            ClearInputs();
        }

        private bool ValidateInputs()
        {
            if (string.IsNullOrEmpty(txtName.Text))
            {
                MessageBox.Show("Please enter category name.", "Validation Error",
                              MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            return true;
        }

        private void ClearInputs()
        {
            selectedCategoryId = 0;
            txtName.Clear();
            txtDescription.Clear();
        }
    }
}


