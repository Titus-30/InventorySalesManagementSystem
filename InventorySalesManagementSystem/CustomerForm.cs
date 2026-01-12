using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace InventorySalesManagementSystem
{
    public partial class CustomerForm : Form
    {
        private string connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["InventoryDB"].ConnectionString;

        public CustomerForm()
        {
            InitializeComponent();
            LoadCustomers();
        }

        private void LoadCustomers()
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                using (SqlCommand command = new SqlCommand("SELECT * FROM Customers ORDER BY CustomerID", connection))
                {
                    SqlDataAdapter adapter = new SqlDataAdapter(command);
                    DataTable dataTable = new DataTable();
                    adapter.Fill(dataTable);

                    dataGridView.DataSource = dataTable;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading customers: {ex.Message}", "Error",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtCustomerName.Text))
            {
                MessageBox.Show("Please enter customer name.", "Validation Error",
                              MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                using (SqlCommand command = new SqlCommand(
                    "INSERT INTO Customers (CustomerName, Phone, Email, Address) VALUES (@Name, @Phone, @Email, @Address)", connection))
                {
                    command.Parameters.AddWithValue("@Name", txtCustomerName.Text);
                    command.Parameters.AddWithValue("@Phone", txtPhone.Text ?? "");
                    command.Parameters.AddWithValue("@Email", txtEmail.Text ?? "");
                    command.Parameters.AddWithValue("@Address", txtAddress.Text ?? "");

                    connection.Open();
                    command.ExecuteNonQuery();

                    MessageBox.Show("Customer added successfully!", "Success",
                                  MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ClearInputs();
                    LoadCustomers();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error adding customer: {ex.Message}", "Error",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnRefresh_Click(object sender, EventArgs e)
        {
            LoadCustomers();
        }

        private void ClearInputs()
        {
            txtCustomerName.Clear();
            txtPhone.Clear();
            txtEmail.Clear();
            txtAddress.Clear();
        }
    }
}