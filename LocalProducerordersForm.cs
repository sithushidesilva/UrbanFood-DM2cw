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
    public partial class LocalProducerordersForm: Form
    {
        private readonly string connectionString = "User Id=system;Password=sys123;" +
            "Data Source=(DESCRIPTION=(ADDRESS=(PROTOCOL=TCP)" +
            "(HOST=localhost)(PORT=1521))(CONNECT_DATA=" +
            "(SERVICE_NAME=XEPDB1)));";
        public LocalProducerordersForm()
        {
            InitializeComponent();
            SetupCustomerOrdersGrid();
            LoadCustomerOrders();
        }
        private void SetupCustomerOrdersGrid()
        {
            // Clear any existing columns
            dgvCustomerOrders.Columns.Clear();

            // Configure DataGridView
            dgvCustomerOrders.AutoGenerateColumns = false;
            dgvCustomerOrders.AllowUserToAddRows = false;
            dgvCustomerOrders.ReadOnly = true;

            // Add columns for customer orders
            dgvCustomerOrders.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "OrderId",
                HeaderText = "Order ID",
                Name = "OrderId",
                Width = 80
            });

            dgvCustomerOrders.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "UserId",
                HeaderText = "User ID",
                Name = "UserId",
                Width = 80
            });

            dgvCustomerOrders.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "ProductId",
                HeaderText = "Product ID",
                Name = "ProductId",
                Width = 80
            });

            dgvCustomerOrders.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "ProductName",
                HeaderText = "Product Name",
                Name = "ProductName",
                Width = 120
            });

            dgvCustomerOrders.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Quantity",
                HeaderText = "Quantity",
                Name = "Quantity",
                Width = 60
            });

            dgvCustomerOrders.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Price",
                HeaderText = "Price",
                Name = "Price",
                DefaultCellStyle = new DataGridViewCellStyle { Format = "F2" },
                Width = 60
            });

            dgvCustomerOrders.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "TotalAmount",
                HeaderText = "Total Amount",
                Name = "TotalAmount",
                DefaultCellStyle = new DataGridViewCellStyle { Format = "F2" },
                Width = 80
            });

            dgvCustomerOrders.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "OrderDate",
                HeaderText = "Order Date",
                Name = "OrderDate",
                Width = 100
            });
        }

        private void LoadCustomerOrders()
        {
            try
            {
                using (var connection = new OracleConnection(connectionString))
                {
                    connection.Open();

                    // Query to join Orders and OrderItems tables
                    string query = @"
                        SELECT o.OrderId, o.UserId, oi.ProductId, oi.ProductName, oi.Quantity, oi.Price, 
                               o.TotalAmount, o.OrderDate
                        FROM Orders o
                        JOIN OrderItems oi ON o.OrderId = oi.OrderId
                        ORDER BY o.OrderDate DESC";

                    using (var command = new OracleCommand(query, connection))
                    {
                        using (var reader = command.ExecuteReader())
                        {
                            var orders = new List<object>();
                            while (reader.Read())
                            {
                                orders.Add(new
                                {
                                    OrderId = reader.GetDecimal(0),
                                    UserId = reader.GetString(1),
                                    ProductId = reader.GetDecimal(2),
                                    ProductName = reader.GetString(3),
                                    Quantity = reader.GetInt32(4),
                                    Price = reader.GetDecimal(5),
                                    TotalAmount = reader.GetDecimal(6),
                                    OrderDate = reader.GetDateTime(7).ToString("yyyy-MM-dd")
                                });
                            }

                            // Bind to DataGridView
                            dgvCustomerOrders.DataSource = null;
                            dgvCustomerOrders.DataSource = orders;
                            dgvCustomerOrders.Refresh();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading customer orders: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
