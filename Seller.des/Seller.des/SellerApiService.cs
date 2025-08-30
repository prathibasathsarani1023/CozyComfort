// All using statements needed for this file
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

// The namespace for your project
namespace Seller.des
{

    public class SellerStockItem
    {
        public int BlanketId { get; set; }
        public string BlanketName { get; set; }
        public int Quantity { get; set; }
    }

    public class SellerOrder
    {
        public int OrderId { get; set; }
        public string Status { get; set; }
    }

    public class CreateOrderItemDto
    {
        public int ProductId { get; set; }
        public int Quantity { get; set; }
    }

    public class CreateOrderDto
    {
        public int SellerId { get; set; }
        public List<CreateOrderItemDto> Items { get; set; }
    }

    // ====================================================================
    // YOUR API SERVICE CLASS
    // ====================================================================
    public class SellerApiService
    {
        private readonly HttpClient _httpClient;
        private readonly string _apiBaseUrl = "https://localhost:7197";

        public SellerApiService()
        {
            _httpClient = new HttpClient();
        }

        // Method to get a seller's stock
        public async Task<List<SellerStockItem>> GetMyStockAsync(int sellerId)
        {
            var fullUrl = $"{_apiBaseUrl}/api/Sellers/{sellerId}/stock";
            var response = await _httpClient.GetAsync(fullUrl);
            if (response.IsSuccessStatusCode)
            {
                var jsonString = await response.Content.ReadAsStringAsync();
                return JsonConvert.DeserializeObject<List<SellerStockItem>>(jsonString);
            }
            return new List<SellerStockItem>();
        }

        // Method to get a seller's order history
        public async Task<List<SellerOrder>> GetMyOrdersAsync()
        {
            var fullUrl = $"{_apiBaseUrl}/api/orders";
            var response = await _httpClient.GetAsync(fullUrl);
            if (response.IsSuccessStatusCode)
            {
                var jsonString = await response.Content.ReadAsStringAsync();
                return JsonConvert.DeserializeObject<List<SellerOrder>>(jsonString);
            }
            return new List<SellerOrder>();
        }

        // ====================================================================
        // THIS IS THE METHOD THAT WAS MOVED TO THE CORRECT LOCATION
        // ====================================================================
        public async Task<bool> CreateOrderAsync(CreateOrderDto newOrder)
        {
            var jsonContent = JsonConvert.SerializeObject(newOrder);
            var httpContent = new StringContent(jsonContent, Encoding.UTF8, "application/json");

            try
            {
                var response = await _httpClient.PostAsync($"{_apiBaseUrl}/api/orders", httpContent);
                var responseBody = await response.Content.ReadAsStringAsync();

                Console.WriteLine($"Status Code: {response.StatusCode}");
                Console.WriteLine($"Response: {responseBody}");

                return response.IsSuccessStatusCode;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Exception: {ex.Message}");
                return false;
            }
        }

    } // <--- The SellerApiService class ends HERE

} // <--- The namespace ends HERE