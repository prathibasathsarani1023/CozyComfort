using System;

namespace Manufacuter.de
{
    partial class BlanketModelsForm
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
            this.btnDelete = new System.Windows.Forms.Button();
            this.blanketsDataGridView = new System.Windows.Forms.DataGridView();
            this.btnClear = new System.Windows.Forms.Button();
            this.btnUpdate = new System.Windows.Forms.Button();
            this.btnAdd = new System.Windows.Forms.Button();
            this.priceNumericUpDown = new System.Windows.Forms.NumericUpDown();
            this.lblPrice = new System.Windows.Forms.Label();
            this.txtMaterial = new System.Windows.Forms.TextBox();
            this.materialTextBox = new System.Windows.Forms.Label();
            this.txtModelName = new System.Windows.Forms.TextBox();
            this.modelNameTextBox = new System.Windows.Forms.Label();
            this.btnStockManagement = new System.Windows.Forms.Button();
            this.btnProductionOrders = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.blanketsDataGridView)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.priceNumericUpDown)).BeginInit();
            this.SuspendLayout();
            // 
            // btnDelete
            // 
            this.btnDelete.Location = new System.Drawing.Point(466, 68);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(101, 26);
            this.btnDelete.TabIndex = 10;
            this.btnDelete.Text = "Delete";
            this.btnDelete.UseVisualStyleBackColor = true;
   //         this.btnDelete.Click += new System.EventHandler(this.btnDelete_ClickAsync);
            // 
            // blanketsDataGridView
            // 
            this.blanketsDataGridView.AllowUserToAddRows = false;
            this.blanketsDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.blanketsDataGridView.Location = new System.Drawing.Point(62, 109);
            this.blanketsDataGridView.Name = "blanketsDataGridView";
            this.blanketsDataGridView.RowHeadersWidth = 51;
            this.blanketsDataGridView.RowTemplate.Height = 24;
            this.blanketsDataGridView.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.blanketsDataGridView.Size = new System.Drawing.Size(802, 202);
            this.blanketsDataGridView.TabIndex = 9;
           // this.blanketsDataGridView.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.blanketsDataGridView_CellContentClick);
            // 
            // btnClear
            // 
            this.btnClear.Location = new System.Drawing.Point(626, 71);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(100, 23);
            this.btnClear.TabIndex = 8;
            this.btnClear.Text = "Clear Fields";
            this.btnClear.UseVisualStyleBackColor = true;
            this.btnClear.Click += new System.EventHandler(this.ClearButton_Click);
            // 
            // btnUpdate
            // 
            this.btnUpdate.Location = new System.Drawing.Point(326, 71);
            this.btnUpdate.Name = "btnUpdate";
            this.btnUpdate.Size = new System.Drawing.Size(86, 23);
            this.btnUpdate.TabIndex = 7;
            this.btnUpdate.Text = "Update";
            this.btnUpdate.UseVisualStyleBackColor = true;
            this.btnUpdate.Click += new System.EventHandler(this.UpdateButton_Click);
            // 
            // btnAdd
            // 
            this.btnAdd.Location = new System.Drawing.Point(178, 71);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(86, 26);
            this.btnAdd.TabIndex = 6;
            this.btnAdd.Text = "Add New";
            this.btnAdd.UseVisualStyleBackColor = true;
            this.btnAdd.Click += new System.EventHandler(this.AddButton_Click);
            // 
            // priceNumericUpDown
            // 
            this.priceNumericUpDown.DecimalPlaces = 2;
            this.priceNumericUpDown.Location = new System.Drawing.Point(677, 18);
            this.priceNumericUpDown.Maximum = new decimal(new int[] {
            10000,
            0,
            0,
            0});
            this.priceNumericUpDown.Name = "priceNumericUpDown";
            this.priceNumericUpDown.Size = new System.Drawing.Size(165, 22);
            this.priceNumericUpDown.TabIndex = 5;
            // 
            // lblPrice
            // 
            this.lblPrice.AutoSize = true;
            this.lblPrice.Location = new System.Drawing.Point(608, 20);
            this.lblPrice.Name = "lblPrice";
            this.lblPrice.Size = new System.Drawing.Size(41, 16);
            this.lblPrice.TabIndex = 4;
            this.lblPrice.Text = "Price:";
            // 
            // txtMaterial
            // 
            this.txtMaterial.Location = new System.Drawing.Point(387, 14);
            this.txtMaterial.Name = "txtMaterial";
            this.txtMaterial.Size = new System.Drawing.Size(165, 22);
            this.txtMaterial.TabIndex = 3;
            // 
            // materialTextBox
            // 
            this.materialTextBox.AutoSize = true;
            this.materialTextBox.Location = new System.Drawing.Point(323, 20);
            this.materialTextBox.Name = "materialTextBox";
            this.materialTextBox.Size = new System.Drawing.Size(58, 16);
            this.materialTextBox.TabIndex = 2;
            this.materialTextBox.Text = "Material:";
            // 
            // txtModelName
            // 
            this.txtModelName.Location = new System.Drawing.Point(124, 20);
            this.txtModelName.Name = "txtModelName";
            this.txtModelName.Size = new System.Drawing.Size(165, 22);
            this.txtModelName.TabIndex = 1;
            // 
            // modelNameTextBox
            // 
            this.modelNameTextBox.AutoSize = true;
            this.modelNameTextBox.Location = new System.Drawing.Point(20, 20);
            this.modelNameTextBox.Name = "modelNameTextBox";
            this.modelNameTextBox.Size = new System.Drawing.Size(88, 16);
            this.modelNameTextBox.TabIndex = 0;
            this.modelNameTextBox.Text = "Model Name:";
            // 
            // btnStockManagement
            // 
            this.btnStockManagement.BackColor = System.Drawing.Color.IndianRed;
            this.btnStockManagement.Location = new System.Drawing.Point(565, 330);
            this.btnStockManagement.Name = "btnStockManagement";
            this.btnStockManagement.Size = new System.Drawing.Size(173, 50);
            this.btnStockManagement.TabIndex = 3;
            this.btnStockManagement.Text = "Stock Management";
            this.btnStockManagement.UseVisualStyleBackColor = false;
            this.btnStockManagement.Click += new System.EventHandler(this.btClickStockManagement);
            // 
            // btnProductionOrders
            // 
            this.btnProductionOrders.BackColor = System.Drawing.Color.IndianRed;
            this.btnProductionOrders.Location = new System.Drawing.Point(744, 330);
            this.btnProductionOrders.Name = "btnProductionOrders";
            this.btnProductionOrders.Size = new System.Drawing.Size(155, 50);
            this.btnProductionOrders.TabIndex = 4;
            this.btnProductionOrders.Text = "Production Orders";
            this.btnProductionOrders.UseVisualStyleBackColor = false;
            this.btnProductionOrders.Click += new System.EventHandler(this.btClickProductionOrders);
            // 
            // BlanketModelsForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.RosyBrown;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(920, 450);
            this.Controls.Add(this.btnProductionOrders);
            this.Controls.Add(this.blanketsDataGridView);
            this.Controls.Add(this.btnDelete);
            this.Controls.Add(this.priceNumericUpDown);
            this.Controls.Add(this.btnClear);
            this.Controls.Add(this.lblPrice);
            this.Controls.Add(this.btnStockManagement);
            this.Controls.Add(this.txtMaterial);
            this.Controls.Add(this.btnUpdate);
            this.Controls.Add(this.materialTextBox);
            this.Controls.Add(this.txtModelName);
            this.Controls.Add(this.btnAdd);
            this.Controls.Add(this.modelNameTextBox);
            this.DoubleBuffered = true;
            this.Name = "BlanketModelsForm";
            this.Text = "Blanket Models";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.blanketsDataGridView)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.priceNumericUpDown)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        private async void  Form1_Load(object sender, EventArgs e)
        {
            await LoadBlankets();
        }

        private void btClickProductionOrders(object sender, EventArgs e)
        {
            Production_Orders Production_Orders= new Production_Orders();
            Production_Orders.Show();
        }

        private async void btClickStockManagement(object sender, EventArgs e)
        {

            Stock_Management stock_Management = new Stock_Management();
            stock_Management.Show();
        }



        #endregion
        private System.Windows.Forms.NumericUpDown priceNumericUpDown;
        private System.Windows.Forms.Label lblPrice;
        private System.Windows.Forms.TextBox txtMaterial;
        private System.Windows.Forms.Label materialTextBox;
        private System.Windows.Forms.TextBox txtModelName;
        private System.Windows.Forms.Label modelNameTextBox;
        private System.Windows.Forms.DataGridView blanketsDataGridView;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.Button btnUpdate;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnStockManagement;
        private System.Windows.Forms.Button btnProductionOrders;
        private System.Windows.Forms.Button btnDelete;
    }
}

