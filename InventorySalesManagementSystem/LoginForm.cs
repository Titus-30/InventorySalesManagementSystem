using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace InventorySalesManagementSystem
{
    public partial class LoginForm : Form
    {
        private string connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["EquipmentCentreDB"].ConnectionString;

        public LoginForm()
        {
            InitializeComponent();
        }

        private void BtnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Please enter both username and password.", "Validation Error",
                              MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                using (SqlCommand command = new SqlCommand("sp_UserLogin", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@Username", username);
                    command.Parameters.AddWithValue("@Password", password);

                    connection.Open();
                    SqlDataReader reader = command.ExecuteReader();

                    if (reader.Read())
                    {
                        // Store user info
                        Properties.Settings.Default.CurrentUserID = Convert.ToInt32(reader["UserId"]);
                        Properties.Settings.Default.CurrentUserName = reader["Username"].ToString();
                        Properties.Settings.Default.CurrentUserRole = reader["Role"].ToString();
                        Properties.Settings.Default.CurrentUserFullName = reader["Username"].ToString(); // Using username as display name
                        Properties.Settings.Default.CurrentBranchId = reader["BranchId"] == DBNull.Value ? 0 : Convert.ToInt32(reader["BranchId"]);
                        Properties.Settings.Default.CurrentBranchName = reader["BranchName"] == DBNull.Value ? "" : reader["BranchName"].ToString();
                        Properties.Settings.Default.Save();

                        MessageBox.Show($"Welcome {reader["Username"].ToString()}!", "Login Successful",
                                      MessageBoxButtons.OK, MessageBoxIcon.Information);

                        this.Hide();
                        DashboardForm dashboardForm = new DashboardForm();
                        dashboardForm.Show();
                    }
                    else
                    {
                        MessageBox.Show("Invalid username or password.", "Login Failed",
                                      MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                    reader.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Login error: {ex.Message}", "Error",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnRegister_Click(object sender, EventArgs e)
        {
            RegisterForm registerForm = new RegisterForm();
            registerForm.ShowDialog();
        }

        private void LoginForm_Load(object sender, EventArgs e)
        {

        }

        private void ChkShowPassword_CheckedChanged(object sender, EventArgs e)
        {
            txtPassword.PasswordChar = chkShowPassword.Checked ? '\0' : '●';
        }

        private void pnlRight_Paint(object sender, PaintEventArgs e)
        {

        }

        private void lblTagline_Click(object sender, EventArgs e)
        {

        }
    }
}