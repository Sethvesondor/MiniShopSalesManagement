namespace MiniShopSalesManagement
{
    partial class MainForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainForm));
            btnProduct = new System.Windows.Forms.Button();
            btnCustomer = new System.Windows.Forms.Button();
            btnSales = new System.Windows.Forms.Button();
            btnExit = new System.Windows.Forms.Button();
            SuspendLayout();
            // 
            // btnProduct
            // 
            btnProduct.BackColor = System.Drawing.Color.White;
            btnProduct.Font = new System.Drawing.Font("Segoe UI", 10F);
            btnProduct.Location = new System.Drawing.Point(256, 156);
            btnProduct.Name = "btnProduct";
            btnProduct.Size = new System.Drawing.Size(187, 48);
            btnProduct.TabIndex = 1;
            btnProduct.Text = "1. Product Management";
            btnProduct.UseVisualStyleBackColor = false;
            btnProduct.Click += BtnProduct_Click;
            // 
            // btnCustomer
            // 
            btnCustomer.Font = new System.Drawing.Font("Segoe UI", 10F);
            btnCustomer.Location = new System.Drawing.Point(255, 219);
            btnCustomer.Name = "btnCustomer";
            btnCustomer.Size = new System.Drawing.Size(188, 40);
            btnCustomer.TabIndex = 2;
            btnCustomer.Text = "2. Customer Management";
            btnCustomer.UseVisualStyleBackColor = true;
            btnCustomer.Click += BtnCustomer_Click;
            // 
            // btnSales
            // 
            btnSales.Font = new System.Drawing.Font("Segoe UI", 10F);
            btnSales.Location = new System.Drawing.Point(255, 278);
            btnSales.Name = "btnSales";
            btnSales.Size = new System.Drawing.Size(198, 40);
            btnSales.TabIndex = 3;
            btnSales.Text = "3. Sales Management";
            btnSales.UseVisualStyleBackColor = true;
            btnSales.Click += BtnSales_Click;
            // 
            // btnExit
            // 
            btnExit.Font = new System.Drawing.Font("Segoe UI", 10F);
            btnExit.Location = new System.Drawing.Point(255, 337);
            btnExit.Name = "btnExit";
            btnExit.Size = new System.Drawing.Size(198, 35);
            btnExit.TabIndex = 4;
            btnExit.Text = "Exit";
            btnExit.UseVisualStyleBackColor = true;
            btnExit.Click += BtnExit_Click;
            // 
            // MainForm
            // 
            BackColor = System.Drawing.Color.PaleTurquoise;
            BackgroundImage = (System.Drawing.Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            ClientSize = new System.Drawing.Size(661, 439);
            Controls.Add(btnProduct);
            Controls.Add(btnCustomer);
            Controls.Add(btnSales);
            Controls.Add(btnExit);
            FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "MainForm";
            StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            Text = "Mini Shop Sales Management System";
            ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Button btnProduct;
        private System.Windows.Forms.Button btnCustomer;
        private System.Windows.Forms.Button btnSales;
        private System.Windows.Forms.Button btnExit;
    }
}
