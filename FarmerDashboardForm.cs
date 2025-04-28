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
    public partial class FarmerDashboardForm: Form
    {
        public FarmerDashboardForm()
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterScreen;
        }

        public void LoadForm(object Form)
        {
            
        }
        
        private void btnDashboard_Click(object sender, EventArgs e)
        {
            mainpanel.Controls.Clear();
            FarmerHomeForm form = new FarmerHomeForm();
            form.TopLevel = false;
            mainpanel.Controls.Add(form);
            form.Show();
        }
        private void btnProducts_Click(object sender, EventArgs e)
        {
            mainpanel.Controls.Clear();
            ProductsForm form = new ProductsForm();
            form.TopLevel = false;
            mainpanel.Controls.Add(form);
            form.Show();
        }
       
        private void panel1_Paint(object sender, PaintEventArgs e)
        {
            
        }

        private void btnOrders_Click(object sender, EventArgs e)
        {
            mainpanel.Controls.Clear();
            OrdersForm form = new OrdersForm();
            form.TopLevel = false;
            mainpanel.Controls.Add(form);
            form.Show();
        }
        private void lblClose_Click(object sender, EventArgs e)
        {
           
        }

        private void label2_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btnReviews_Click(object sender, EventArgs e)
        {
            mainpanel.Controls.Clear();
            FarmerViewReviewsForm form = new FarmerViewReviewsForm();
            form.TopLevel = false;
            mainpanel.Controls.Add(form);
            form.Show();
        }
    }
}
