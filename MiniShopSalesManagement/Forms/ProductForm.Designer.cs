namespace MiniShopSalesManagement.Forms
{
    partial class ProductForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ProductForm));
            lblId = new System.Windows.Forms.Label();
            txtId = new System.Windows.Forms.TextBox();
            lblName = new System.Windows.Forms.Label();
            txtName = new System.Windows.Forms.TextBox();
            lblCategory = new System.Windows.Forms.Label();
            txtCategory = new System.Windows.Forms.TextBox();
            lblPrice = new System.Windows.Forms.Label();
            txtPrice = new System.Windows.Forms.TextBox();
            lblStock = new System.Windows.Forms.Label();
            txtStock = new System.Windows.Forms.TextBox();
            btnAdd = new System.Windows.Forms.Button();
            btnUpdate = new System.Windows.Forms.Button();
            btnDelete = new System.Windows.Forms.Button();
            btnClear = new System.Windows.Forms.Button();
            lblSearch = new System.Windows.Forms.Label();
            txtSearch = new System.Windows.Forms.TextBox();
            btnSearch = new System.Windows.Forms.Button();
            dgv = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)dgv).BeginInit();
            SuspendLayout();
            // 
            // lblId
            // 
            lblId.Location = new System.Drawing.Point(69, 124);
            lblId.Name = "lblId";
            lblId.Size = new System.Drawing.Size(90, 23);
            lblId.TabIndex = 0;
            lblId.Text = "Product ID:";
            // 
            // txtId
            // 
            txtId.Location = new System.Drawing.Point(165, 116);
            txtId.Name = "txtId";
            txtId.Size = new System.Drawing.Size(248, 31);
            txtId.TabIndex = 1;
            // 
            // lblName
            // 
            lblName.Location = new System.Drawing.Point(69, 147);
            lblName.Name = "lblName";
            lblName.Size = new System.Drawing.Size(90, 23);
            lblName.TabIndex = 2;
            lblName.Text = "Product Name:";
            // 
            // txtName
            // 
            txtName.Location = new System.Drawing.Point(165, 147);
            txtName.Name = "txtName";
            txtName.Size = new System.Drawing.Size(245, 31);
            txtName.TabIndex = 3;
            txtName.TextChanged += txtName_TextChanged;
            // 
            // lblCategory
            // 
            lblCategory.Location = new System.Drawing.Point(458, 146);
            lblCategory.Name = "lblCategory";
            lblCategory.Size = new System.Drawing.Size(70, 23);
            lblCategory.TabIndex = 4;
            lblCategory.Text = "Category:";
            // 
            // txtCategory
            // 
            txtCategory.Location = new System.Drawing.Point(539, 143);
            txtCategory.Name = "txtCategory";
            txtCategory.Size = new System.Drawing.Size(184, 31);
            txtCategory.TabIndex = 5;
            // 
            // lblPrice
            // 
            lblPrice.Location = new System.Drawing.Point(69, 180);
            lblPrice.Name = "lblPrice";
            lblPrice.Size = new System.Drawing.Size(93, 26);
            lblPrice.TabIndex = 6;
            lblPrice.Text = "Price:";
            // 
            // txtPrice
            // 
            txtPrice.Location = new System.Drawing.Point(168, 175);
            txtPrice.Name = "txtPrice";
            txtPrice.Size = new System.Drawing.Size(245, 31);
            txtPrice.TabIndex = 7;
            // 
            // lblStock
            // 
            lblStock.Location = new System.Drawing.Point(450, 174);
            lblStock.Name = "lblStock";
            lblStock.Size = new System.Drawing.Size(70, 23);
            lblStock.TabIndex = 8;
            lblStock.Text = "Stock:";
            // 
            // txtStock
            // 
            txtStock.Location = new System.Drawing.Point(539, 174);
            txtStock.Name = "txtStock";
            txtStock.Size = new System.Drawing.Size(184, 31);
            txtStock.TabIndex = 9;
            // 
            // btnAdd
            // 
            btnAdd.BackColor = System.Drawing.Color.Lime;
            btnAdd.Location = new System.Drawing.Point(46, 212);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new System.Drawing.Size(145, 32);
            btnAdd.TabIndex = 10;
            btnAdd.Text = "Add Product";
            btnAdd.UseVisualStyleBackColor = false;
            btnAdd.Click += BtnAdd_Click;
            // 
            // btnUpdate
            // 
            btnUpdate.BackColor = System.Drawing.Color.Blue;
            btnUpdate.Location = new System.Drawing.Point(197, 212);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new System.Drawing.Size(168, 32);
            btnUpdate.TabIndex = 11;
            btnUpdate.Text = "Update Product";
            btnUpdate.UseVisualStyleBackColor = false;
            btnUpdate.Click += BtnUpdate_Click;
            // 
            // btnDelete
            // 
            btnDelete.BackColor = System.Drawing.Color.Red;
            btnDelete.Location = new System.Drawing.Point(371, 204);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new System.Drawing.Size(157, 40);
            btnDelete.TabIndex = 12;
            btnDelete.Text = "Delete Product";
            btnDelete.UseVisualStyleBackColor = false;
            btnDelete.Click += BtnDelete_Click;
            // 
            // btnClear
            // 
            btnClear.BackColor = System.Drawing.SystemColors.ActiveCaption;
            btnClear.Location = new System.Drawing.Point(527, 206);
            btnClear.Name = "btnClear";
            btnClear.Size = new System.Drawing.Size(140, 41);
            btnClear.TabIndex = 13;
            btnClear.Text = "Clear";
            btnClear.UseVisualStyleBackColor = false;
            btnClear.Click += BtnClear_Click;
            // 
            // lblSearch
            // 
            lblSearch.Location = new System.Drawing.Point(69, 258);
            lblSearch.Name = "lblSearch";
            lblSearch.Size = new System.Drawing.Size(122, 23);
            lblSearch.TabIndex = 14;
            lblSearch.Text = "Search (ID or Name):";
            // 
            // txtSearch
            // 
            txtSearch.Location = new System.Drawing.Point(188, 255);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new System.Drawing.Size(287, 31);
            txtSearch.TabIndex = 15;
            // 
            // btnSearch
            // 
            btnSearch.Location = new System.Drawing.Point(490, 250);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new System.Drawing.Size(140, 34);
            btnSearch.TabIndex = 16;
            btnSearch.Text = "Search Product";
            btnSearch.UseVisualStyleBackColor = true;
            btnSearch.Click += BtnSearch_Click;
            // 
            // dgv
            // 
            dgv.AllowUserToAddRows = false;
            dgv.AllowUserToDeleteRows = false;
            dgv.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            dgv.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            dgv.ColumnHeadersHeight = 34;
            dgv.Location = new System.Drawing.Point(36, 284);
            dgv.MultiSelect = false;
            dgv.Name = "dgv";
            dgv.ReadOnly = true;
            dgv.RowHeadersWidth = 62;
            dgv.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            dgv.Size = new System.Drawing.Size(786, 188);
            dgv.TabIndex = 17;
            dgv.SelectionChanged += Dgv_SelectionChanged;
            // 
            // ProductForm
            // 
            BackgroundImage = (System.Drawing.Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            ClientSize = new System.Drawing.Size(872, 520);
            Controls.Add(lblId);
            Controls.Add(txtId);
            Controls.Add(lblName);
            Controls.Add(txtName);
            Controls.Add(lblCategory);
            Controls.Add(txtCategory);
            Controls.Add(lblPrice);
            Controls.Add(txtPrice);
            Controls.Add(lblStock);
            Controls.Add(txtStock);
            Controls.Add(btnAdd);
            Controls.Add(btnUpdate);
            Controls.Add(btnDelete);
            Controls.Add(btnClear);
            Controls.Add(lblSearch);
            Controls.Add(txtSearch);
            Controls.Add(btnSearch);
            Controls.Add(dgv);
            MinimumSize = new System.Drawing.Size(650, 420);
            Name = "ProductForm";
            StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            Text = "Product Management";
            ((System.ComponentModel.ISupportInitialize)dgv).EndInit();
            ResumeLayout(false);
            PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblId;
        private System.Windows.Forms.TextBox txtId;
        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.Label lblCategory;
        private System.Windows.Forms.TextBox txtCategory;
        private System.Windows.Forms.Label lblPrice;
        private System.Windows.Forms.TextBox txtPrice;
        private System.Windows.Forms.Label lblStock;
        private System.Windows.Forms.TextBox txtStock;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnUpdate;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.Label lblSearch;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Button btnSearch;
        private System.Windows.Forms.DataGridView dgv;
    }
}
