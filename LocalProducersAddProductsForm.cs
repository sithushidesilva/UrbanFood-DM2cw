using Oracle.ManagedDataAccess.Client;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class LocalProducersAddProductsForm : Form
    {
        private string connectionString = "User Id=system;Password=sys123;" +
            "Data Source=(DESCRIPTION=(ADDRESS=(PROTOCOL=TCP)" +
            "(HOST=localhost)(PORT=1521))(CONNECT_DATA=" +
            "(SERVICE_NAME=XEPDB1)));";
        private int selectedProductId = -1;
        private byte[] selectedImage;

        public LocalProducersAddProductsForm()
        {
            InitializeComponent();
            selectedImage = null;
            InitializeDataGridViewColumns();
            btnUpdate.Enabled = true; 
            btnDelete.Enabled = true; 
            btnAdd.Enabled = true; 
            //this.Resize += LocalProducersAddProductsForm_Resize;

            // Add TextChanged event handlers for validation
            txtProductName.TextChanged += TextFields_TextChanged;
            txtQuantity.TextChanged += TextFields_TextChanged;
            txtPrice.TextChanged += TextFields_TextChanged;
        }

        private void InitializeDataGridViewColumns()
        {
            dataGridView1.Columns.Clear();
            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Id",
                HeaderText = "Product Id",
                Width = 80,
                ReadOnly = true
            });
            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Name",
                HeaderText = "Product Name",
                Width = 150,
                ReadOnly = true
            });
            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Quantity",
                HeaderText = "Quantity",
                Width = 80,
                ReadOnly = true
            });
            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Price",
                HeaderText = "Price",
                Width = 80,
                ReadOnly = true
            });

            DataGridViewImageColumn imageColumn = new DataGridViewImageColumn
            {
                Name = "Image",
                HeaderText = "Image",
                ImageLayout = DataGridViewImageCellLayout.Zoom
            };
            dataGridView1.Columns.Add(imageColumn);

            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.MultiSelect = false;
            dataGridView1.ReadOnly = true;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AllowUserToDeleteRows = false;
        }

        private void TextFields_TextChanged(object sender, EventArgs e)
        {
            // Enable Add button only if all required fields are filled
            btnAdd.Enabled = !string.IsNullOrEmpty(txtProductName.Text) &&
                             !string.IsNullOrEmpty(txtQuantity.Text) &&
                             !string.IsNullOrEmpty(txtPrice.Text) &&
                             selectedImage != null; // Include image if required
        }

        private void LocalProducersAddProductsForm_Load(object sender, EventArgs e)
        {
            LoadProductsFromDatabase();
            dataGridView1.SelectionChanged += DataGridView1_SelectionChanged;
        }

        private void DataGridView1_SelectionChanged(object sender, EventArgs e)
        {
            btnUpdate.Enabled = dataGridView1.SelectedRows.Count > 0;
            btnDelete.Enabled = dataGridView1.SelectedRows.Count > 0;
        }

        private void ProductsForm_Resize(object sender, EventArgs e)
        {
            if (dataGridView1 != null)
            {
                dataGridView1.Width = this.ClientSize.Width - dataGridView1.Left - 10;
                dataGridView1.Height = this.ClientSize.Height - dataGridView1.Top - 10;
            }
        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtProductName.Text) || string.IsNullOrEmpty(txtQuantity.Text) || string.IsNullOrEmpty(txtPrice.Text))
            {
                MessageBox.Show("Please fill all fields.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (!int.TryParse(txtQuantity.Text, out int quantity) || !decimal.TryParse(txtPrice.Text, out decimal price))
            {
                MessageBox.Show("Quantity and Price must be valid numbers.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (selectedImage == null)
            {
                MessageBox.Show("Please select an image for the product.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                using (OracleConnection conn = new OracleConnection(connectionString))
                {
                    conn.Open();
                    string query = "INSERT INTO Products (ProductId, ProductName, Quantity, Price, ProductImage) " +
                                   "VALUES (Products_seq.NEXTVAL, :name, :quantity, :price, :image) RETURNING ProductId INTO :id";
                    using (OracleCommand cmd = new OracleCommand(query, conn))
                    {
                        cmd.Parameters.Add(new OracleParameter("name", txtProductName.Text));
                        cmd.Parameters.Add(new OracleParameter("quantity", quantity));
                        cmd.Parameters.Add(new OracleParameter("price", price));
                        cmd.Parameters.Add(new OracleParameter("image", OracleDbType.Blob) { Value = selectedImage });
                        cmd.Parameters.Add(new OracleParameter("id", OracleDbType.Int32, ParameterDirection.ReturnValue));
                        cmd.ExecuteNonQuery();

                        selectedProductId = Convert.ToInt32(cmd.Parameters["id"].Value.ToString());
                    }
                }

                LoadProductsFromDatabase();
                BtnCancel_Click(sender, e);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error adding product: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnUpdate_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a product to update.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            selectedProductId = Convert.ToInt32(dataGridView1.SelectedRows[0].Cells["Id"].Value);
            MessageBox.Show($"Selected ProductId for update: {selectedProductId}", "Debug", MessageBoxButtons.OK, MessageBoxIcon.Information);

            if (string.IsNullOrEmpty(txtProductName.Text) || string.IsNullOrEmpty(txtQuantity.Text) || string.IsNullOrEmpty(txtPrice.Text))
            {
                MessageBox.Show("Please fill all fields.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (!int.TryParse(txtQuantity.Text, out int quantity) || !decimal.TryParse(txtPrice.Text, out decimal price))
            {
                MessageBox.Show("Quantity and Price must be valid numbers.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                using (OracleConnection conn = new OracleConnection(connectionString))
                {
                    conn.Open();
                    string query = "UPDATE Products SET ProductName = :name, Quantity = :quantity, Price = :price" +
                                   (selectedImage != null ? ", ProductImage = :image" : "") +
                                   " WHERE ProductId = :id";
                    string debugQuery = $"UPDATE Products SET ProductName = '{txtProductName.Text}', Quantity = {quantity}, Price = {price}" +
                                        (selectedImage != null ? ", ProductImage = [BLOB]" : "") +
                                        $" WHERE ProductId = {selectedProductId}";
                    MessageBox.Show(debugQuery, "Debug Query", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    using (OracleCommand cmd = new OracleCommand(query, conn))
                    {
                        cmd.Parameters.Add(new OracleParameter("name", txtProductName.Text));
                        cmd.Parameters.Add(new OracleParameter("quantity", quantity));
                        cmd.Parameters.Add(new OracleParameter("price", price));
                        if (selectedImage != null)
                        {
                            cmd.Parameters.Add(new OracleParameter("image", OracleDbType.Blob) { Value = selectedImage });
                        }
                        cmd.Parameters.Add(new OracleParameter("id", selectedProductId));
                        int rowsAffected = cmd.ExecuteNonQuery();

                        if (rowsAffected == 0)
                        {
                            MessageBox.Show($"No product found with ProductId {selectedProductId}. Update failed.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }
                    }
                }

                LoadProductsFromDatabase();
                BtnCancel_Click(sender, e);
                MessageBox.Show("Product updated successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error updating product: {ex.Message}\nStack Trace: {ex.StackTrace}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a product to delete.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            selectedProductId = Convert.ToInt32(dataGridView1.SelectedRows[0].Cells["Id"].Value);

            try
            {
                using (OracleConnection conn = new OracleConnection(connectionString))
                {
                    conn.Open();
                    string query = "DELETE FROM Products WHERE ProductId = :id";
                    using (OracleCommand cmd = new OracleCommand(query, conn))
                    {
                        cmd.Parameters.Add(new OracleParameter("id", selectedProductId));
                        cmd.ExecuteNonQuery();
                    }
                }

                LoadProductsFromDatabase();
                BtnCancel_Click(sender, e);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error deleting product: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnCancel_Click(object sender, EventArgs e)
        {
            txtProductName.Text = "";
            txtProductId.Text = "";
            txtQuantity.Text = "";
            txtPrice.Text = "";
            pictureBox1.Image = null;
            selectedImage = null;
            selectedProductId = -1;
            dataGridView1.ClearSelection();
        }

        private void DataGridView_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];
                selectedProductId = Convert.ToInt32(row.Cells["Id"].Value);
                txtProductId.Text = row.Cells["Id"].Value.ToString();
                txtProductName.Text = row.Cells["Name"].Value.ToString();
                txtQuantity.Text = row.Cells["Quantity"].Value.ToString();
                txtPrice.Text = row.Cells["Price"].Value.ToString();

                object imageData = row.Cells["Image"].Value;
                if (imageData != null && imageData != DBNull.Value)
                {
                    pictureBox1.Image = (Image)imageData;
                    try
                    {
                        using (MemoryStream ms = new MemoryStream())
                        {
                            pictureBox1.Image.Save(ms, System.Drawing.Imaging.ImageFormat.Png);
                            selectedImage = ms.ToArray();
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Error converting image to bytes: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        selectedImage = null;
                    }
                }
                else
                {
                    pictureBox1.Image = null;
                    selectedImage = null;
                }
            }
        }

        private void LoadProductsFromDatabase()
        {
            try
            {
                if (dataGridView1.Columns.Count == 0)
                {
                    InitializeDataGridViewColumns();
                }

                using (OracleConnection conn = new OracleConnection(connectionString))
                {
                    conn.Open();
                    string query = "SELECT ProductId, ProductName, Quantity, Price, ProductImage FROM Products";
                    using (OracleCommand cmd = new OracleCommand(query, conn))
                    {
                        using (OracleDataReader reader = cmd.ExecuteReader())
                        {
                            dataGridView1.Rows.Clear();
                            while (reader.Read())
                            {
                                int id = reader.GetInt32(0);
                                string name = reader.GetString(1);
                                int quantity = reader.GetInt32(2);
                                decimal price = reader.GetDecimal(3);
                                object imageData = reader["ProductImage"];
                                byte[] imageBytes = imageData != DBNull.Value ? (byte[])imageData : null;
                                Image image = null;
                                if (imageBytes != null)
                                {
                                    using (MemoryStream ms = new MemoryStream(imageBytes))
                                    {
                                        image = Image.FromStream(ms);
                                    }
                                }
                                dataGridView1.Rows.Add(id, name, quantity, price, image);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading products: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnBrowseImg_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog openFileDialog = new OpenFileDialog())
            {
                openFileDialog.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp";
                openFileDialog.Title = "Select Product Image";

                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        Image image = Image.FromFile(openFileDialog.FileName);
                        pictureBox1.Image = image;
                        using (MemoryStream ms = new MemoryStream())
                        {
                            image.Save(ms, image.RawFormat);
                            selectedImage = ms.ToArray();
                        }
                        // Update Add button state after image selection
                        TextFields_TextChanged(sender, e);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Error loading image: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }
    }
}