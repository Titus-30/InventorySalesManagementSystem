using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace InventorySalesManagementSystem
{
    public partial class SalesForm : Form
    {
        private string connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["InventoryDB"].ConnectionString;
        private int currentUserID = Properties.Settings.Default.CurrentUserID;

        public SalesForm()
        {
            InitializeComponent();
            LoadProducts();
            LoadUserSales();
        }

        private void LoadProducts()
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                using (SqlCommand command = new SqlCommand("SELECT ProductID, ProductName, StockQuantity FROM Products WHERE StockQuantity > 0", connection))
                {
                    connection.Open();
                    SqlDataReader reader = command.ExecuteReader();

                    cmbProducts.Items.Clear();
                    cmbProducts.DisplayMember = "Display";
                    cmbProducts.ValueMember = "ProductID";

                    while (reader.Read())
                    {
                        cmbProducts.Items.Add(new
                        {
                            ProductID = reader["ProductID"],
                            Display = $"{reader["ProductName"]} (Stock: {reader["StockQuantity"]})"
                        });
                    }
                    reader.Close();

                    if (cmbProducts.Items.Count > 0)
                        cmbProducts.SelectedIndex = 0;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading products: {ex.Message}", "Error",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CmbProducts_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbProducts.SelectedItem != null)
            {
                dynamic selectedItem = cmbProducts.SelectedItem;
                UpdateAvailableStock(Convert.ToInt32(selectedItem.ProductID));
            }
        }

        private void UpdateAvailableStock(int productID)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                using (SqlCommand command = new SqlCommand("SELECT StockQuantity FROM Products WHERE ProductID = @ProductID", connection))
                {
                    command.Parameters.AddWithValue("@ProductID", productID);
                    connection.Open();
                    object result = command.ExecuteScalar();

                    if (result != null)
                    {
                        txtAvailableStock.Text = result.ToString();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error getting stock: {ex.Message}", "Error",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnRecordSale_Click(object sender, EventArgs e)
        {
            if (cmbProducts.SelectedItem == null)
            {
                MessageBox.Show("Please select a product.", "Validation Error",
                              MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!int.TryParse(txtQuantity.Text, out int quantity) || quantity <= 0)
            {
                MessageBox.Show("Please enter valid quantity.", "Validation Error",
                              MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            dynamic selectedItem = cmbProducts.SelectedItem;
            int productID = Convert.ToInt32(selectedItem.ProductID);

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                using (SqlCommand command = new SqlCommand("sp_RecordSale", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@ProductID", productID);
                    command.Parameters.AddWithValue("@UserID", currentUserID);
                    command.Parameters.AddWithValue("@Quantity", quantity);

                    connection.Open();
                    SqlDataReader reader = command.ExecuteReader();

                    if (reader.Read())
                    {
                        string result = reader["Result"].ToString();
                        if (result == "Success")
                        {
                            MessageBox.Show("Sale recorded successfully!", "Success",
                                          MessageBoxButtons.OK, MessageBoxIcon.Information);
                            txtQuantity.Clear();
                            LoadProducts();
                            LoadUserSales();
                        }
                        else
                        {
                            MessageBox.Show("Insufficient stock for this sale.", "Error",
                                          MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                    reader.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error recording sale: {ex.Message}", "Error",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadUserSales()
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                using (SqlCommand command = new SqlCommand("sp_GetSalesByUser", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@UserID", currentUserID);

                    SqlDataAdapter adapter = new SqlDataAdapter(command);
                    DataTable dataTable = new DataTable();
                    adapter.Fill(dataTable);

                    dataGridViewSales.DataSource = dataTable;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading sales: {ex.Message}", "Error",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}