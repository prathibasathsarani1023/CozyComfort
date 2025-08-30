using System.Windows.Forms;

namespace DistributorDashboard
{
    partial class Manufacturer_Interaction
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

        private GroupBox grpCheckStock;
        private Label lblCheckStockBlanketId;
        private TextBox txtCheckStockBlanketId;
        private Button btnCheckManufacturer;
        private DataGridView dgvStockCheck;

        private GroupBox grpPlaceOrder;
        private Label lblPlaceOrderBlanketId;
        private TextBox txtPlaceOrderBlanketId;
        private Label lblQuantity;
        private NumericUpDown numQuantity;
        private Button btnPlaceOrder;

        private Button btnMyInventory;
        private Button btnSellerOrders;

        private void InitializeComponent()
        {
            this.grpCheckStock = new System.Windows.Forms.GroupBox();
            this.dgvStockCheck = new System.Windows.Forms.DataGridView();
            this.btnCheckManufacturer = new System.Windows.Forms.Button();
            this.txtCheckStockBlanketId = new System.Windows.Forms.TextBox();
            this.lblCheckStockBlanketId = new System.Windows.Forms.Label();
            this.grpPlaceOrder = new System.Windows.Forms.GroupBox();
            this.btnPlaceOrder = new System.Windows.Forms.Button();
            this.numQuantity = new System.Windows.Forms.NumericUpDown();
            this.lblQuantity = new System.Windows.Forms.Label();
            this.txtPlaceOrderBlanketId = new System.Windows.Forms.TextBox();
            this.lblPlaceOrderBlanketId = new System.Windows.Forms.Label();
            this.btnMyInventory = new System.Windows.Forms.Button();
            this.btnSellerOrders = new System.Windows.Forms.Button();
            this.grpCheckStock.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvStockCheck)).BeginInit();
            this.grpPlaceOrder.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numQuantity)).BeginInit();
            this.SuspendLayout();
            // 
            // grpCheckStock
            // 
            this.grpCheckStock.Controls.Add(this.dgvStockCheck);
            this.grpCheckStock.Controls.Add(this.btnCheckManufacturer);
            this.grpCheckStock.Controls.Add(this.txtCheckStockBlanketId);
            this.grpCheckStock.Controls.Add(this.lblCheckStockBlanketId);
            this.grpCheckStock.Location = new System.Drawing.Point(12, 12);
            this.grpCheckStock.Name = "grpCheckStock";
            this.grpCheckStock.Size = new System.Drawing.Size(548, 340);
            this.grpCheckStock.TabIndex = 0;
            this.grpCheckStock.TabStop = false;
            this.grpCheckStock.Text = "Check Orders";
            // 
            // dgvStockCheck
            // 
            this.dgvStockCheck.BackgroundColor = System.Drawing.SystemColors.ControlDark;
            this.dgvStockCheck.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvStockCheck.Location = new System.Drawing.Point(9, 111);
            this.dgvStockCheck.Name = "dgvStockCheck";
            this.dgvStockCheck.RowHeadersWidth = 51;
            this.dgvStockCheck.RowTemplate.Height = 24;
            this.dgvStockCheck.Size = new System.Drawing.Size(522, 208);
            this.dgvStockCheck.TabIndex = 3;
            // 
            // btnCheckManufacturer
            // 
            this.btnCheckManufacturer.BackColor = System.Drawing.Color.MistyRose;
            this.btnCheckManufacturer.Location = new System.Drawing.Point(381, 74);
            this.btnCheckManufacturer.Name = "btnCheckManufacturer";
            this.btnCheckManufacturer.Size = new System.Drawing.Size(150, 28);
            this.btnCheckManufacturer.TabIndex = 2;
            this.btnCheckManufacturer.Text = "Check Order\r\n";
            this.btnCheckManufacturer.UseVisualStyleBackColor = false;
            this.btnCheckManufacturer.Click += new System.EventHandler(this.btnCheckManufacturer_Click);
            // 
            // txtCheckStockBlanketId
            // 
            this.txtCheckStockBlanketId.Location = new System.Drawing.Point(85, 27);
            this.txtCheckStockBlanketId.Name = "txtCheckStockBlanketId";
            this.txtCheckStockBlanketId.Size = new System.Drawing.Size(150, 22);
            this.txtCheckStockBlanketId.TabIndex = 1;
            // 
            // lblCheckStockBlanketId
            // 
            this.lblCheckStockBlanketId.AutoSize = true;
            this.lblCheckStockBlanketId.Location = new System.Drawing.Point(6, 30);
            this.lblCheckStockBlanketId.Name = "lblCheckStockBlanketId";
            this.lblCheckStockBlanketId.Size = new System.Drawing.Size(71, 16);
            this.lblCheckStockBlanketId.TabIndex = 0;
            this.lblCheckStockBlanketId.Text = "Blanket ID:";
            // 
            // grpPlaceOrder
            // 
            this.grpPlaceOrder.Controls.Add(this.btnPlaceOrder);
            this.grpPlaceOrder.Controls.Add(this.numQuantity);
            this.grpPlaceOrder.Controls.Add(this.lblQuantity);
            this.grpPlaceOrder.Controls.Add(this.txtPlaceOrderBlanketId);
            this.grpPlaceOrder.Controls.Add(this.lblPlaceOrderBlanketId);
            this.grpPlaceOrder.Location = new System.Drawing.Point(593, 12);
            this.grpPlaceOrder.Name = "grpPlaceOrder";
            this.grpPlaceOrder.Size = new System.Drawing.Size(329, 340);
            this.grpPlaceOrder.TabIndex = 1;
            this.grpPlaceOrder.TabStop = false;
            this.grpPlaceOrder.Text = "Place order ";
            // 
            // btnPlaceOrder
            // 
            this.btnPlaceOrder.BackColor = System.Drawing.Color.MistyRose;
            this.btnPlaceOrder.Location = new System.Drawing.Point(114, 199);
            this.btnPlaceOrder.Name = "btnPlaceOrder";
            this.btnPlaceOrder.Size = new System.Drawing.Size(150, 28);
            this.btnPlaceOrder.TabIndex = 4;
            this.btnPlaceOrder.Text = "Place Order";
            this.btnPlaceOrder.UseVisualStyleBackColor = false;
            this.btnPlaceOrder.Click += new System.EventHandler(this.btnPlaceOrder_Click);
            // 
            // numQuantity
            // 
            this.numQuantity.Location = new System.Drawing.Point(100, 78);
            this.numQuantity.Name = "numQuantity";
            this.numQuantity.Size = new System.Drawing.Size(150, 22);
            this.numQuantity.TabIndex = 3;
            // 
            // lblQuantity
            // 
            this.lblQuantity.AutoSize = true;
            this.lblQuantity.Location = new System.Drawing.Point(24, 80);
            this.lblQuantity.Name = "lblQuantity";
            this.lblQuantity.Size = new System.Drawing.Size(58, 16);
            this.lblQuantity.TabIndex = 2;
            this.lblQuantity.Text = "Quantity:";
            // 
            // txtPlaceOrderBlanketId
            // 
            this.txtPlaceOrderBlanketId.Location = new System.Drawing.Point(114, 39);
            this.txtPlaceOrderBlanketId.Name = "txtPlaceOrderBlanketId";
            this.txtPlaceOrderBlanketId.Size = new System.Drawing.Size(150, 22);
            this.txtPlaceOrderBlanketId.TabIndex = 1;
            // 
            // lblPlaceOrderBlanketId
            // 
            this.lblPlaceOrderBlanketId.AutoSize = true;
            this.lblPlaceOrderBlanketId.Location = new System.Drawing.Point(24, 42);
            this.lblPlaceOrderBlanketId.Name = "lblPlaceOrderBlanketId";
            this.lblPlaceOrderBlanketId.Size = new System.Drawing.Size(71, 16);
            this.lblPlaceOrderBlanketId.TabIndex = 0;
            this.lblPlaceOrderBlanketId.Text = "Blanket ID:";
            // 
            // btnMyInventory
            // 
            this.btnMyInventory.BackColor = System.Drawing.Color.PaleVioletRed;
            this.btnMyInventory.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnMyInventory.Location = new System.Drawing.Point(620, 416);
            this.btnMyInventory.Name = "btnMyInventory";
            this.btnMyInventory.Size = new System.Drawing.Size(120, 63);
            this.btnMyInventory.TabIndex = 2;
            this.btnMyInventory.Text = "My Inventory";
            this.btnMyInventory.UseVisualStyleBackColor = false;
            this.btnMyInventory.Click += new System.EventHandler(this.btnMyInventory_Click);
            // 
            // btnSellerOrders
            // 
            this.btnSellerOrders.BackColor = System.Drawing.Color.PaleVioletRed;
            this.btnSellerOrders.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSellerOrders.Location = new System.Drawing.Point(781, 416);
            this.btnSellerOrders.Name = "btnSellerOrders";
            this.btnSellerOrders.Size = new System.Drawing.Size(120, 65);
            this.btnSellerOrders.TabIndex = 3;
            this.btnSellerOrders.Text = "Seller Orders";
            this.btnSellerOrders.UseVisualStyleBackColor = false;
            this.btnSellerOrders.Click += new System.EventHandler(this.btnSellerOrders_Click);
            // 
            // Manufacturer_Interaction
            // 
            this.BackColor = System.Drawing.Color.RosyBrown;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(934, 503);
            this.Controls.Add(this.btnSellerOrders);
            this.Controls.Add(this.btnMyInventory);
            this.Controls.Add(this.grpPlaceOrder);
            this.Controls.Add(this.grpCheckStock);
            this.Name = "Manufacturer_Interaction";
            this.Text = "Manufacturer Interaction";
            this.Load += new System.EventHandler(this.Manufacturer_Interaction_Load);
            this.grpCheckStock.ResumeLayout(false);
            this.grpCheckStock.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvStockCheck)).EndInit();
            this.grpPlaceOrder.ResumeLayout(false);
            this.grpPlaceOrder.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numQuantity)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion
    }
}
