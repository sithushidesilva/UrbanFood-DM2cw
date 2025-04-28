namespace WindowsFormsApp1
{
    partial class LocalProducerordersForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.dgvCustomerOrders = new System.Windows.Forms.DataGridView();
            this.lblViewOrders = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCustomerOrders)).BeginInit();
            this.SuspendLayout();
            // 
            // dgvCustomerOrders
            // 
            this.dgvCustomerOrders.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvCustomerOrders.Location = new System.Drawing.Point(30, 90);
            this.dgvCustomerOrders.Name = "dgvCustomerOrders";
            this.dgvCustomerOrders.RowHeadersWidth = 62;
            this.dgvCustomerOrders.RowTemplate.Height = 28;
            this.dgvCustomerOrders.Size = new System.Drawing.Size(1019, 400);
            this.dgvCustomerOrders.TabIndex = 3;
            // 
            // lblViewOrders
            // 
            this.lblViewOrders.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lblViewOrders.AutoSize = true;
            this.lblViewOrders.Font = new System.Drawing.Font("Arial Rounded MT Bold", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblViewOrders.Location = new System.Drawing.Point(25, 15);
            this.lblViewOrders.Name = "lblViewOrders";
            this.lblViewOrders.Size = new System.Drawing.Size(278, 28);
            this.lblViewOrders.TabIndex = 2;
            this.lblViewOrders.Text = "View Customer Orders";
            // 
            // LocalProducerordersForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1085, 532);
            this.Controls.Add(this.dgvCustomerOrders);
            this.Controls.Add(this.lblViewOrders);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "LocalProducerordersForm";
            this.Text = "LocalProducerordersForm";
            ((System.ComponentModel.ISupportInitialize)(this.dgvCustomerOrders)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dgvCustomerOrders;
        private System.Windows.Forms.Label lblViewOrders;
    }
}