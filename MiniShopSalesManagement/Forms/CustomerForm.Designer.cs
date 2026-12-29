namespace MiniShopSalesManagement.Forms
{
    partial class CustomerForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(CustomerForm));
            lblId = new System.Windows.Forms.Label();
            txtId = new System.Windows.Forms.TextBox();
            lblName = new System.Windows.Forms.Label();
            txtName = new System.Windows.Forms.TextBox();
            lblGender = new System.Windows.Forms.Label();
            cmbGender = new System.Windows.Forms.ComboBox();
            lblPhone = new System.Windows.Forms.Label();
            txtPhone = new System.Windows.Forms.TextBox();
            lblAddress = new System.Windows.Forms.Label();
            txtAddress = new System.Windows.Forms.TextBox();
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
            lblId.Location = new System.Drawing.Point(61, 117);
            lblId.Name = "lblId";
            lblId.Size = new System.Drawing.Size(90, 23);
            lblId.TabIndex = 0;
            lblId.Text = "Customer ID:";
            // 
            // txtId
            // 
            txtId.Location = new System.Drawing.Point(157, 114);
            txtId.Name = "txtId";
            txtId.Size = new System.Drawing.Size(221, 31);
            txtId.TabIndex = 1;
            // 
            // lblName
            // 
            lblName.Location = new System.Drawing.Point(61, 151);
            lblName.Name = "lblName";
            lblName.Size = new System.Drawing.Size(90, 23);
            lblName.TabIndex = 2;
            lblName.Text = "Customer Name:";
            // 
            // txtName
            // 
            txtName.Location = new System.Drawing.Point(156, 143);
            txtName.Name = "txtName";
            txtName.Size = new System.Drawing.Size(220, 31);
            txtName.TabIndex = 3;
            // 
            // lblGender
            // 
            lblGender.Location = new System.Drawing.Point(423, 126);
            lblGender.Name = "lblGender";
            lblGender.Size = new System.Drawing.Size(70, 23);
            lblGender.TabIndex = 4;
            lblGender.Text = "Gender:";
            // 
            // cmbGender
            // 
            cmbGender.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            cmbGender.Items.AddRange(new object[] { "Male", "Female", "Other" });
            cmbGender.Location = new System.Drawing.Point(488, 126);
            cmbGender.Name = "cmbGender";
            cmbGender.Size = new System.Drawing.Size(212, 33);
            cmbGender.TabIndex = 5;
            // 
            // lblPhone
            // 
            lblPhone.Location = new System.Drawing.Point(61, 174);
            lblPhone.Name = "lblPhone";
            lblPhone.Size = new System.Drawing.Size(90, 23);
            lblPhone.TabIndex = 6;
            lblPhone.Text = "Phone:";
            // 
            // txtPhone
            // 
            txtPhone.Location = new System.Drawing.Point(156, 175);
            txtPhone.Name = "txtPhone";
            txtPhone.Size = new System.Drawing.Size(219, 31);
            txtPhone.TabIndex = 7;
            // 
            // lblAddress
            // 
            lblAddress.Location = new System.Drawing.Point(423, 162);
            lblAddress.Name = "lblAddress";
            lblAddress.Size = new System.Drawing.Size(70, 23);
            lblAddress.TabIndex = 8;
            lblAddress.Text = "Address:";
            // 
            // txtAddress
            // 
            txtAddress.Location = new System.Drawing.Point(499, 159);
            txtAddress.Name = "txtAddress";
            txtAddress.Size = new System.Drawing.Size(212, 31);
            txtAddress.TabIndex = 9;
            // 
            // btnAdd
            // 
            btnAdd.BackColor = System.Drawing.Color.Lime;
            btnAdd.Location = new System.Drawing.Point(30, 212);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new System.Drawing.Size(158, 32);
            btnAdd.TabIndex = 10;
            btnAdd.Text = "Add Customer";
            btnAdd.UseVisualStyleBackColor = false;
            btnAdd.Click += BtnAdd_Click;
            // 
            // btnUpdate
            // 
            btnUpdate.BackColor = System.Drawing.Color.Blue;
            btnUpdate.Location = new System.Drawing.Point(194, 212);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new System.Drawing.Size(152, 32);
            btnUpdate.TabIndex = 11;
            btnUpdate.Text = "Update Customer";
            btnUpdate.UseVisualStyleBackColor = false;
            btnUpdate.Click += BtnUpdate_Click;
            // 
            // btnDelete
            // 
            btnDelete.BackColor = System.Drawing.Color.Red;
            btnDelete.Location = new System.Drawing.Point(341, 212);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new System.Drawing.Size(141, 32);
            btnDelete.TabIndex = 12;
            btnDelete.Text = "Delete Customer";
            btnDelete.UseVisualStyleBackColor = false;
            btnDelete.Click += BtnDelete_Click;
            // 
            // btnClear
            // 
            btnClear.BackColor = System.Drawing.SystemColors.AppWorkspace;
            btnClear.Location = new System.Drawing.Point(488, 212);
            btnClear.Name = "btnClear";
            btnClear.Size = new System.Drawing.Size(112, 32);
            btnClear.TabIndex = 13;
            btnClear.Text = "Clear";
            btnClear.UseVisualStyleBackColor = false;
            btnClear.Click += BtnClear_Click;
            // 
            // lblSearch
            // 
            lblSearch.Location = new System.Drawing.Point(67, 264);
            lblSearch.Name = "lblSearch";
            lblSearch.Size = new System.Drawing.Size(121, 28);
            lblSearch.TabIndex = 14;
            lblSearch.Text = "Search (ID or Name):";
            // 
            // txtSearch
            // 
            txtSearch.Location = new System.Drawing.Point(175, 261);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new System.Drawing.Size(266, 31);
            txtSearch.TabIndex = 15;
            // 
            // btnSearch
            // 
            btnSearch.Location = new System.Drawing.Point(447, 258);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new System.Drawing.Size(143, 36);
            btnSearch.TabIndex = 16;
            btnSearch.Text = "Search Customer";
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
            dgv.Location = new System.Drawing.Point(30, 303);
            dgv.MultiSelect = false;
            dgv.Name = "dgv";
            dgv.ReadOnly = true;
            dgv.RowHeadersWidth = 62;
            dgv.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            dgv.Size = new System.Drawing.Size(700, 182);
            dgv.TabIndex = 17;
            dgv.SelectionChanged += Dgv_SelectionChanged;
            // 
            // CustomerForm
            // 
            BackgroundImage = (System.Drawing.Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            ClientSize = new System.Drawing.Size(760, 520);
            Controls.Add(lblId);
            Controls.Add(txtId);
            Controls.Add(lblName);
            Controls.Add(txtName);
            Controls.Add(lblGender);
            Controls.Add(cmbGender);
            Controls.Add(lblPhone);
            Controls.Add(txtPhone);
            Controls.Add(lblAddress);
            Controls.Add(txtAddress);
            Controls.Add(btnAdd);
            Controls.Add(btnUpdate);
            Controls.Add(btnDelete);
            Controls.Add(btnClear);
            Controls.Add(lblSearch);
            Controls.Add(txtSearch);
            Controls.Add(btnSearch);
            Controls.Add(dgv);
            MinimumSize = new System.Drawing.Size(650, 420);
            Name = "CustomerForm";
            StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            Text = "Customer Management";
            ((System.ComponentModel.ISupportInitialize)dgv).EndInit();
            ResumeLayout(false);
            PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblId;
        private System.Windows.Forms.TextBox txtId;
        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.Label lblGender;
        private System.Windows.Forms.ComboBox cmbGender;
        private System.Windows.Forms.Label lblPhone;
        private System.Windows.Forms.TextBox txtPhone;
        private System.Windows.Forms.Label lblAddress;
        private System.Windows.Forms.TextBox txtAddress;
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
