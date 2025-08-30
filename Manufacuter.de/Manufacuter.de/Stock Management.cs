// =======================================================================================
// !! FINAL VERSION !!
// This code has been updated to exactly match the method names in your .Designer.cs file.
// Please replace the code in your 'Stock Management.cs' file, then Rebuild the solution.
// This should fix the issue where the buttons and ComboBox do not work.
// =======================================================================================

using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Manufacuter.de
{
    public partial class Stock_Management : Form
    {
        private static readonly HttpClient httpClient = new HttpClient();

        static Stock_Management()
        {
            httpClient = new HttpClient();
            // The configuration is moved here. It is now safe.
            httpClient.BaseAddress = new Uri("https://localhost:7212");
        }

        //public Stock_Management()
        //{
        //    InitializeComponent();
        //    httpClient.BaseAddress = new Uri("https://localhost:7212");
        //    // AppEvents functionality is temporarily commented out to ensure stability.
        //    // AppEvents.BlanketsChanged += HandleBlanketsChanged;
        //}

        public Stock_Management()
        {
            InitializeComponent();
            // The line 'httpClient.BaseAddress = ...' has been REMOVED from here.

            // AppEvents functionality is temporarily commented out to ensure stability.
            // AppEvents.BlanketsChanged += HandleBlanketsChanged;
        }

        // This method runs automatically when the form opens
        private async void Stock_Management_Load(object sender, EventArgs e)
        {
            await LoadBlanketModels();
        }

        // This handler can be re-enabled later for live updates.
        // private async void HandleBlanketsChanged(object sender, EventArgs e)
        // {
        //     await LoadBlanketModels();
        // }

        // --- Model Classes ---
        public class Blanket
        {
            public int Id { get; set; }
            public string ModelName { get; set; }
        }

        public class StockUpdate
        {
            public decimal QuantityChange { get; set; }
        }

        public class StockDetails
        {
            public int Id { get; set; }
            public int BlanketId { get; set; }
            public int Quantity { get; set; }
            public int ProductionCapacityPerWeek { get; set; }
        }

        // --- Navigation ---
        // This name now matches your designer file
        private void btnBlanketModels_Click(object sender, EventArgs e)
        {
            using (var blanketForm = new BlanketModelsForm())
            {
                blanketForm.ShowDialog();
            }
        }

        // This name now matches your designer file
        private void btnProductionOrders_Click(object sender, EventArgs e)
        {
            using (var productionOrdersForm = new Production_Orders())
            {
                productionOrdersForm.ShowDialog();
            }
        }

        // --- Stock Control Event Handlers ---
        // This name now matches your designer file
        private async void btnIncreaseStock_Click(object sender, EventArgs e)
        {
            await UpdateStock(true);
        }

        // This name now matches your designer file
        private async void btnDecreaseStock_Click(object sender, EventArgs e)
        {
            await UpdateStock(false);
        }

        // This event fires when you select a new item in the ComboBox
        private async void cmbStockBlanket_SelectionChangeCommitted(object sender, EventArgs e)
        {
            if (cmbStockBlanket.SelectedValue is int blanketId)
            {
                await LoadStockDetails(blanketId);
            }
        }

        private async Task UpdateStock(bool isIncrease)
        {
            try
            {
                if (cmbStockBlanket.SelectedValue is int blanketId)
                {
                    
                    HttpResponseMessage getResponse = await httpClient.GetAsync($"/api/Stock/{blanketId}");
                    if (!getResponse.IsSuccessStatusCode)
                    {
                        MessageBox.Show("Could not retrieve current stock details to perform update.", "API Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    var currentStock = await getResponse.Content.ReadFromJsonAsync<Stock>();
                    if (currentStock == null)
                    {
                        MessageBox.Show("Stock data not found.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    // --- STEP 2: Calculate the new quantity ---
                    int quantityChange = (int)numStockChange.Value;
                    int newTotalQuantity = currentStock.Quantity + (isIncrease ? quantityChange : -quantityChange);

                    if (newTotalQuantity < 0)
                    {
                        MessageBox.Show("This action would result in negative stock. Please enter a smaller value.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    // --- STEP 3: PUT the full updated object ---
                    // Create the DTO with the *new total quantity* and existing production capacity
                    var stockUpdateData = new
                    {
                        Quantity = newTotalQuantity,
                        ProductionCapacityPerWeek = currentStock.ProductionCapacityPerWeek
                    };

                    string apiUrl = $"/api/Stock/{blanketId}";
                    HttpResponseMessage putResponse = await httpClient.PutAsJsonAsync(apiUrl, stockUpdateData);

                    if (putResponse.IsSuccessStatusCode)
                    {
                        MessageBox.Show("Stock updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        await LoadStockDetails(blanketId);
                    }
                    else
                    {
                        string errorMessage = await putResponse.Content.ReadAsStringAsync();
                        MessageBox.Show($"Error updating stock: {putResponse.StatusCode}\n{errorMessage}", "API Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                else
                {
                    MessageBox.Show("Please select a blanket.", "Selection Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An application error occurred: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }



        private async Task AddNewStockItem()
        {
          
            if (cmbStockBlanket.SelectedValue is int blanketId)
            {
                
                int initialQuantity = (int)numStockChange.Value;
                int productionCapacity = int.Parse(txtProductionCap.Text.Trim());
                if (initialQuantity >= 0) 
                {
                    
                    HttpResponseMessage getResponse = await httpClient.GetAsync($"/api/Stock/{blanketId}");

                    
                    if (getResponse.IsSuccessStatusCode)
                    {
                        MessageBox.Show("Stock for this blanket already exists. Please use the 'Increase' or 'Decrease' buttons to update the quantity.", "Item Exists", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    
                    else
                    {
                        
                        if (getResponse.StatusCode == System.Net.HttpStatusCode.NotFound)
                        {

                            var newStockData = new StockCreateDto
                            {
                                BlanketId = blanketId,
                                Quantity = initialQuantity,
                                ProductionCapacityPerWeek = productionCapacity
                            };

                            HttpResponseMessage postResponse = await httpClient.PostAsJsonAsync("/api/stock", newStockData);

                            if (postResponse.IsSuccessStatusCode)
                            {
                                MessageBox.Show("New stock item added successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                await LoadStockDetails(blanketId);
                            }
                            else
                            {
                                string errorMessage = await postResponse.Content.ReadAsStringAsync();
                                MessageBox.Show($"Error adding stock item: {postResponse.StatusCode}\n{errorMessage}", "API Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }
                        }
                        else
                        {
                            // Handle other unexpected errors during the check.
                            MessageBox.Show("An error occurred while checking for existing stock. Please try again.", "API Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
                else
                {
                    MessageBox.Show("Initial quantity cannot be negative.", "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            else
            {
                MessageBox.Show("Please select a blanket to add to stock.", "Selection Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

       
        private async void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                await AddNewStockItem();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An application error occurred: {ex.Message}", "Application Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // You will need a simple Stock class on your client to deserialize the GET response
        public class Stock
        {
            public int Id { get; set; }
            public int BlanketId { get; set; }
            public int Quantity { get; set; }
            public int ProductionCapacityPerWeek { get; set; }
        }

        private async Task LoadBlanketModels()
        {
            try
            {
                var blankets = await httpClient.GetFromJsonAsync<List<Blanket>>("/api/Blankets");

                cmbStockBlanket.DataSource = blankets;
                cmbStockBlanket.DisplayMember = "ModelName";
                cmbStockBlanket.ValueMember = "Id";

                // This block automatically loads the stock details for the first item in the list
                if (cmbStockBlanket.Items.Count > 0)
                {
                    cmbStockBlanket.SelectedIndex = 0;
                    if (cmbStockBlanket.SelectedValue is int blanketId)
                    {
                        await LoadStockDetails(blanketId);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to load blanket models: {ex.Message}", "API Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async Task LoadStockDetails(int blanketId)
        {
            try
            {
                var stock = await httpClient.GetFromJsonAsync<StockDetails>($"/api/Stock/{blanketId}");
                dgvStock.DataSource = new List<StockDetails> { stock };
            }
            catch (System.Net.Http.HttpRequestException)
            {
                dgvStock.DataSource = null;
            }
            catch (Exception ex)
            {
                dgvStock.DataSource = null;
                MessageBox.Show($"Failed to load stock details: {ex.Message}", "API Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void btnProductionOrders_Click_1(object sender, EventArgs e)
        {
            Stock_Management stock_Management = new Stock_Management();
            stock_Management.Show();
        }

    }
}
