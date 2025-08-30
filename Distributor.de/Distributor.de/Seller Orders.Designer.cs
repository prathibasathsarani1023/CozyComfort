using System.Windows.Forms;

namespace DistributorDashboard // Corrected namespace
{
    partial class Seller_Orders
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code
        private Button btnRefreshOrders;

        private void InitializeComponent()
        {
            this.btnRefreshOrders = new System.Windows.Forms.Button();
            this.dataGridViewSellerOrders = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewSellerOrders)).BeginInit();
            this.SuspendLayout();
            // 
            // btnRefreshOrders
            // 
            this.btnRefreshOrders.BackColor = System.Drawing.Color.MistyRose;
            this.btnRefreshOrders.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRefreshOrders.Location = new System.Drawing.Point(70, 399);
            this.btnRefreshOrders.Name = "btnRefreshOrders";
            this.btnRefreshOrders.Size = new System.Drawing.Size(121, 67);
            this.btnRefreshOrders.TabIndex = 1;
            this.btnRefreshOrders.Text = "Refresh";
            this.btnRefreshOrders.UseVisualStyleBackColor = false;
            this.btnRefreshOrders.Click += new System.EventHandler(this.BtnRefreshOrders_Click);
            // 
            // dataGridViewSellerOrders
            // 
            this.dataGridViewSellerOrders.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewSellerOrders.Location = new System.Drawing.Point(57, 45);
            this.dataGridViewSellerOrders.Name = "dataGridViewSellerOrders";
            this.dataGridViewSellerOrders.RowHeadersWidth = 51;
            this.dataGridViewSellerOrders.RowTemplate.Height = 24;
            this.dataGridViewSellerOrders.Size = new System.Drawing.Size(809, 312);
            this.dataGridViewSellerOrders.TabIndex = 2;
            // 
            // Seller_Orders
            // 
            this.BackColor = System.Drawing.Color.RosyBrown;
            this.ClientSize = new System.Drawing.Size(912, 478);
            this.Controls.Add(this.dataGridViewSellerOrders);
            this.Controls.Add(this.btnRefreshOrders);
            this.Name = "Seller_Orders";
            this.Text = "Seller Orders";
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewSellerOrders)).EndInit();
            this.ResumeLayout(false);

        }
        #endregion

        private DataGridView dataGridViewSellerOrders;
    }
}
