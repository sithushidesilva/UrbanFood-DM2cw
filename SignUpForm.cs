using Oracle.ManagedDataAccess.Client;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class SignUpForm : Form
    {
        private string connectionString = "User Id=system;Password=sys123;" +
                                        "Data Source=(DESCRIPTION=(ADDRESS=(PROTOCOL=TCP)" +
                                        "(HOST=localhost)(PORT=1521))(CONNECT_DATA=" +
                                        "(SERVICE_NAME=XEPDB1)));";

        public SignUpForm()
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterScreen;
        }
        private void SignUpForm_Load(object sender, EventArgs e)
        {
            //password fields
            txtPassword.PasswordChar = '*';
            txtConfirmPassword.PasswordChar = '*';

            // Populate the ComboBox with specific user type options
            cmbUserType.Items.AddRange(new string[] { "Customer", "Farmer", "Local Producer" });
            cmbUserType.SelectedIndex = -1; // No default selection
        }

        private void btnSignIn_Click(object sender, EventArgs e)
        {
            SignInForm SignInForm = new SignInForm();
            SignInForm.Show();
            this.Hide(); // Hide SignInForm instead of closing it
            //SignInForm SignInForm = new SignInForm();
            //SignInForm.Show();

            //this.Close();
        }

        private void btnSignUp_Click(object sender, EventArgs e)
        {
            String userType = cmbUserType.SelectedItem?.ToString();
            String username = txtUsername.Text?.Trim();
            String password = txtPassword.Text?.Trim();
            String confirmpassword = txtConfirmPassword.Text?.Trim();

            //validate all inputs
            if (string.IsNullOrEmpty(userType))
            {
                MessageBox.Show("Please select a user type.");
                return;
            }
            if (string.IsNullOrEmpty(username))
            {
                MessageBox.Show("Please enter a username.");
                return;
            }
            if (string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Please enter a password.");
                return;
            }
            if (password != confirmpassword)
            {
                MessageBox.Show("Password do not match.");
                return;
            }

            //check length constraints
            if (userType.Length > 30)
            {
                MessageBox.Show("User type must not exceed 30 characters.");
                return;
            }
            if (username.Length > 50)
            {
                MessageBox.Show("Username must not exceed 50 characters.");
                return;
            }
            if (password.Length > 100)
            {
                MessageBox.Show("Password must not exceed 100 characters.");
                return;
            }

            try
            {
                using (OracleConnection connection = new OracleConnection(connectionString))
                {
                    connection.Open();

                    //check username exists
                    string checksql = "SELECT COUNT(*) FROM Users WHERE Username = :username";
                    using (OracleCommand checkCmd = new OracleCommand(checksql, connection))
                    {
                        checkCmd.Parameters.Add("username", OracleDbType.Varchar2).Value = username;
                        int userCount = Convert.ToInt32(checkCmd.ExecuteScalar());

                        if (userCount > 0)
                        {
                            MessageBox.Show("Username already exists.Please choose a different one.");
                            return;
                        }
                    }
                    //Insert new user
                    string insertsql = "INSERT INTO Users (Username, Password, User_type) " +
                                      "VALUES (:username, :password, :userType)";
                    using (OracleCommand insertCmd = new OracleCommand(insertsql, connection))
                    {
                        insertCmd.Parameters.Add("username", OracleDbType.Varchar2).Value = username;
                        insertCmd.Parameters.Add("password", OracleDbType.Varchar2).Value = password;
                        insertCmd.Parameters.Add("userType", OracleDbType.Varchar2).Value = userType;

                        int rowsAffected = insertCmd.ExecuteNonQuery();
                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Registration successful! Please click 'Sign In' to log in with your new account.",
                                            "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            // Clear the form for clarity
                            txtUsername.Text = "";
                            txtPassword.Text = "";
                            txtConfirmPassword.Text = "";
                            cmbUserType.SelectedIndex = -1;
                            // Do NOT open SignInForm here; let the user click btnSignIn if it’s the main form
                        }
                    }
                }
            }
            catch (OracleException ex)
            {
                if (ex.Number == 1) // ORA-00001: unique constraint violated
                {
                    MessageBox.Show("Username already exists. Please choose a different username.");
                }
                else if (ex.Number == 12154) // ORA-12154: TNS:could not resolve the connect identifier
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
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void lblClose_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            base.OnFormClosing(e);
            Application.Exit(); // Ensure exit when form is closed
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}