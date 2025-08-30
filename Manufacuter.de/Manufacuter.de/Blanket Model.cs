using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Manufacuter.de
{
    public partial class BlanketModelsForm : Form
    {
        // Shared HttpClient instance
        private static readonly HttpClient httpClient = new HttpClient();
        private int? selectedBlanketId = null;

        public BlanketModelsForm()
        {
            InitializeComponent();

            // Set BaseAddress only once to avoid InvalidOperationException
            if (httpClient.BaseAddress == null)
            {
                httpClient.BaseAddress = new Uri("https://localhost:7212");
            }

            SetupDataGridView();
        }

        private async void BlanketModelsForm_Load(object sender, EventArgs e)
        {
            await LoadBlanketsAsync();
        }

        public class BlanketModel
        {
            public int Id { get; set; }
            public string ModelName { get; set; }
            public string Material { get; set; }
            public decimal Price { get; set; }
        }

        private async Task LoadBlanketsAsync()
        {
            try
            {
                var blankets = await httpClient.GetFromJsonAsync<List<BlanketModel>>("/api/Blankets");
                blanketsDataGridView.DataSource = blankets;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to load blanket models: {ex.Message}", "API Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void AddButton_Click(object sender, EventArgs e)
        {
            try
            {
                var newBlanket = new BlanketModel
                {
                    ModelName = txtModelName.Text,
                    Material = txtMaterial.Text,
                    Price = priceNumericUpDown.Value
                };

                var response = await httpClient.PostAsJsonAsync("/api/Blankets", newBlanket);

                if (response.IsSuccessStatusCode)
                {
                    MessageBox.Show("Blanket model added successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ClearFields();
                    await LoadBlanketsAsync();
                    AppEvents.RaiseBlanketsChanged();
                }
                else
                {
                    string errorMessage = await response.Content.ReadAsStringAsync();
                    MessageBox.Show($"Error: {response.StatusCode}\n{errorMessage}", "API Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An application error occurred: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void UpdateButton_Click(object sender, EventArgs e)
        {
            if (selectedBlanketId == null)
            {
                MessageBox.Show("Please select a blanket from the grid to update.", "No Blanket Selected", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                var updatedBlanket = new BlanketModel
                {
                    Id = selectedBlanketId.Value,
                    ModelName = txtModelName.Text,
                    Material = txtMaterial.Text,
                    Price = priceNumericUpDown.Value
                };

                var response = await httpClient.PutAsJsonAsync($"/api/Blankets/{selectedBlanketId.Value}", updatedBlanket);

                if (response.IsSuccessStatusCode)
                {
                    MessageBox.Show("Blanket model updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ClearFields();
                    await LoadBlanketsAsync();
                    AppEvents.RaiseBlanketsChanged();
                }
                else
                {
                    string errorMessage = await response.Content.ReadAsStringAsync();
                    MessageBox.Show($"Error: {response.StatusCode}\n{errorMessage}", "API Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An application error occurred: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void DeleteButton_Click(object sender, EventArgs e)
        {
            if (selectedBlanketId == null)
            {
                MessageBox.Show("Please select a blanket from the grid to delete.", "No Blanket Selected", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show("Are you sure you want to delete this item?", "Confirm Deletion", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
                return;

            try
            {
                var response = await httpClient.DeleteAsync($"/api/Blankets/{selectedBlanketId.Value}");

                if (response.IsSuccessStatusCode)
                {
                    MessageBox.Show("Blanket model deleted successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ClearFields();
                    await LoadBlanketsAsync();
                    AppEvents.RaiseBlanketsChanged();
                }
                else
                {
                    string errorMessage = await response.Content.ReadAsStringAsync();
                    MessageBox.Show($"Error: {response.StatusCode}\n{errorMessage}", "API Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An application error occurred: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ClearButton_Click(object sender, EventArgs e)
        {
            ClearFields();
        }

        private void ClearFields()
        {
            selectedBlanketId = null;
            txtModelName.Text = "";
            txtMaterial.Text = "";
            priceNumericUpDown.Value = 0;
            txtModelName.Focus();
        }

        private void BlanketsDataGridView_SelectionChanged(object sender, EventArgs e)
        {
            if (blanketsDataGridView.CurrentRow?.DataBoundItem is BlanketModel selectedRow)
            {
                selectedBlanketId = selectedRow.Id;
                txtModelName.Text = selectedRow.ModelName;
                txtMaterial.Text = selectedRow.Material;
                priceNumericUpDown.Value = selectedRow.Price;
            }
        }

        private void StockManagementButton_Click(object sender, EventArgs e)
        {
            Stock_Management stockForm = new Stock_Management();
            stockForm.ShowDialog();
        }

        private void ProductionOrdersButton_Click(object sender, EventArgs e)
        {
            Production_Orders ordersForm = new Production_Orders();
            ordersForm.ShowDialog();
        }

        private void SetupDataGridView()
        {
            if (this.Controls.Find("blanketsDataGridView", true).FirstOrDefault() is DataGridView dgv)
            {
                dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                dgv.MultiSelect = false;
                dgv.AllowUserToAddRows = false;
                dgv.AllowUserToDeleteRows = false;
                dgv.ReadOnly = true;
                dgv.SelectionChanged += BlanketsDataGridView_SelectionChanged;
            }
        }



        private async Task btnDelete_ClickAsync(object sender, EventArgs e)
        {
            if (selectedBlanketId == null)
            {
                MessageBox.Show("Please select a blanket from the grid to delete.", "No Blanket Selected", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            var confirmResult = MessageBox.Show("Are you sure you want to delete this item?", "Confirm Deletion", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirmResult == DialogResult.No) return;

            try
            {
                string apiUrl = $"/api/Blankets/{selectedBlanketId.Value}";
                HttpResponseMessage response = await httpClient.DeleteAsync(apiUrl);

                if (response.IsSuccessStatusCode)
                {
                    MessageBox.Show("Blanket model deleted successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ClearFields();
                    await LoadBlankets();
                    AppEvents.RaiseBlanketsChanged();
                }
                else
                {
                    string errorMessage = await response.Content.ReadAsStringAsync();
                    MessageBox.Show($"Error: {response.StatusCode}\n{errorMessage}", "API Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex) { MessageBox.Show($"An application error occurred: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private async Task LoadBlankets()
        {
            try
            {
                var blankets = await httpClient.GetFromJsonAsync<List<BlanketModel>>("/api/Blankets");
                blanketsDataGridView.DataSource = blankets;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to load blanket models: {ex.Message}", "API Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
