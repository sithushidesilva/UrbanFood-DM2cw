using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;
using MongoDB.Bson;
using MongoDB.Driver;

namespace WindowsFormsApp1
{
    public partial class ReviewsForm: Form
    {
        private readonly IMongoCollection<BsonDocument> _reviewCollection;
        private string _selectedId = string.Empty;
        public ReviewsForm()
        {
            InitializeComponent();
            try
            {
                var client = new MongoClient("mongodb://localhost:27017"); // Update with your MongoDB connection string
                var database = client.GetDatabase("ReviewsDB");
                _reviewCollection = database.GetCollection<BsonDocument>("Reviews");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to connect to MongoDB: {ex.Message}", "Connection Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            LoadReviews();
        }

        private void ConnectToMongoDB()
        {
            

        }

        private void ReviewsForm_Load(object sender, EventArgs e)
        {
            LoadReviews();
        }

        private void LoadReviews()
        {
            try
            {
                var reviews = _reviewCollection.Find(new BsonDocument()).ToList();
                dataGridView1.Rows.Clear();

                // Configure columns if not already done
                if (dataGridView1.Columns.Count == 0)
                {
                    dataGridView1.Columns.Add("Id", "ID");
                    dataGridView1.Columns.Add("Name", "Name");
                    dataGridView1.Columns.Add("Comment", "Comment");
                    dataGridView1.Columns.Add("Rating", "Rating");
                    dataGridView1.Columns["Id"].Visible = false;
                }

                // Add reviews to DataGridView
                foreach (var review in reviews)
                {
                    string id = review["_id"].ToString();

                    // Check if each field exists in the document before accessing
                    string name = review.Contains("Name") ? review["Name"].ToString() : "(No name)";
                    string comment = review.Contains("Comment") ? review["Comment"].ToString() : "";
                    string rating = review.Contains("Rating") ? review["Rating"].ToString() : "0";

                    dataGridView1.Rows.Add(id, name, comment, rating);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading reviews: {ex.Message}", "Error");
            }
        }
        
          
        

        // Update button click event
        private void button2_Click(object sender, EventArgs e)
        {

        }


        private void ClearForm()
        {
            txtName.Text = string.Empty;
            txtComment.Text = string.Empty;
            numRating.Text = "1";
        }

        // Clear checkbox event
        private void chkClear_CheckedChanged(object sender, EventArgs e)
        {

        }



        // Method to load a review for editing
        public void LoadReview(string reviewId)
        {

        }

        private void Review_Load(object sender, EventArgs e)
        {

        }

        private void chkClear_CheckedChanged_1(object sender, EventArgs e)
        {
            if (chkClear.Checked)
            {
                // Clear the comment text box
                txtComment.Text = string.Empty;
            }
        }

        private void btnSubmit_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtName.Text))
                {
                    MessageBox.Show("Please enter your name", "Validation Error");
                    return;
                }

                var document = new BsonDocument
                {
                    { "Name", txtName.Text },
                    { "Comment", txtComment.Text },
                    { "Rating", int.Parse(numRating.Text) }
                };

                _reviewCollection.InsertOne(document);
                MessageBox.Show("Review submitted successfully!");

                // Clear form and refresh grid
                ClearForm();
                LoadReviews();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error submitting review: {ex.Message}", "Error");
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                // Make sure a row is selected
                if (dataGridView1.SelectedRows.Count == 0)
                {
                    MessageBox.Show("Please select a review to delete", "Selection Required");
                    return;
                }

                // Get the ID from the selected row
                string id = dataGridView1.SelectedRows[0].Cells["Id"].Value.ToString();

                var filter = Builders<BsonDocument>.Filter.Eq("_id", ObjectId.Parse(id));
                _reviewCollection.DeleteOne(filter);

                MessageBox.Show("Review deleted successfully!");

                // Clear form and refresh grid
                ClearForm();
                LoadReviews();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error deleting review: {ex.Message}", "Error");
            }
        }
    }
}
