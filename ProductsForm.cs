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
    public partial class ProductsForm : Form
    {
        private string connectionString = "User Id=system;Password=sys123;" +
            "Data Source=(DESCRIPTION=(ADDRESS=(PROTOCOL=TCP)" +
            "(HOST=localhost)(PORT=1521))(CONNECT_DATA=" +
            "(SERVICE_NAME=XEPDB1)));";
        private int selectedProductId = -1;
        private byte[] selectedImage;

        public ProductsForm()
        {
            InitializeComponent();
            selectedImage = null;
            // Ensure controls resize with the form
            this.Resize += ProductsForm_Resize;
        }

        private void ProductsForm_Load(object sender, EventArgs e)
        {
            // Initialize DataGridView columns with explicit widths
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


            // Configure DataGridView to prevent editing
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.MultiSelect = false;
            dataGridView1.ReadOnly = true;
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AllowUserToDeleteRows = false;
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

            LoadProductsFromDatabase();
        }

        private void ProductsForm_Resize(object sender, EventArgs e)
        {
            // Adjust the DataGridView size to fit the form
            if (dataGridView1 != null)
            {
                dataGridView1.Width = this.ClientSize.Width - dataGridView1.Left - 10; // 10 for padding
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
            if (selectedProductId == -1)
            {
                MessageBox.Show("Please select a product to update.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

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
                        cmd.ExecuteNonQuery();
                    }
                }

                LoadProductsFromDatabase();
                BtnCancel_Click(sender, e);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error updating product: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (selectedProductId == -1)
            {
                MessageBox.Show("Please select a product to delete.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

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
                    pictureBox1.Image = (Image)imageData; // Directly assign the Image
                    // Convert the Image to byte[] for selectedImage with error handling
                    try
                    {
                        using (MemoryStream ms = new MemoryStream())
                        {
                            // Use a specific format (e.g., PNG) to avoid RawFormat issues
                            pictureBox1.Image.Save(ms, System.Drawing.Imaging.ImageFormat.Png);
                            selectedImage = ms.ToArray();
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Error converting image to bytes: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        selectedImage = null; // Fallback: set to null to avoid update issues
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