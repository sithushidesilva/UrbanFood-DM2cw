using MongoDB.Driver.Core.Configuration;
using Oracle.ManagedDataAccess.Client;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Runtime.ConstrainedExecution;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class CartForm : Form
    {
        private readonly string _userId;
        private readonly Panel _panelcenter;
        private readonly string connectionString = "User Id=system;Password=sys123;" +
            "Data Source=(DESCRIPTION=(ADDRESS=(PROTOCOL=TCP)" +
            "(HOST=localhost)(PORT=1521))(CONNECT_DATA=" +
            "(SERVICE_NAME=XEPDB1)));";

        public CartForm(string userId)
        {
            InitializeComponent();
            _userId = userId;
            _panelcenter = panelcenter; // Assign the designer-generated panel
            if (_panelcenter == null)
            {
                MessageBox.Show("Panel 'panelcenter' not found in the form design.", "Initialization Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            // Register the CellContentClick event
            dgvCart.CellContentClick += dgvCart_CellContentClick;
        }

        private void CartForm_Load(object sender, EventArgs e)
        {
            SetupDataGridView();
            LoadCartItems();
        }

        private void SetupDataGridView()
        {
            // Clear any existing columns
            dgvCart.Columns.Clear();

            // Configure DataGridView
            dgvCart.AutoGenerateColumns = false;
            dgvCart.AllowUserToAddRows = false;

            // Add columns
            dgvCart.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "ProductId",
                HeaderText = "Product ID",
                Name = "ProductId",
                Width = 75
            });

            dgvCart.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "ProductName",
                HeaderText = "Product Name",
                Name = "ProductName",
                Width = 100
            });

            dgvCart.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Price",
                HeaderText = "Price",
                Name = "Price",
                DefaultCellStyle = new DataGridViewCellStyle { Format = "F2" },
                 Width = 75
            });

            dgvCart.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Quantity",
                HeaderText = "Quantity",
                Name = "Quantity",
                Width =  75
            });

            // Add Image column
            DataGridViewImageColumn imageColumn = new DataGridViewImageColumn
            {
                DataPropertyName = "ProductImage",
                HeaderText = "Image",
                Name = "ProductImage",
                ImageLayout = DataGridViewImageCellLayout.Zoom ,// Fixed typo
                 Width = 75
            };
            dgvCart.Columns.Add(imageColumn);

            // Add "Add Quantity" button column
            DataGridViewButtonColumn addButtonColumn = new DataGridViewButtonColumn
            {
                HeaderText = "",
                Name = "AddQuantity",
                Text = "+",
                UseColumnTextForButtonValue = true,
                Width = 50
            };
            dgvCart.Columns.Add(addButtonColumn);

            // Add "Remove Quantity" button column
            DataGridViewButtonColumn removeButtonColumn = new DataGridViewButtonColumn
            {
                HeaderText = "",
                Name = "RemoveQuantity",
                Text = "-",
                UseColumnTextForButtonValue = true,
                Width = 50
            };
            dgvCart.Columns.Add(removeButtonColumn);
        }

        private void LoadCartItems()
        {
            // Bind the Cart.Items to the DataGridView
            dgvCart.DataSource = null; // Clear existing data
            dgvCart.DataSource = Cart.Items; // Assuming Cart.Items is List<CartItem>

            // Refresh the DataGridView
            dgvCart.Refresh();

            UpdateTotalAmount();
        }
        private void UpdateTotalAmount()
        {
            decimal totalAmount = Cart.Items.Sum(item => item.Price * item.Quantity);
            txtTotalAmount.Text = $"Rs:{totalAmount:F2}";
        }

        private void dgvCart_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            // Handle button clicks for Add and Remove Quantity
            if (e.RowIndex >= 0) // Ensure a valid row is clicked
            {
                var item = Cart.Items[e.RowIndex];

                // Add Quantity button
                if (e.ColumnIndex == dgvCart.Columns["AddQuantity"].Index)
                {
                    Console.WriteLine($"Add Quantity clicked for ProductId: {item.ProductId}");
                    item.Quantity++; // Increment quantity
                    LoadCartItems(); // Refresh DataGridView
                }
                // Remove Quantity button
                else if (e.ColumnIndex == dgvCart.Columns["RemoveQuantity"].Index)
                {
                    Console.WriteLine($"Remove Quantity clicked for ProductId: {item.ProductId}");
                    if (item.Quantity > 1)
                    {
                        item.Quantity--; // Decrement quantity
                        LoadCartItems(); // Refresh DataGridView
                    }
                    else
                    {
                        // Optionally remove item if quantity would become 0
                        DialogResult result = MessageBox.Show(
                            "Quantity will become 0. Remove this item from the cart?",
                            "Confirm Removal",
                            MessageBoxButtons.YesNo,
                            MessageBoxIcon.Question);

                        if (result == DialogResult.Yes)
                        {
                            Cart.Items.Remove(item);
                            LoadCartItems(); // Refresh DataGridView
                        }
                    }
                }

                // Display cart contents for debugging
                if (Cart.Items.Count == 0)
                {
                    Console.WriteLine("Cart is empty.");
                }
                else
                {
                    foreach (var itemw in Cart.Items)
                    {
                        Console.WriteLine(itemw);
                    }
                }
            }
        }

        private void dgvCart_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            // Handle cell editing if needed (e.g., update quantity)
            if (e.ColumnIndex == dgvCart.Columns["Quantity"].Index)
            {
                try
                {
                    var item = Cart.Items[e.RowIndex];
                    if (dgvCart.Rows[e.RowIndex].Cells[e.ColumnIndex].Value != null)
                    {
                        int newQuantity = Convert.ToInt32(dgvCart.Rows[e.RowIndex].Cells[e.ColumnIndex].Value);
                        if (newQuantity > 0)
                        {
                            item.Quantity = newQuantity;
                        }
                        else
                        {
                            MessageBox.Show("Quantity must be greater than 0.", "Invalid Quantity",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            LoadCartItems(); // Reset to original values
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error updating quantity: {ex.Message}", "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    LoadCartItems(); // Reset to original values
                }
            }
        }

        private void DeleteButton_Click(object sender, EventArgs e)
        {
            // Implementation for deleting selected item
            if (dgvCart.SelectedRows.Count > 0)
            {
                var selectedItem = dgvCart.SelectedRows[0].DataBoundItem as CartItem;
                if (selectedItem != null)
                {
                    Cart.Items.Remove(selectedItem);
                    LoadCartItems();
                }
            }
            else
            {
                MessageBox.Show("Please select an item to delete.", "No Selection",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void CancelButton_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void PayNowButton_Click(object sender, EventArgs e)
        {
            // Implement payment logic here
            MessageBox.Show("Payment processing not implemented.", "Payment",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void lblClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnCheckOut_Click(object sender, EventArgs e)
        {
            if (Cart.Items.Count == 0)
            {
                MessageBox.Show("Your cart is empty.", "Empty Cart",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            // Clear the panel and load PaymentForm
            _panelcenter.Controls.Clear();

            // Create and configure PaymentForm
            PaymentForm form = new PaymentForm(_userId);
            form.TopLevel = false;
            form.Size = _panelcenter.Size; // Match the panel's size
            _panelcenter.Controls.Add(form);
            form.Show();
        }

   

        private void btnClearCart_Click(object sender, EventArgs e)
        {
            Cart.Items.Clear();
            LoadCartItems();
        }
    }
}