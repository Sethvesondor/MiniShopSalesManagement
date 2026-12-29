namespace MiniShopSalesManagement.Forms
{
    partial class SalesForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(SalesForm));
            lblSaleId = new System.Windows.Forms.Label();
            txtSaleId = new System.Windows.Forms.TextBox();
            lblSaleDate = new System.Windows.Forms.Label();
            dtpSaleDate = new System.Windows.Forms.DateTimePicker();
            lblCustomer = new System.Windows.Forms.Label();
            cmbCustomer = new System.Windows.Forms.ComboBox();
            lblProduct = new System.Windows.Forms.Label();
            cmbProduct = new System.Windows.Forms.ComboBox();
            lblQuantity = new System.Windows.Forms.Label();
            txtQuantity = new System.Windows.Forms.TextBox();
            lblUnitPrice = new System.Windows.Forms.Label();
            txtUnitPrice = new System.Windows.Forms.TextBox();
            lblSubtotal = new System.Windows.Forms.Label();
            txtSubtotal = new System.Windows.Forms.TextBox();
            lblTotal = new System.Windows.Forms.Label();
            txtTotal = new System.Windows.Forms.TextBox();
            btnCalculate = new System.Windows.Forms.Button();
            btnSave = new System.Windows.Forms.Button();
            btnClear = new System.Windows.Forms.Button();
            lblHistory = new System.Windows.Forms.Label();
            dgvHistory = new System.Windows.Forms.DataGridView();
            lblStockInfo = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)dgvHistory).BeginInit();
            SuspendLayout();
            // 
            // lblSaleId
            // 
            lblSaleId.Location = new System.Drawing.Point(63, 115);
            lblSaleId.Name = "lblSaleId";
            lblSaleId.Size = new System.Drawing.Size(77, 26);
            lblSaleId.TabIndex = 0;
            lblSaleId.Text = "Sale ID:";
            // 
            // txtSaleId
            // 
            txtSaleId.Location = new System.Drawing.Point(140, 112);
            txtSaleId.Name = "txtSaleId";
            txtSaleId.Size = new System.Drawing.Size(200, 31);
            txtSaleId.TabIndex = 1;
            // 
            // lblSaleDate
            // 
            lblSaleDate.Location = new System.Drawing.Point(379, 114);
            lblSaleDate.Name = "lblSaleDate";
            lblSaleDate.Size = new System.Drawing.Size(70, 27);
            lblSaleDate.TabIndex = 2;
            lblSaleDate.Text = "Sale Date:";
            // 
            // dtpSaleDate
            // 
            dtpSaleDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            dtpSaleDate.Location = new System.Drawing.Point(455, 114);
            dtpSaleDate.Name = "dtpSaleDate";
            dtpSaleDate.Size = new System.Drawing.Size(162, 31);
            dtpSaleDate.TabIndex = 3;
            // 
            // lblCustomer
            // 
            lblCustomer.Location = new System.Drawing.Point(53, 154);
            lblCustomer.Name = "lblCustomer";
            lblCustomer.Size = new System.Drawing.Size(87, 23);
            lblCustomer.TabIndex = 4;
            lblCustomer.Text = "Customer:";
            // 
            // cmbCustomer
            // 
            cmbCustomer.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            cmbCustomer.Location = new System.Drawing.Point(140, 147);
            cmbCustomer.Name = "cmbCustomer";
            cmbCustomer.Size = new System.Drawing.Size(200, 33);
            cmbCustomer.TabIndex = 5;
            // 
            // lblProduct
            // 
            lblProduct.Location = new System.Drawing.Point(379, 147);
            lblProduct.Name = "lblProduct";
            lblProduct.Size = new System.Drawing.Size(70, 23);
            lblProduct.TabIndex = 6;
            lblProduct.Text = "Product:";
            // 
            // cmbProduct
            // 
            cmbProduct.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            cmbProduct.Location = new System.Drawing.Point(455, 144);
            cmbProduct.Name = "cmbProduct";
            cmbProduct.Size = new System.Drawing.Size(335, 33);
            cmbProduct.TabIndex = 7;
            cmbProduct.SelectedIndexChanged += CmbProduct_SelectedIndexChanged;
            // 
            // lblQuantity
            // 
            lblQuantity.Location = new System.Drawing.Point(53, 183);
            lblQuantity.Name = "lblQuantity";
            lblQuantity.Size = new System.Drawing.Size(87, 23);
            lblQuantity.TabIndex = 9;
            lblQuantity.Text = "Quantity:";
            // 
            // txtQuantity
            // 
            txtQuantity.Location = new System.Drawing.Point(140, 180);
            txtQuantity.Name = "txtQuantity";
            txtQuantity.Size = new System.Drawing.Size(100, 31);
            txtQuantity.TabIndex = 10;
            txtQuantity.TextChanged += TxtQuantity_TextChanged;
            // 
            // lblUnitPrice
            // 
            lblUnitPrice.Location = new System.Drawing.Point(270, 188);
            lblUnitPrice.Name = "lblUnitPrice";
            lblUnitPrice.Size = new System.Drawing.Size(70, 23);
            lblUnitPrice.TabIndex = 11;
            lblUnitPrice.Text = "Unit Price:";
            // 
            // txtUnitPrice
            // 
            txtUnitPrice.BackColor = System.Drawing.Color.WhiteSmoke;
            txtUnitPrice.Location = new System.Drawing.Point(346, 183);
            txtUnitPrice.Name = "txtUnitPrice";
            txtUnitPrice.ReadOnly = true;
            txtUnitPrice.Size = new System.Drawing.Size(103, 31);
            txtUnitPrice.TabIndex = 12;
            // 
            // lblSubtotal
            // 
            lblSubtotal.Location = new System.Drawing.Point(477, 185);
            lblSubtotal.Name = "lblSubtotal";
            lblSubtotal.Size = new System.Drawing.Size(70, 23);
            lblSubtotal.TabIndex = 13;
            lblSubtotal.Text = "Subtotal:";
            // 
            // txtSubtotal
            // 
            txtSubtotal.BackColor = System.Drawing.Color.WhiteSmoke;
            txtSubtotal.Location = new System.Drawing.Point(553, 183);
            txtSubtotal.Name = "txtSubtotal";
            txtSubtotal.ReadOnly = true;
            txtSubtotal.Size = new System.Drawing.Size(87, 31);
            txtSubtotal.TabIndex = 14;
            // 
            // lblTotal
            // 
            lblTotal.Location = new System.Drawing.Point(660, 183);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new System.Drawing.Size(50, 23);
            lblTotal.TabIndex = 15;
            lblTotal.Text = "Total:";
            // 
            // txtTotal
            // 
            txtTotal.BackColor = System.Drawing.Color.WhiteSmoke;
            txtTotal.Location = new System.Drawing.Point(708, 180);
            txtTotal.Name = "txtTotal";
            txtTotal.ReadOnly = true;
            txtTotal.Size = new System.Drawing.Size(100, 31);
            txtTotal.TabIndex = 16;
            // 
            // btnCalculate
            // 
            btnCalculate.BackColor = System.Drawing.Color.PaleTurquoise;
            btnCalculate.Location = new System.Drawing.Point(29, 218);
            btnCalculate.Name = "btnCalculate";
            btnCalculate.Size = new System.Drawing.Size(140, 40);
            btnCalculate.TabIndex = 17;
            btnCalculate.Text = "Calculate Total";
            btnCalculate.UseVisualStyleBackColor = false;
            btnCalculate.Click += BtnCalculate_Click;
            // 
            // btnSave
            // 
            btnSave.BackColor = System.Drawing.Color.FromArgb(192, 0, 192);
            btnSave.Location = new System.Drawing.Point(175, 218);
            btnSave.Name = "btnSave";
            btnSave.Size = new System.Drawing.Size(139, 40);
            btnSave.TabIndex = 18;
            btnSave.Text = "Save Sale";
            btnSave.UseVisualStyleBackColor = false;
            btnSave.Click += BtnSave_Click;
            // 
            // btnClear
            // 
            btnClear.BackColor = System.Drawing.SystemColors.ControlDark;
            btnClear.Location = new System.Drawing.Point(320, 218);
            btnClear.Name = "btnClear";
            btnClear.Size = new System.Drawing.Size(129, 40);
            btnClear.TabIndex = 19;
            btnClear.Text = "Clear";
            btnClear.UseVisualStyleBackColor = false;
            btnClear.Click += BtnClear_Click;
            // 
            // lblHistory
            // 
            lblHistory.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            lblHistory.Location = new System.Drawing.Point(53, 275);
            lblHistory.Name = "lblHistory";
            lblHistory.Size = new System.Drawing.Size(200, 20);
            lblHistory.TabIndex = 20;
            lblHistory.Text = "Sales History:";
            // 
            // dgvHistory
            // 
            dgvHistory.AllowUserToAddRows = false;
            dgvHistory.AllowUserToDeleteRows = false;
            dgvHistory.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            dgvHistory.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            dgvHistory.ColumnHeadersHeight = 34;
            dgvHistory.Location = new System.Drawing.Point(12, 307);
            dgvHistory.MultiSelect = false;
            dgvHistory.Name = "dgvHistory";
            dgvHistory.ReadOnly = true;
            dgvHistory.RowHeadersWidth = 62;
            dgvHistory.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            dgvHistory.Size = new System.Drawing.Size(796, 184);
            dgvHistory.TabIndex = 21;
            // 
            // lblStockInfo
            // 
            lblStockInfo.ForeColor = System.Drawing.Color.DimGray;
            lblStockInfo.Location = new System.Drawing.Point(291, -2);
            lblStockInfo.Name = "lblStockInfo";
            lblStockInfo.Size = new System.Drawing.Size(336, 28);
            lblStockInfo.TabIndex = 8;
            lblStockInfo.Click += lblStockInfo_Click;
            // 
            // SalesForm
            // 
            BackgroundImage = (System.Drawing.Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            ClientSize = new System.Drawing.Size(820, 560);
            Controls.Add(lblSaleId);
            Controls.Add(txtSaleId);
            Controls.Add(lblSaleDate);
            Controls.Add(dtpSaleDate);
            Controls.Add(lblCustomer);
            Controls.Add(cmbCustomer);
            Controls.Add(lblProduct);
            Controls.Add(cmbProduct);
            Controls.Add(lblStockInfo);
            Controls.Add(lblQuantity);
            Controls.Add(txtQuantity);
            Controls.Add(lblUnitPrice);
            Controls.Add(txtUnitPrice);
            Controls.Add(lblSubtotal);
            Controls.Add(txtSubtotal);
            Controls.Add(lblTotal);
            Controls.Add(txtTotal);
            Controls.Add(btnCalculate);
            Controls.Add(btnSave);
            Controls.Add(btnClear);
            Controls.Add(lblHistory);
            Controls.Add(dgvHistory);
            ForeColor = System.Drawing.SystemColors.ControlText;
            MinimumSize = new System.Drawing.Size(720, 460);
            Name = "SalesForm";
            StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            Text = "Sales Management";
            ((System.ComponentModel.ISupportInitialize)dgvHistory).EndInit();
            ResumeLayout(false);
            PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblSaleId;
        private System.Windows.Forms.TextBox txtSaleId;
        private System.Windows.Forms.Label lblSaleDate;
        private System.Windows.Forms.DateTimePicker dtpSaleDate;
        private System.Windows.Forms.Label lblCustomer;
        private System.Windows.Forms.ComboBox cmbCustomer;
        private System.Windows.Forms.Label lblProduct;
        private System.Windows.Forms.ComboBox cmbProduct;
        private System.Windows.Forms.Label lblQuantity;
        private System.Windows.Forms.TextBox txtQuantity;
        private System.Windows.Forms.Label lblUnitPrice;
        private System.Windows.Forms.TextBox txtUnitPrice;
        private System.Windows.Forms.Label lblSubtotal;
        private System.Windows.Forms.TextBox txtSubtotal;
        private System.Windows.Forms.Label lblTotal;
        private System.Windows.Forms.TextBox txtTotal;
        private System.Windows.Forms.Button btnCalculate;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.Label lblHistory;
        private System.Windows.Forms.DataGridView dgvHistory;
        private System.Windows.Forms.Label lblStockInfo;
    }
}
