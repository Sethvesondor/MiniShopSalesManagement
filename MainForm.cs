using System;
using System.Windows.Forms;
using MiniShopSalesManagement.Forms;

namespace MiniShopSalesManagement
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
        }

        private void BtnProduct_Click(object sender, EventArgs e)
        {
            using (var form = new ProductForm())
            {
                form.ShowDialog(this);
            }
        }

        private void BtnCustomer_Click(object sender, EventArgs e)
        {
            using (var form = new CustomerForm())
            {
                form.ShowDialog(this);
            }
        }

        private void BtnSales_Click(object sender, EventArgs e)
        {
            using (var form = new SalesForm())
            {
                form.ShowDialog(this);
            }
        }

        private void BtnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
