using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MongoDB.Bson;
using MongoDB.Driver;

namespace WindowsFormsApp1
{
    public partial class LocalProducerreviewForm: Form
    {
        private readonly IMongoCollection<BsonDocument> _reviewCollection;
        public LocalProducerreviewForm()
        {
            InitializeComponent();
            try
            {
                var client = new MongoClient("mongodb://localhost:27017");
                var database = client.GetDatabase("ReviewsDB");
                _reviewCollection = database.GetCollection<BsonDocument>("Reviews");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to connect to MongoDB: {ex.Message}", "Connection Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            LoadReviews();
        }

        private void LoadReviews()
        {
            try
            {
                if (_reviewCollection == null)
                {
                    MessageBox.Show("MongoDB connection not established", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                var reviews = _reviewCollection.Find(new BsonDocument()).ToList();
                dataGridView1.Rows.Clear();

                // Configure columns if not already done
                if (dataGridView1.Columns.Count == 0)
                {
                    dataGridView1.Columns.Add("Id", "ID");
                    dataGridView1.Columns.Add("Name", "Name");
                    dataGridView1.Columns.Add("Comment", "Comment");
                    dataGridView1.Columns.Add("Rating", "Rating");

                    // Set column widths
                    dataGridView1.Columns["Id"].Visible = false;
                    dataGridView1.Columns["Name"].Width = 110; // Width for Name column
                    dataGridView1.Columns["Comment"].Width = 300; // Wider for Comment column
                    dataGridView1.Columns["Rating"].Width = 70; // Smaller for Rating column
                }

                // Add reviews to DataGridView
                foreach (var review in reviews)
                {
                    string id = review["_id"].ToString();
                    string name = review.Contains("Name") ? review["Name"].ToString() : "(No name)";
                    string comment = review.Contains("Comment") ? review["Comment"].ToString() : "";
                    string rating = review.Contains("Rating") ? review["Rating"].ToString() : "0";
                    dataGridView1.Rows.Add(id, name, comment, rating);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading reviews: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
