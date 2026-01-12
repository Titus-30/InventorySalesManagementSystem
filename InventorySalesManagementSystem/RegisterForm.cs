using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace InventorySalesManagementSystem
{
    public partial class RegisterForm : Form
    {
        private string connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["EquipmentCentreDB"].ConnectionString;

        public RegisterForm()
        {
            InitializeComponent();
            LoadBranches();
            LoadRoles();
        }

        private void RegisterForm_Load(object sender, EventArgs e)
        {
            // Form load logic if needed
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

                    cmbBranch.DataSource = dataTable;
                    cmbBranch.DisplayMember = "Name";
                    cmbBranch.ValueMember = "BranchId";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading branches: {ex.Message}", "Error",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadRoles()
        {
            cmbRole.Items.Clear();
            cmbRole.Items.Add("Admin");
            cmbRole.Items.Add("GearManager");
            cmbRole.Items.Add("CounterStaff");
        }

        private void BtnRegister_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;
            string confirmPassword = txtConfirmPassword.Text;
            string role = cmbRole.SelectedItem?.ToString();
            int? branchId = null;

            // Validation
            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password) || string.IsNullOrEmpty(role))
            {
                MessageBox.Show("Please fill all required fields.", "Validation Error",
                              MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (password != confirmPassword)
            {
                MessageBox.Show("Passwords do not match.", "Validation Error",
                              MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (password.Length < 6)
            {
                MessageBox.Show("Password must be at least 6 characters long.",
                              "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Set branch ID based on role
            if (role == "CounterStaff" || role == "GearManager")
            {
                if (cmbBranch.SelectedValue == null)
                {
                    MessageBox.Show("Please select a branch for this role.", "Validation Error",
                                  MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                branchId = Convert.ToInt32(cmbBranch.SelectedValue);
            }

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                using (SqlCommand command = new SqlCommand("sp_ManageUser", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@UserId", DBNull.Value);
                    command.Parameters.AddWithValue("@Username", username);
                    command.Parameters.AddWithValue("@PasswordHash", password); // Simple hash for demo
                    command.Parameters.AddWithValue("@Role", role);
                    command.Parameters.AddWithValue("@BranchId", branchId.HasValue ? (object)branchId.Value : DBNull.Value);
                    command.Parameters.AddWithValue("@IsActive", true);

                    connection.Open();
                    int result = command.ExecuteNonQuery();

                    if (result > 0)
                    {
                        MessageBox.Show("User registered successfully!", "Success",
                                      MessageBoxButtons.OK, MessageBoxIcon.Information);
                        ClearInputs();
                    }
                }
            }
            catch (SqlException ex)
            {
                if (ex.Number == 2627) // Unique constraint violation
                    MessageBox.Show("Username already exists.", "Error",
                                  MessageBoxButtons.OK, MessageBoxIcon.Error);
                else
                    MessageBox.Show($"Registration error: {ex.Message}", "Error",
                                  MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Registration error: {ex.Message}", "Error",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void ChkShowPassword_CheckedChanged(object sender, EventArgs e)
        {
            // Toggle password visibility for both password fields
            bool show = chkShowPassword.Checked;
            txtPassword.PasswordChar = show ? '\0' : '●';
            txtConfirmPassword.PasswordChar = show ? '\0' : '●';
        }

        private void LnkLogin_LinkClicked(object sender, System.Windows.Forms.LinkLabelLinkClickedEventArgs e)
        {
            // Example: Close this form and show the login form
            this.Close();
            // Optionally, show the login form if you have one
            // new LoginForm().Show();
        }

        private void ClearInputs()
        {
            txtUsername.Clear();
            txtPassword.Clear();
            txtConfirmPassword.Clear();
            cmbRole.SelectedIndex = -1;
            cmbBranch.SelectedIndex = -1;
        }

        private void lblTagline_Click(object sender, EventArgs e)
        {

        }
    }
}