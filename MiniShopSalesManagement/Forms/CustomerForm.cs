using System;
using System.Linq;
using System.Windows.Forms;
using MiniShopSalesManagement.Data;
using MiniShopSalesManagement.Models;

namespace MiniShopSalesManagement.Forms
{
    public partial class CustomerForm : Form
    {
        private BindingSource bindingSource;
        private string _selectedCustomerId;

        public CustomerForm()
        {
            InitializeComponent();
            LoadGrid();
            ClearFields();
        }

        private void LoadGrid()
        {
            bindingSource = new BindingSource { DataSource = DataStore.Customers };
            dgv.DataSource = bindingSource;
        }

        private void Dgv_SelectionChanged(object sender, EventArgs e)
        {
            if (dgv.CurrentRow != null && dgv.CurrentRow.DataBoundItem is Customer customer)
            {
                _selectedCustomerId = customer.CustomerId;
                txtId.Text = customer.CustomerId;
                txtName.Text = customer.CustomerName;
                cmbGender.Text = customer.Gender;
                txtPhone.Text = customer.Phone;
                txtAddress.Text = customer.Address;
            }
        }

        private bool TryReadForm(out string name, out string gender, out string phone, out string address)
        {
            name = txtName.Text.Trim();
            gender = cmbGender.Text.Trim();
            phone = txtPhone.Text.Trim();
            address = txtAddress.Text.Trim();

            if (string.IsNullOrEmpty(name))
            {
                MessageBox.Show(this, "Please enter the customer name.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (string.IsNullOrEmpty(gender))
            {
                MessageBox.Show(this, "Please select a gender.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (string.IsNullOrEmpty(phone))
            {
                MessageBox.Show(this, "Please enter a phone number.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            return true;
        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            string id = txtId.Text.Trim();

            if (string.IsNullOrEmpty(id))
            {
                MessageBox.Show(this, "Please enter a Customer ID.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (DataStore.Customers.Any(c => c.CustomerId.Equals(id, StringComparison.OrdinalIgnoreCase)))
            {
                MessageBox.Show(this, $"Customer ID \"{id}\" already exists. Please use a different ID.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!TryReadForm(out string name, out string gender, out string phone, out string address))
            {
                return;
            }

            var customer = new Customer(id, name, gender, phone, address);
            DataStore.Customers.Add(customer);
            DataStore.SaveCustomers();

            MessageBox.Show(this, "Customer added successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            ClearFields();
        }

        private void BtnUpdate_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(_selectedCustomerId))
            {
                MessageBox.Show(this, "Please select a customer from the list first.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!TryReadForm(out string name, out string gender, out string phone, out string address))
            {
                return;
            }

            var customer = DataStore.Customers.FirstOrDefault(c => c.CustomerId == _selectedCustomerId);
            if (customer == null)
            {
                MessageBox.Show(this, "Selected customer could not be found.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            int index = DataStore.Customers.IndexOf(customer);
            customer.CustomerName = name;
            customer.Gender = gender;
            customer.Phone = phone;
            customer.Address = address;
            DataStore.Customers.ResetItem(index);
            DataStore.SaveCustomers();

            MessageBox.Show(this, "Customer updated successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            ClearFields();
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(_selectedCustomerId))
            {
                MessageBox.Show(this, "Please select a customer from the list first.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var customer = DataStore.Customers.FirstOrDefault(c => c.CustomerId == _selectedCustomerId);
            if (customer == null)
            {
                MessageBox.Show(this, "Selected customer could not be found.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            var confirm = MessageBox.Show(this, $"Delete customer \"{customer.CustomerName}\"?", "Confirm Delete",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (confirm == DialogResult.Yes)
            {
                DataStore.Customers.Remove(customer);
                DataStore.SaveCustomers();
                MessageBox.Show(this, "Customer deleted successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
                bindingSource.DataSource = DataStore.Customers;
                return;
            }

            var results = DataStore.Customers
                .Where(c => c.CustomerId.Contains(keyword, StringComparison.OrdinalIgnoreCase)
                         || c.CustomerName.Contains(keyword, StringComparison.OrdinalIgnoreCase))
                .ToList();

            bindingSource.DataSource = results;

            if (results.Count == 0)
            {
                MessageBox.Show(this, "No matching customer found.", "Search", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void ClearFields()
        {
            _selectedCustomerId = null;
            txtId.Text = DataStore.GenerateNextCustomerId();
            txtName.Clear();
            cmbGender.SelectedIndex = -1;
            txtPhone.Clear();
            txtAddress.Clear();
            txtSearch.Clear();
            bindingSource.DataSource = DataStore.Customers;
            dgv.ClearSelection();
        }
    }
}
