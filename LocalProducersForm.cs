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
    public partial class LocalProducersForm: Form
    {
        public LocalProducersForm()
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterScreen;
        }

        private void LocalProducersForm_Load(object sender, EventArgs e)
        {

        }

        private void btnProducts_Click(object sender, EventArgs e)
        {
            mainpanel.Controls.Clear();
            LocalProducersAddProductsForm form = new LocalProducersAddProductsForm();
            form.TopLevel = false;
            mainpanel.Controls.Add(form);
            form.Show();
        }

        private void label2_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btnOrders_Click(object sender, EventArgs e)
        {
            mainpanel.Controls.Clear();
            LocalProducerordersForm form = new LocalProducerordersForm();
            form.TopLevel = false;
            mainpanel.Controls.Add(form);
            form.Show();
        }

        private void btnReviews_Click(object sender, EventArgs e)
        {
            mainpanel.Controls.Clear();
            LocalProducerreviewForm form = new LocalProducerreviewForm();
            form.TopLevel = false;
            mainpanel.Controls.Add(form);
            form.Show();
        }
    }
}
