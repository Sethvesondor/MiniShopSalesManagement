using System;
using System.Linq;
using System.Windows.Forms;
using MiniShopSalesManagement.Data;
using MiniShopSalesManagement.Models;

namespace MiniShopSalesManagement.Forms
{
    public partial class SalesForm : Form
    {
        private BindingSource bindingSource;

        public SalesForm()
        {
            InitializeComponent();
            LoadCombos();
            LoadHistoryGrid();
            PrepareNewSale();
        }

        private void LoadCombos()
        {
            cmbCustomer.DataSource = DataStore.Customers;
            cmbCustomer.DisplayMember = nameof(Customer.CustomerName);
            cmbCustomer.ValueMember = nameof(Customer.CustomerId);
            cmbCustomer.SelectedIndex = -1;

            cmbProduct.DataSource = DataStore.Products;
            cmbProduct.DisplayMember = nameof(Product.ProductName);
            cmbProduct.ValueMember = nameof(Product.ProductId);
            cmbProduct.SelectedIndex = -1;
        }

        private void LoadHistoryGrid()
        {
            bindingSource = new BindingSource { DataSource = DataStore.Sales };
            dgvHistory.DataSource = bindingSource;
        }

        private void CmbProduct_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbProduct.SelectedItem is Product product)
            {
                txtUnitPrice.Text = product.Price.ToString("0.##");
                lblStockInfo.Text = $"In stock: {product.Stock}";
            }
            else
            {
                txtUnitPrice.Text = string.Empty;
                lblStockInfo.Text = string.Empty;
            }

            Recalculate();
        }

        private void TxtQuantity_TextChanged(object sender, EventArgs e)
        {
            Recalculate();
        }

        private void Recalculate()
        {
            if (decimal.TryParse(txtUnitPrice.Text.Trim(), out decimal unitPrice)
                && int.TryParse(txtQuantity.Text.Trim(), out int qty)
                && qty > 0)
            {
                decimal subtotal = unitPrice * qty;
                txtSubtotal.Text = subtotal.ToString("0.##");
                txtTotal.Text = subtotal.ToString("0.##");
            }
            else
            {
                txtSubtotal.Text = string.Empty;
                txtTotal.Text = string.Empty;
            }
        }

        private void BtnCalculate_Click(object sender, EventArgs e)
        {
            Recalculate();
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            string saleId = txtSaleId.Text.Trim();

            if (string.IsNullOrEmpty(saleId))
            {
                MessageBox.Show(this, "Please enter a Sale ID.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (DataStore.Sales.Any(s => s.SaleId.Equals(saleId, StringComparison.OrdinalIgnoreCase)))
            {
                MessageBox.Show(this, $"Sale ID \"{saleId}\" already exists. Please use a different ID.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!(cmbCustomer.SelectedItem is Customer customer))
            {
                MessageBox.Show(this, "Please select a customer.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!(cmbProduct.SelectedItem is Product product))
            {
                MessageBox.Show(this, "Please select a product.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!int.TryParse(txtQuantity.Text.Trim(), out int quantity) || quantity <= 0)
            {
                MessageBox.Show(this, "Please enter a valid quantity (greater than 0).", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (quantity > product.Stock)
            {
                MessageBox.Show(this, $"Not enough stock. Only {product.Stock} unit(s) available.", "Insufficient Stock", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Recalculate();

            var sale = new Sale
            {
                SaleId = saleId,
                SaleDate = dtpSaleDate.Value.Date,
                CustomerId = customer.CustomerId,
                CustomerName = customer.CustomerName,
                ProductId = product.ProductId,
                ProductName = product.ProductName,
                Quantity = quantity,
                UnitPrice = product.Price,
                Total = product.Price * quantity
            };

            DataStore.Sales.Add(sale);
            DataStore.SaveSales();

            int productIndex = DataStore.Products.IndexOf(product);
            product.Stock -= quantity;
            DataStore.Products.ResetItem(productIndex);
            DataStore.SaveProducts();

            MessageBox.Show(this, "Sale saved successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            PrepareNewSale();
        }

        private void BtnClear_Click(object sender, EventArgs e)
        {
            PrepareNewSale();
        }

        private void PrepareNewSale()
        {
            txtSaleId.Text = DataStore.GenerateNextSaleId();
            dtpSaleDate.Value = DateTime.Now;
            cmbCustomer.SelectedIndex = -1;
            cmbProduct.SelectedIndex = -1;
            txtQuantity.Clear();
            txtUnitPrice.Clear();
            txtSubtotal.Clear();
            txtTotal.Clear();
            lblStockInfo.Text = string.Empty;
        }

        private void lblStockInfo_Click(object sender, EventArgs e)
        {

        }
    }
}
