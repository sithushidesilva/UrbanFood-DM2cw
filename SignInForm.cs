using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Oracle.ManagedDataAccess.Client;

namespace WindowsFormsApp1
{
    public partial class SignInForm : Form
    {
        private string connectionString = "User Id=system;Password=sys123;" +
                                        "Data Source=(DESCRIPTION=(ADDRESS=(PROTOCOL=TCP)" +
                                        "(HOST=localhost)(PORT=1521))(CONNECT_DATA=" +
                                        "(SERVICE_NAME=XEPDB1)));";

        public SignInForm()
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterScreen;
        }

        private void SignInForm_Load(object sender, EventArgs e)
        {
            txtPassword.PasswordChar = '*';
            cmbUserType.Items.AddRange(new string[] { "Customer", "Farmer", "Local Producer" });
            cmbUserType.SelectedIndex = -1;
   
        }

        private void btnSignIn_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text?.Trim();
            string password = txtPassword.Text?.Trim();
            string userType = cmbUserType.SelectedItem?.ToString();

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Please enter both username and password.", "Error",
                              MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (OracleConnection connection = new OracleConnection(connectionString))
                {
                    connection.Open();
                    string sql = "SELECT COUNT(*) FROM Users WHERE Username = :username " +
                                "AND Password = :password AND User_type = :userType";

                    using (OracleCommand command = new OracleCommand(sql, connection))
                    {
                        command.Parameters.Add("username", OracleDbType.Varchar2).Value = username;
                        command.Parameters.Add("password", OracleDbType.Varchar2).Value = password;
                        command.Parameters.Add("userType", OracleDbType.Varchar2).Value = userType;

                        int count = Convert.ToInt32(command.ExecuteScalar());
                        if (count > 0)
                        {
                            MessageBox.Show("Login successful!", "Success",
                                          MessageBoxButtons.OK, MessageBoxIcon.Information);
                            OpenDashboard(userType);
                        }
                        else
                        {
                            MessageBox.Show("Invalid credentials.", "Error",
                                          MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
            }
            catch (OracleException ex)
            {
                if (ex.Number == 12154)
                {
                    MessageBox.Show("Database connection failed. Please check your network or database settings.");
                }
                else
                {
                    MessageBox.Show($"Database error (ORA-{ex.Number}): {ex.Message}");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void OpenDashboard(string userType)
        {
            this.Hide(); // Close SignInForm
            switch (userType)
            {
                case "Local Producer":
                    LocalProducersForm adminDashboard = new LocalProducersForm();
                    adminDashboard.Show();
                    break;
                case "Farmer":
                    FarmerDashboardForm supplierDashboard = new FarmerDashboardForm();
                    supplierDashboard.Show();
                    break;
                default: // Customer
                    CustomerDashboardForm customerDashboard = new CustomerDashboardForm();
                    customerDashboard.Show();
                    break;
            }
        }

        private void btnSignUp_Click(object sender, EventArgs e)
        {
            SignUpForm signUpForm = new SignUpForm();
            signUpForm.Show();
            this.Hide(); // Hide SignInForm instead of closing it
        }

        private void lblClose_Click(object sender, EventArgs e)
        {
            Application.Exit(); // Full shutdown
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            base.OnFormClosing(e);
            Application.Exit(); // Full shutdown
        }
    }
}