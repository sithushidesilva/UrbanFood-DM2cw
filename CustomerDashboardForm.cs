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
using static System.Windows.Forms.VisualStyles.VisualStyleElement.TextBox;
using Oracle.ManagedDataAccess.Client;

namespace WindowsFormsApp1
{
    public partial class CustomerDashboardForm : Form
    {
        private readonly string _connectionString = "User Id=system;Password=sys123;" +
            "Data Source=(DESCRIPTION=(ADDRESS=(PROTOCOL=TCP)" +
            "(HOST=localhost)(PORT=1521))(CONNECT_DATA=" +
            "(SERVICE_NAME=XEPDB1)));";
        private readonly string _userId = "1";

        public CustomerDashboardForm()
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterScreen;
            LoadProductsIntoPanel();
        }

        private void btnCart_Click(object sender, EventArgs e)
        {
            panelcenter.Controls.Clear();
            CartForm form = new CartForm(_userId);
            form.TopLevel = false;
            panelcenter.Controls.Add(form);
            form.Show();
        }

        private void btnHome_Click(object sender, EventArgs e)
        {
            LoadProductsIntoPanel();
        }

        private void btnPayment_Click(object sender, EventArgs e)
        {
            panelcenter.Controls.Clear();
            PaymentForm form = new PaymentForm(_userId);
            form.TopLevel = false;
            panelcenter.Controls.Add(form);
            form.Show();
        }

        private void btnReviews_Click(object sender, EventArgs e)
        {
            panelcenter.Controls.Clear();
            ReviewsForm form = new ReviewsForm();
            form.TopLevel = false;
            panelcenter.Controls.Add(form);
            form.Show();
        }

        private void lblClose_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btnViewProducts_Click(object sender, EventArgs e)
        {
            LoadProductsIntoPanel();
        }

        public void LoadProductsIntoPanel()
        {
            panelcenter.Controls.Clear();

            FlowLayoutPanel flowPanel = new FlowLayoutPanel
            {
                Location = new Point(0, 0),
                Size = panelcenter.Size,
                AutoScroll = true,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = true
            };

            try
            {
                using (OracleConnection connection = new OracleConnection(_connectionString))
                {
                    connection.Open();
                    string query = "SELECT ProductId, ProductName, Quantity, Price, ProductImage FROM Products";
                    using (OracleCommand cmd = new OracleCommand(query, connection))
                    {
                        using (OracleDataReader reader = cmd.ExecuteReader())
                        {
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

                                Panel productCard = new Panel
                                {
                                    Size = new Size(150, 250),
                                    BorderStyle = BorderStyle.FixedSingle,
                                    Margin = new Padding(10)
                                };

                                PictureBox pictureBox = new PictureBox
                                {
                                    Location = new Point(5, 5),
                                    Size = new Size(140, 100),
                                    SizeMode = PictureBoxSizeMode.Zoom,
                                    Image = image
                                };
                                productCard.Controls.Add(pictureBox);

                                Label lblId = new Label
                                {
                                    Location = new Point(5, 110),
                                    Size = new Size(140, 20),
                                    Text = $"Id: {id}",
                                    TextAlign = ContentAlignment.MiddleLeft
                                };
                                productCard.Controls.Add(lblId);

                                Label lblName = new Label
                                {
                                    Location = new Point(5, 130),
                                    Size = new Size(140, 20),
                                    Text = $"Name: {name}",
                                    TextAlign = ContentAlignment.MiddleLeft
                                };
                                productCard.Controls.Add(lblName);

                                Label lblQuantity = new Label
                                {
                                    Location = new Point(5, 150),
                                    Size = new Size(140, 20),
                                    Text = $"Qty: {quantity}",
                                    TextAlign = ContentAlignment.MiddleLeft
                                };
                                productCard.Controls.Add(lblQuantity);

                                Label lblPrice = new Label
                                {
                                    Location = new Point(5, 170),
                                    Size = new Size(140, 20),
                                    Text = $"Price: Rs.{price}",
                                    TextAlign = ContentAlignment.MiddleLeft
                                };
                                productCard.Controls.Add(lblPrice);

                                Button btnAddToCart = new Button
                                {
                                    Location = new Point(5, 200),
                                    Size = new Size(140, 30),
                                    Text = "Add to Cart",
                                    Tag = new CartItem(id, name, price, 1, image)
                                };
                                btnAddToCart.Click += (s, ev) =>
                                {
                                    // Check if product ID already exists in cart
                                    if (Cart.Items.Any(item => item.ProductId == id))
                                    {
                                        MessageBox.Show("This product is already in the cart.", "Duplicate Product",
                                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                                        return;
                                    }

                                    // Add new item since it doesn't exist
                                    Cart.Items.Add(new CartItem(id, name, price, 1, image));

                                    // Display cart contents
                                    if (Cart.Items.Count == 0)
                                    {
                                        Console.WriteLine("Cart is empty.");
                                    }
                                    else
                                    {
                                        foreach (var item in Cart.Items)
                                        {
                                            Console.WriteLine(item);
                                        }
                                    }
                                };
                                productCard.Controls.Add(btnAddToCart);

                                flowPanel.Controls.Add(productCard);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading products: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            panelcenter.Controls.Add(flowPanel);
        }
    }


}