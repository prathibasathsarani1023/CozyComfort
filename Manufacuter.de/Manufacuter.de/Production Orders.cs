using Manufacuter.de;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static Manufacuter.de.BlanketModelsForm;

namespace Manufacuter.de
{
    public partial class Production_Orders : Form
    {
        private readonly ManufacturerApiService _apiService = new ManufacturerApiService();
        private static readonly HttpClient httpClient = new HttpClient();

        static Production_Orders()
        {
            httpClient = new HttpClient
            {
                // The configuration is moved here. It is now safe.
                BaseAddress = new Uri("https://localhost:7212")
            };
        }
        public Production_Orders()
        {
            InitializeComponent();
            
        }

        public class Order
        {
            public int OrderId { get; set; }
            //public int SellerId { get; set; }
            public int BlanketId { get; set; }
            public int Quantity { get; set; }
            public string Status { get; set; }
            public DateTime OrderDate { get; set; }
        }


        private async Task LoadBlankets()
        {
            try
            {
                var Orders = await httpClient.GetFromJsonAsync<List<Order>>("/api/Orders");
                dgvOrders.DataSource = Orders;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to load Orders: {ex.Message}", "API Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btClickBlanketModels(object sender, EventArgs e)
        {
            BlanketModelsForm form1 = new BlanketModelsForm();
            form1.Show();
        }

        private void btClickStockmanagement(object sender, EventArgs e)
        {
            Stock_Management stock_Management = new Stock_Management();
            stock_Management.Show();
        }

        private void btnRefreshOrders_Click(object sender, EventArgs e)
        {
            _ = LoadBlankets();
        }

        private async Task button1_ClickAsync(object sender, EventArgs e)
        {
           
        }

        private async void button1_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtBlanketId.Text, out int blanketId) || blanketId <= 0)
            {
                MessageBox.Show("Please enter a valid, positive Blanket ID.");
                return;
            }

            var newOrderDto = new CreateProductionOrderDto
            {
                BlanketId = blanketId,
                Quantity = (int)numQuantity.Value,
                Status = txtStatus.Text
            };

            try
            {
                bool success = await _apiService.CreateOrder(newOrderDto);
                if (success)
                {
                    MessageBox.Show("Production order created successfully!");
                    // Automatically refresh the grid
                    await Task.Run(() => btnRefreshOrders_Click(null, null));
                }
                else
                {
                    MessageBox.Show("Failed to create order. The API reported an error.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred: {ex.Message}", "Error");
            }
        }
    }
}
