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
    public partial class PaymentForm : Form
    {
        private readonly string _userId;
        private readonly decimal _orderId;
        private readonly string connectionString = "User Id=system;Password=sys123;" +
            "Data Source=(DESCRIPTION=(ADDRESS=(PROTOCOL=TCP)" +
            "(HOST=localhost)(PORT=1521))(CONNECT_DATA=" +
            "(SERVICE_NAME=XEPDB1)));";
        private readonly decimal _totalAmount;

        public PaymentForm(string userId)
        {
            InitializeComponent();
            _userId = userId;
            _totalAmount = Cart.Items.Sum(item => item.Price * item.Quantity);

            // Generate OrderId using the sequence
            using (var connection = new OracleConnection(connectionString))
            {
                connection.Open();
                string orderIdQuery = "SELECT Orders_seq.NEXTVAL FROM DUAL"; // Adjust if sequence name differs
                using (var command = new OracleCommand(orderIdQuery, connection))
                {
                    _orderId = Convert.ToDecimal(command.ExecuteScalar());
                }
            }

            // Initialize form data
            lblTotalAmount.Text = $"Rs:{_totalAmount:F2}";
            SetupDataGridView();
            LoadOrderDetails();
        }

        private void SetupDataGridView()
        {
            // Clear any existing columns
            dgvOrderDetails.Columns.Clear();

            // Configure DataGridView
            dgvOrderDetails.AutoGenerateColumns = false;
            dgvOrderDetails.AllowUserToAddRows = false;
            dgvOrderDetails.ReadOnly = true;

            // Add columns for order details
            dgvOrderDetails.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "OrderId",
                HeaderText = "Order ID",
                Name = "OrderId",
                Width = 80
            });

            dgvOrderDetails.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "UserId",
                HeaderText = "User ID",
                Name = "UserId",
                Width = 80
            });

            dgvOrderDetails.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "ProductId",
                HeaderText = "Product ID",
                Name = "ProductId",
                Width = 80
            });

            dgvOrderDetails.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "ProductName",
                HeaderText = "Product Name",
                Name = "ProductName",
                Width = 150
            });

            dgvOrderDetails.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Quantity",
                HeaderText = "Quantity",
                Name = "Quantity",
                Width = 80
            });

            dgvOrderDetails.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Price",
                HeaderText = "Price",
                Name = "Price",
                DefaultCellStyle = new DataGridViewCellStyle { Format = "F2" },
                Width = 80
            });

            dgvOrderDetails.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "TotalAmount",
                HeaderText = "Total Amount",
                Name = "TotalAmount",
                DefaultCellStyle = new DataGridViewCellStyle { Format = "F2" },
                Width = 100
            });
        }

        private void LoadOrderDetails()
        {
            // Create a list to hold order details for DataGridView
            var orderDetails = new List<object>();

            foreach (var item in Cart.Items)
            {
                orderDetails.Add(new
                {
                    OrderId = _orderId,
                    UserId = _userId,
                    ProductId = item.ProductId,
                    ProductName = item.ProductName,
                    Quantity = item.Quantity,
                    Price = item.Price,
                    TotalAmount = _totalAmount
                });
            }

            // Bind to DataGridView
            dgvOrderDetails.DataSource = null;
            dgvOrderDetails.DataSource = orderDetails;
            dgvOrderDetails.Refresh();
        }

        private void btnConfirmPayment_Click(object sender, EventArgs e)
        {
            // Basic validation
            if (string.IsNullOrWhiteSpace(txtCardNumber.Text) ||
                string.IsNullOrWhiteSpace(txtCardholderName.Text) ||
                string.IsNullOrWhiteSpace(txtExpiryDate.Text) ||
                string.IsNullOrWhiteSpace(txtCvv.Text))
            {
                MessageBox.Show("Please fill in all payment details.", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!IsValidCardNumber(txtCardNumber.Text))
            {
                MessageBox.Show("Invalid card number. Must be 16 digits.", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!IsValidExpiryDate(txtExpiryDate.Text))
            {
                MessageBox.Show("Invalid expiry date. Use MM/YY format.", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!IsValidCvv(txtCvv.Text))
            {
                MessageBox.Show("Invalid CVV. Must be 3 digits.", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Simulate payment processing
            try
            {
                SaveOrderToDatabase();
                MessageBox.Show("Payment successful! Order placed.", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                Cart.Items.Clear(); // Clear the cart
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error processing payment: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private bool IsValidCardNumber(string cardNumber)
        {
            return cardNumber.Length == 16 && cardNumber.All(char.IsDigit);
        }

        private bool IsValidExpiryDate(string expiryDate)
        {
            if (!System.Text.RegularExpressions.Regex.IsMatch(expiryDate, @"^(0[1-9]|1[0-2])\/\d{2}$"))
                return false;

            var parts = expiryDate.Split('/');
            int month = int.Parse(parts[0]);
            int year = int.Parse(parts[1]) + 2000;
            var now = DateTime.Now;
            return month >= 1 && month <= 12 && year >= now.Year && (year > now.Year || month >= now.Month);
        }

        private bool IsValidCvv(string cvv)
        {
            return cvv.Length == 3 && cvv.All(char.IsDigit);
        }

        private void SaveOrderToDatabase()
        {
            using (var connection = new OracleConnection(connectionString))
            {
                connection.Open();

                // Insert into Orders table using the pre-generated OrderId
                string orderQuery = "INSERT INTO Orders (OrderId, UserId, TotalAmount, OrderDate) " +
                                   "VALUES (:OrderId, :UserId, :TotalAmount, :OrderDate)";
                using (var orderCommand = new OracleCommand(orderQuery, connection))
                {
                    orderCommand.Parameters.Add(new OracleParameter("OrderId", _orderId));
                    orderCommand.Parameters.Add(new OracleParameter("UserId", _userId));
                    orderCommand.Parameters.Add(new OracleParameter("TotalAmount", _totalAmount));
                    orderCommand.Parameters.Add(new OracleParameter("OrderDate", DateTime.Now));
                    orderCommand.ExecuteNonQuery();
                }

                // Insert into OrderItems table (OrderItemId is handled by the trigger)
                string orderItemQuery = "INSERT INTO OrderItems (OrderId, ProductId, ProductName, Quantity, Price) " +
                                       "VALUES (:OrderId, :ProductId, :ProductName, :Quantity, :Price)";
                foreach (var item in Cart.Items)
                {
                    using (var itemCommand = new OracleCommand(orderItemQuery, connection))
                    {
                        itemCommand.Parameters.Add(new OracleParameter("OrderId", _orderId));
                        itemCommand.Parameters.Add(new OracleParameter("ProductId", item.ProductId));
                        itemCommand.Parameters.Add(new OracleParameter("ProductName", item.ProductName));
                        itemCommand.Parameters.Add(new OracleParameter("Quantity", item.Quantity));
                        itemCommand.Parameters.Add(new OracleParameter("Price", item.Price));
                        itemCommand.ExecuteNonQuery();
                    }
                }
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
