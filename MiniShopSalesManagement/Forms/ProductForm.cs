using System;
using System.Linq;
using System.Windows.Forms;
using MiniShopSalesManagement.Data;
using MiniShopSalesManagement.Models;

namespace MiniShopSalesManagement.Forms
{
    public partial class ProductForm : Form
    {
        private BindingSource bindingSource;
        private string _selectedProductId;

        public ProductForm()
        {
            InitializeComponent();
            LoadGrid();
            ClearFields();
        }

        private void LoadGrid()
        {
            bindingSource = new BindingSource { DataSource = DataStore.Products };
            dgv.DataSource = bindingSource;
        }

        private void Dgv_SelectionChanged(object sender, EventArgs e)
        {
            if (dgv.CurrentRow != null && dgv.CurrentRow.DataBoundItem is Product product)
            {
                _selectedProductId = product.ProductId;
                txtId.Text = product.ProductId;
                txtName.Text = product.ProductName;
                txtCategory.Text = product.Category;
                txtPrice.Text = product.Price.ToString("0.##");
                txtStock.Text = product.Stock.ToString();
            }
        }

        private bool TryReadForm(out string name, out string category, out decimal price, out int stock)
        {
            name = txtName.Text.Trim();
            category = txtCategory.Text.Trim();
            price = 0m;
            stock = 0;

            if (string.IsNullOrEmpty(name))
            {
                MessageBox.Show(this, "Please enter the product name.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (!decimal.TryParse(txtPrice.Text.Trim(), out price) || price < 0)
            {
                MessageBox.Show(this, "Please enter a valid price (0 or greater).", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (!int.TryParse(txtStock.Text.Trim(), out stock) || stock < 0)
            {
                MessageBox.Show(this, "Please enter a valid stock quantity (0 or greater).", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            return true;
        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            string id = txtId.Text.Trim();

            if (string.IsNullOrEmpty(id))
            {
                MessageBox.Show(this, "Please enter a Product ID.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (DataStore.Products.Any(p => p.ProductId.Equals(id, StringComparison.OrdinalIgnoreCase)))
            {
                MessageBox.Show(this, $"Product ID \"{id}\" already exists. Please use a different ID.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!TryReadForm(out string name, out string category, out decimal price, out int stock))
            {
                return;
            }

            var product = new Product(id, name, category, price, stock);
            DataStore.Products.Add(product);
            DataStore.SaveProducts();

            MessageBox.Show(this, "Product added successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            ClearFields();
        }

        private void BtnUpdate_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(_selectedProductId))
            {
                MessageBox.Show(this, "Please select a product from the list first.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!TryReadForm(out string name, out string category, out decimal price, out int stock))
            {
                return;
            }

            var product = DataStore.Products.FirstOrDefault(p => p.ProductId == _selectedProductId);
            if (product == null)
            {
                MessageBox.Show(this, "Selected product could not be found.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            int index = DataStore.Products.IndexOf(product);
            product.ProductName = name;
            product.Category = category;
            product.Price = price;
            product.Stock = stock;
            DataStore.Products.ResetItem(index);
            DataStore.SaveProducts();

            MessageBox.Show(this, "Product updated successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            ClearFields();
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(_selectedProductId))
            {
                MessageBox.Show(this, "Please select a product from the list first.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var product = DataStore.Products.FirstOrDefault(p => p.ProductId == _selectedProductId);
            if (product == null)
            {
                MessageBox.Show(this, "Selected product could not be found.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            var confirm = MessageBox.Show(this, $"Delete product \"{product.ProductName}\"?", "Confirm Delete",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (confirm == DialogResult.Yes)
            {
                DataStore.Products.Remove(product);
                DataStore.SaveProducts();
                MessageBox.Show(this, "Product deleted successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearFields();
            }
        }

        private void BtnClear_Click(object sender, EventArgs e)
        {
            ClearFields();
        }

        private void BtnSearch_Click(object sender, EventArgs e)
        {
            string keyword = txtSearch.Text.Trim();

            if (string.IsNullOrEmpty(keyword))
            {
                bindingSource.DataSource = DataStore.Products;
                return;
            }

            var results = DataStore.Products
                .Where(p => p.ProductId.Contains(keyword, StringComparison.OrdinalIgnoreCase)
                         || p.ProductName.Contains(keyword, StringComparison.OrdinalIgnoreCase))
                .ToList();

            bindingSource.DataSource = results;

            if (results.Count == 0)
            {
                MessageBox.Show(this, "No matching product found.", "Search", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void ClearFields()
        {
            _selectedProductId = null;
            txtId.Text = DataStore.GenerateNextProductId();
            txtName.Clear();
            txtCategory.Clear();
            txtPrice.Clear();
            txtStock.Clear();
            txtSearch.Clear();
            bindingSource.DataSource = DataStore.Products;
            dgv.ClearSelection();
        }

        private void txtName_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
