namespace test1
{
    partial class FormMain
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.pnlSidebar = new System.Windows.Forms.Panel();
            this.btnSignOut = new System.Windows.Forms.Button();
            this.pnlSubAdmin = new System.Windows.Forms.Panel();
            this.btnSubUsers = new System.Windows.Forms.Button();
            this.btnSubMasterData = new System.Windows.Forms.Button();
            this.btnNavAdmin = new System.Windows.Forms.Button();
            this.pnlSubProcurement = new System.Windows.Forms.Panel();
            this.btnSubPOs = new System.Windows.Forms.Button();
            this.btnNavProcurement = new System.Windows.Forms.Button();
            this.pnlSubInventory = new System.Windows.Forms.Panel();
            this.btnSubStocks = new System.Windows.Forms.Button();
            this.btnNavInventory = new System.Windows.Forms.Button();
            this.pnlSubSales = new System.Windows.Forms.Panel();
            this.btnSubCustomers = new System.Windows.Forms.Button();
            this.btnSubInstallations = new System.Windows.Forms.Button();
            this.btnSubTransactionLog = new System.Windows.Forms.Button();
            this.btnSubPayments = new System.Windows.Forms.Button();
            this.btnSubFullSale = new System.Windows.Forms.Button();
            this.btnSubNewSale = new System.Windows.Forms.Button();
            this.btnNavSales = new System.Windows.Forms.Button();
            this.btnNavDashboard = new System.Windows.Forms.Button();
            this.pnlBrand = new System.Windows.Forms.Panel();
            this.lblBrandSub = new System.Windows.Forms.Label();
            this.lblBrandTitle = new System.Windows.Forms.Label();
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.lblUserInfo = new System.Windows.Forms.Label();
            this.lblCurrentViewTitle = new System.Windows.Forms.Label();
            this.pnlContent = new System.Windows.Forms.Panel();
            this.pnlDashboard = new System.Windows.Forms.Panel();
            this.cmbFilter = new System.Windows.Forms.ComboBox();
            this.btnExcel = new System.Windows.Forms.Button();
            this.btnSearch = new System.Windows.Forms.Button();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.lblSearch = new System.Windows.Forms.Label();
            this.dgvUpcomingDues = new System.Windows.Forms.DataGridView();
            this.colCustomer = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colUnit = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDueDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colAmountDue = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colContact = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lblUpcomingTitle = new System.Windows.Forms.Label();
            this.grpMetricOverdue = new System.Windows.Forms.GroupBox();
            this.lblCountOverdue = new System.Windows.Forms.Label();
            this.grpMetricContracts = new System.Windows.Forms.GroupBox();
            this.lblCountContracts = new System.Windows.Forms.Label();
            this.grpMetricStock = new System.Windows.Forms.GroupBox();
            this.lblCountStock = new System.Windows.Forms.Label();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.dataGridViewTextBoxColumn1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn4 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn5 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.pnlSidebar.SuspendLayout();
            this.pnlSubAdmin.SuspendLayout();
            this.pnlSubProcurement.SuspendLayout();
            this.pnlSubInventory.SuspendLayout();
            this.pnlSubSales.SuspendLayout();
            this.pnlBrand.SuspendLayout();
            this.pnlHeader.SuspendLayout();
            this.pnlContent.SuspendLayout();
            this.pnlDashboard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvUpcomingDues)).BeginInit();
            this.grpMetricOverdue.SuspendLayout();
            this.grpMetricContracts.SuspendLayout();
            this.grpMetricStock.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlSidebar
            // 
            this.pnlSidebar.AutoScroll = true;
            this.pnlSidebar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(61)))), ((int)(((byte)(115)))));
            this.pnlSidebar.Controls.Add(this.btnSignOut);
            this.pnlSidebar.Controls.Add(this.pnlSubAdmin);
            this.pnlSidebar.Controls.Add(this.btnNavAdmin);
            this.pnlSidebar.Controls.Add(this.pnlSubProcurement);
            this.pnlSidebar.Controls.Add(this.btnNavProcurement);
            this.pnlSidebar.Controls.Add(this.pnlSubInventory);
            this.pnlSidebar.Controls.Add(this.btnNavInventory);
            this.pnlSidebar.Controls.Add(this.pnlSubSales);
            this.pnlSidebar.Controls.Add(this.btnNavSales);
            this.pnlSidebar.Controls.Add(this.btnNavDashboard);
            this.pnlSidebar.Controls.Add(this.pnlBrand);
            this.pnlSidebar.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlSidebar.Location = new System.Drawing.Point(0, 0);
            this.pnlSidebar.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.pnlSidebar.Name = "pnlSidebar";
            this.pnlSidebar.Size = new System.Drawing.Size(320, 886);
            this.pnlSidebar.TabIndex = 0;
            // 
            // btnSignOut
            // 
            this.btnSignOut.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(45)))), ((int)(((byte)(85)))));
            this.btnSignOut.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnSignOut.FlatAppearance.BorderSize = 0;
            this.btnSignOut.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSignOut.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSignOut.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(150)))), ((int)(((byte)(150)))));
            this.btnSignOut.Location = new System.Drawing.Point(0, 938);
            this.btnSignOut.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnSignOut.Name = "btnSignOut";
            this.btnSignOut.Padding = new System.Windows.Forms.Padding(20, 0, 0, 0);
            this.btnSignOut.Size = new System.Drawing.Size(299, 55);
            this.btnSignOut.TabIndex = 10;
            this.btnSignOut.Text = "🚪  Sign Out / Switch User";
            this.btnSignOut.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnSignOut.UseVisualStyleBackColor = false;
            this.btnSignOut.Click += new System.EventHandler(this.btnSignOut_Click);
            // 
            // pnlSubAdmin
            // 
            this.pnlSubAdmin.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(45)))), ((int)(((byte)(85)))));
            this.pnlSubAdmin.Controls.Add(this.btnSubUsers);
            this.pnlSubAdmin.Controls.Add(this.btnSubMasterData);
            this.pnlSubAdmin.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlSubAdmin.Location = new System.Drawing.Point(0, 840);
            this.pnlSubAdmin.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.pnlSubAdmin.Name = "pnlSubAdmin";
            this.pnlSubAdmin.Size = new System.Drawing.Size(299, 98);
            this.pnlSubAdmin.TabIndex = 9;
            // 
            // btnSubUsers
            // 
            this.btnSubUsers.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnSubUsers.FlatAppearance.BorderSize = 0;
            this.btnSubUsers.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSubUsers.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSubUsers.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(235)))), ((int)(((byte)(255)))));
            this.btnSubUsers.Location = new System.Drawing.Point(0, 49);
            this.btnSubUsers.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnSubUsers.Name = "btnSubUsers";
            this.btnSubUsers.Padding = new System.Windows.Forms.Padding(47, 0, 0, 0);
            this.btnSubUsers.Size = new System.Drawing.Size(299, 49);
            this.btnSubUsers.TabIndex = 1;
            this.btnSubUsers.Text = "👥 User Accounts && Roles";
            this.btnSubUsers.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnSubUsers.UseVisualStyleBackColor = true;
            this.btnSubUsers.Click += new System.EventHandler(this.btnSubUsers_Click);
            // 
            // btnSubMasterData
            // 
            this.btnSubMasterData.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnSubMasterData.FlatAppearance.BorderSize = 0;
            this.btnSubMasterData.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSubMasterData.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSubMasterData.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(235)))), ((int)(((byte)(255)))));
            this.btnSubMasterData.Location = new System.Drawing.Point(0, 0);
            this.btnSubMasterData.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnSubMasterData.Name = "btnSubMasterData";
            this.btnSubMasterData.Padding = new System.Windows.Forms.Padding(47, 0, 0, 0);
            this.btnSubMasterData.Size = new System.Drawing.Size(299, 49);
            this.btnSubMasterData.TabIndex = 0;
            this.btnSubMasterData.Text = "🏷️ Master Data Maintenance";
            this.btnSubMasterData.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnSubMasterData.UseVisualStyleBackColor = true;
            this.btnSubMasterData.Click += new System.EventHandler(this.btnSubMasterData_Click);
            // 
            // btnNavAdmin
            // 
            this.btnNavAdmin.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnNavAdmin.FlatAppearance.BorderSize = 0;
            this.btnNavAdmin.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNavAdmin.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnNavAdmin.ForeColor = System.Drawing.Color.White;
            this.btnNavAdmin.Location = new System.Drawing.Point(0, 785);
            this.btnNavAdmin.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnNavAdmin.Name = "btnNavAdmin";
            this.btnNavAdmin.Padding = new System.Windows.Forms.Padding(20, 0, 0, 0);
            this.btnNavAdmin.Size = new System.Drawing.Size(299, 55);
            this.btnNavAdmin.TabIndex = 8;
            this.btnNavAdmin.Text = "⚙️  Administration && Files  ▾";
            this.btnNavAdmin.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnNavAdmin.UseVisualStyleBackColor = true;
            this.btnNavAdmin.Click += new System.EventHandler(this.btnNavAdmin_Click);
            // 
            // pnlSubProcurement
            // 
            this.pnlSubProcurement.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(45)))), ((int)(((byte)(85)))));
            this.pnlSubProcurement.Controls.Add(this.btnSubPOs);
            this.pnlSubProcurement.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlSubProcurement.Location = new System.Drawing.Point(0, 736);
            this.pnlSubProcurement.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.pnlSubProcurement.Name = "pnlSubProcurement";
            this.pnlSubProcurement.Size = new System.Drawing.Size(299, 49);
            this.pnlSubProcurement.TabIndex = 7;
            // 
            // btnSubPOs
            // 
            this.btnSubPOs.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnSubPOs.FlatAppearance.BorderSize = 0;
            this.btnSubPOs.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSubPOs.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSubPOs.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(235)))), ((int)(((byte)(255)))));
            this.btnSubPOs.Location = new System.Drawing.Point(0, 0);
            this.btnSubPOs.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnSubPOs.Name = "btnSubPOs";
            this.btnSubPOs.Padding = new System.Windows.Forms.Padding(47, 0, 0, 0);
            this.btnSubPOs.Size = new System.Drawing.Size(299, 49);
            this.btnSubPOs.TabIndex = 0;
            this.btnSubPOs.Text = "📑 Purchase Orders && Delivery";
            this.btnSubPOs.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnSubPOs.UseVisualStyleBackColor = true;
            this.btnSubPOs.Click += new System.EventHandler(this.btnSubPOs_Click);
            // 
            // btnNavProcurement
            // 
            this.btnNavProcurement.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnNavProcurement.FlatAppearance.BorderSize = 0;
            this.btnNavProcurement.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNavProcurement.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnNavProcurement.ForeColor = System.Drawing.Color.White;
            this.btnNavProcurement.Location = new System.Drawing.Point(0, 681);
            this.btnNavProcurement.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnNavProcurement.Name = "btnNavProcurement";
            this.btnNavProcurement.Padding = new System.Windows.Forms.Padding(20, 0, 0, 0);
            this.btnNavProcurement.Size = new System.Drawing.Size(299, 55);
            this.btnNavProcurement.TabIndex = 6;
            this.btnNavProcurement.Text = "🏭  Procurement  ▾";
            this.btnNavProcurement.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnNavProcurement.UseVisualStyleBackColor = true;
            this.btnNavProcurement.Click += new System.EventHandler(this.btnNavProcurement_Click);
            // 
            // pnlSubInventory
            // 
            this.pnlSubInventory.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(45)))), ((int)(((byte)(85)))));
            this.pnlSubInventory.Controls.Add(this.btnSubStocks);
            this.pnlSubInventory.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlSubInventory.Location = new System.Drawing.Point(0, 632);
            this.pnlSubInventory.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.pnlSubInventory.Name = "pnlSubInventory";
            this.pnlSubInventory.Size = new System.Drawing.Size(299, 49);
            this.pnlSubInventory.TabIndex = 5;
            // 
            // btnSubStocks
            // 
            this.btnSubStocks.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnSubStocks.FlatAppearance.BorderSize = 0;
            this.btnSubStocks.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSubStocks.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSubStocks.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(235)))), ((int)(((byte)(255)))));
            this.btnSubStocks.Location = new System.Drawing.Point(0, 0);
            this.btnSubStocks.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnSubStocks.Name = "btnSubStocks";
            this.btnSubStocks.Padding = new System.Windows.Forms.Padding(47, 0, 0, 0);
            this.btnSubStocks.Size = new System.Drawing.Size(299, 49);
            this.btnSubStocks.TabIndex = 0;
            this.btnSubStocks.Text = "📦 Stock Availability";
            this.btnSubStocks.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnSubStocks.UseVisualStyleBackColor = true;
            this.btnSubStocks.Click += new System.EventHandler(this.btnSubStocks_Click);
            // 
            // btnNavInventory
            // 
            this.btnNavInventory.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnNavInventory.FlatAppearance.BorderSize = 0;
            this.btnNavInventory.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNavInventory.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnNavInventory.ForeColor = System.Drawing.Color.White;
            this.btnNavInventory.Location = new System.Drawing.Point(0, 577);
            this.btnNavInventory.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnNavInventory.Name = "btnNavInventory";
            this.btnNavInventory.Padding = new System.Windows.Forms.Padding(20, 0, 0, 0);
            this.btnNavInventory.Size = new System.Drawing.Size(299, 55);
            this.btnNavInventory.TabIndex = 4;
            this.btnNavInventory.Text = "📦  Inventory Management  ▾";
            this.btnNavInventory.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnNavInventory.UseVisualStyleBackColor = true;
            this.btnNavInventory.Click += new System.EventHandler(this.btnNavInventory_Click);
            // 
            // pnlSubSales
            // 
            this.pnlSubSales.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(45)))), ((int)(((byte)(85)))));
            this.pnlSubSales.Controls.Add(this.btnSubCustomers);
            this.pnlSubSales.Controls.Add(this.btnSubInstallations);
            this.pnlSubSales.Controls.Add(this.btnSubTransactionLog);
            this.pnlSubSales.Controls.Add(this.btnSubPayments);
            this.pnlSubSales.Controls.Add(this.btnSubFullSale);
            this.pnlSubSales.Controls.Add(this.btnSubNewSale);
            this.pnlSubSales.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlSubSales.Location = new System.Drawing.Point(0, 282);
            this.pnlSubSales.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.pnlSubSales.Name = "pnlSubSales";
            this.pnlSubSales.Size = new System.Drawing.Size(299, 295);
            this.pnlSubSales.TabIndex = 3;
            // 
            // btnSubCustomers
            // 
            this.btnSubCustomers.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnSubCustomers.FlatAppearance.BorderSize = 0;
            this.btnSubCustomers.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSubCustomers.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSubCustomers.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(235)))), ((int)(((byte)(255)))));
            this.btnSubCustomers.Location = new System.Drawing.Point(0, 245);
            this.btnSubCustomers.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnSubCustomers.Name = "btnSubCustomers";
            this.btnSubCustomers.Padding = new System.Windows.Forms.Padding(47, 0, 0, 0);
            this.btnSubCustomers.Size = new System.Drawing.Size(299, 49);
            this.btnSubCustomers.TabIndex = 3;
            this.btnSubCustomers.Text = "👥 Customer Directory";
            this.btnSubCustomers.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnSubCustomers.UseVisualStyleBackColor = true;
            this.btnSubCustomers.Click += new System.EventHandler(this.btnSubCustomers_Click);
            // 
            // btnSubInstallations
            // 
            this.btnSubInstallations.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnSubInstallations.FlatAppearance.BorderSize = 0;
            this.btnSubInstallations.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSubInstallations.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSubInstallations.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(235)))), ((int)(((byte)(255)))));
            this.btnSubInstallations.Location = new System.Drawing.Point(0, 196);
            this.btnSubInstallations.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnSubInstallations.Name = "btnSubInstallations";
            this.btnSubInstallations.Padding = new System.Windows.Forms.Padding(47, 0, 0, 0);
            this.btnSubInstallations.Size = new System.Drawing.Size(299, 49);
            this.btnSubInstallations.TabIndex = 2;
            this.btnSubInstallations.Text = "🔧 Installations && Stock Issue";
            this.btnSubInstallations.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnSubInstallations.UseVisualStyleBackColor = true;
            this.btnSubInstallations.Click += new System.EventHandler(this.btnSubInstallations_Click);
            // 
            // btnSubTransactionLog
            // 
            this.btnSubTransactionLog.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnSubTransactionLog.FlatAppearance.BorderSize = 0;
            this.btnSubTransactionLog.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSubTransactionLog.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSubTransactionLog.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(235)))), ((int)(((byte)(255)))));
            this.btnSubTransactionLog.Location = new System.Drawing.Point(0, 147);
            this.btnSubTransactionLog.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnSubTransactionLog.Name = "btnSubTransactionLog";
            this.btnSubTransactionLog.Padding = new System.Windows.Forms.Padding(47, 0, 0, 0);
            this.btnSubTransactionLog.Size = new System.Drawing.Size(299, 49);
            this.btnSubTransactionLog.TabIndex = 4;
            this.btnSubTransactionLog.Text = "📜 Transaction Log";
            this.btnSubTransactionLog.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnSubTransactionLog.UseVisualStyleBackColor = true;
            this.btnSubTransactionLog.Click += new System.EventHandler(this.btnSubTransactionLog_Click);
            // 
            // btnSubPayments
            // 
            this.btnSubPayments.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnSubPayments.FlatAppearance.BorderSize = 0;
            this.btnSubPayments.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSubPayments.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSubPayments.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(235)))), ((int)(((byte)(255)))));
            this.btnSubPayments.Location = new System.Drawing.Point(0, 98);
            this.btnSubPayments.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnSubPayments.Name = "btnSubPayments";
            this.btnSubPayments.Padding = new System.Windows.Forms.Padding(47, 0, 0, 0);
            this.btnSubPayments.Size = new System.Drawing.Size(299, 49);
            this.btnSubPayments.TabIndex = 1;
            this.btnSubPayments.Text = "💳 Payment Collections";
            this.btnSubPayments.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnSubPayments.UseVisualStyleBackColor = true;
            this.btnSubPayments.Click += new System.EventHandler(this.btnSubPayments_Click);
            // 
            // btnSubFullSale
            // 
            this.btnSubFullSale.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnSubFullSale.FlatAppearance.BorderSize = 0;
            this.btnSubFullSale.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSubFullSale.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSubFullSale.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(235)))), ((int)(((byte)(255)))));
            this.btnSubFullSale.Location = new System.Drawing.Point(0, 49);
            this.btnSubFullSale.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnSubFullSale.Name = "btnSubFullSale";
            this.btnSubFullSale.Padding = new System.Windows.Forms.Padding(47, 0, 0, 0);
            this.btnSubFullSale.Size = new System.Drawing.Size(299, 49);
            this.btnSubFullSale.TabIndex = 5;
            this.btnSubFullSale.Text = "💵 Full Payment / Cash Sale";
            this.btnSubFullSale.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnSubFullSale.UseVisualStyleBackColor = true;
            this.btnSubFullSale.Click += new System.EventHandler(this.btnSubFullSale_Click);
            // 
            // btnSubNewSale
            // 
            this.btnSubNewSale.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnSubNewSale.FlatAppearance.BorderSize = 0;
            this.btnSubNewSale.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSubNewSale.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSubNewSale.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(235)))), ((int)(((byte)(255)))));
            this.btnSubNewSale.Location = new System.Drawing.Point(0, 0);
            this.btnSubNewSale.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnSubNewSale.Name = "btnSubNewSale";
            this.btnSubNewSale.Padding = new System.Windows.Forms.Padding(47, 0, 0, 0);
            this.btnSubNewSale.Size = new System.Drawing.Size(299, 49);
            this.btnSubNewSale.TabIndex = 0;
            this.btnSubNewSale.Text = "🛒 New Installment Contract";
            this.btnSubNewSale.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnSubNewSale.UseVisualStyleBackColor = true;
            this.btnSubNewSale.Click += new System.EventHandler(this.btnSubNewSale_Click);
            // 
            // btnNavSales
            // 
            this.btnNavSales.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnNavSales.FlatAppearance.BorderSize = 0;
            this.btnNavSales.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNavSales.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnNavSales.ForeColor = System.Drawing.Color.White;
            this.btnNavSales.Location = new System.Drawing.Point(0, 227);
            this.btnNavSales.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnNavSales.Name = "btnNavSales";
            this.btnNavSales.Padding = new System.Windows.Forms.Padding(20, 0, 0, 0);
            this.btnNavSales.Size = new System.Drawing.Size(299, 55);
            this.btnNavSales.TabIndex = 2;
            this.btnNavSales.Text = "🛒  Sales && Contracts  ▾";
            this.btnNavSales.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnNavSales.UseVisualStyleBackColor = true;
            this.btnNavSales.Click += new System.EventHandler(this.btnNavSales_Click);
            // 
            // btnNavDashboard
            // 
            this.btnNavDashboard.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnNavDashboard.FlatAppearance.BorderSize = 0;
            this.btnNavDashboard.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNavDashboard.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnNavDashboard.ForeColor = System.Drawing.Color.White;
            this.btnNavDashboard.Location = new System.Drawing.Point(0, 172);
            this.btnNavDashboard.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnNavDashboard.Name = "btnNavDashboard";
            this.btnNavDashboard.Padding = new System.Windows.Forms.Padding(20, 0, 0, 0);
            this.btnNavDashboard.Size = new System.Drawing.Size(299, 55);
            this.btnNavDashboard.TabIndex = 1;
            this.btnNavDashboard.Text = "📊  Dashboard Overview";
            this.btnNavDashboard.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnNavDashboard.UseVisualStyleBackColor = true;
            this.btnNavDashboard.Click += new System.EventHandler(this.btnNavDashboard_Click);
            // 
            // pnlBrand
            // 
            this.pnlBrand.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(45)))), ((int)(((byte)(85)))));
            this.pnlBrand.Controls.Add(this.lblBrandSub);
            this.pnlBrand.Controls.Add(this.lblBrandTitle);
            this.pnlBrand.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlBrand.Location = new System.Drawing.Point(0, 0);
            this.pnlBrand.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.pnlBrand.Name = "pnlBrand";
            this.pnlBrand.Size = new System.Drawing.Size(299, 172);
            this.pnlBrand.TabIndex = 0;
            // 
            // lblBrandSub
            // 
            this.lblBrandSub.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblBrandSub.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(190)))), ((int)(((byte)(215)))), ((int)(((byte)(250)))));
            this.lblBrandSub.Location = new System.Drawing.Point(4, 80);
            this.lblBrandSub.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblBrandSub.Name = "lblBrandSub";
            this.lblBrandSub.Size = new System.Drawing.Size(293, 74);
            this.lblBrandSub.TabIndex = 1;
            this.lblBrandSub.Text = "REFRIGERATION && AIRCONDITIONING\r\nSales •  Installation • Inventory\r\n";
            this.lblBrandSub.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblBrandTitle
            // 
            this.lblBrandTitle.Font = new System.Drawing.Font("Segoe UI", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblBrandTitle.ForeColor = System.Drawing.Color.White;
            this.lblBrandTitle.Location = new System.Drawing.Point(4, 27);
            this.lblBrandTitle.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblBrandTitle.Name = "lblBrandTitle";
            this.lblBrandTitle.Size = new System.Drawing.Size(293, 55);
            this.lblBrandTitle.TabIndex = 0;
            this.lblBrandTitle.Text = "COLLAINE";
            this.lblBrandTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pnlHeader
            // 
            this.pnlHeader.BackColor = System.Drawing.Color.White;
            this.pnlHeader.Controls.Add(this.lblUserInfo);
            this.pnlHeader.Controls.Add(this.lblCurrentViewTitle);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Location = new System.Drawing.Point(320, 0);
            this.pnlHeader.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new System.Drawing.Size(1387, 80);
            this.pnlHeader.TabIndex = 1;
            // 
            // lblUserInfo
            // 
            this.lblUserInfo.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblUserInfo.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblUserInfo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(61)))), ((int)(((byte)(115)))));
            this.lblUserInfo.Location = new System.Drawing.Point(933, 27);
            this.lblUserInfo.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblUserInfo.Name = "lblUserInfo";
            this.lblUserInfo.Size = new System.Drawing.Size(433, 28);
            this.lblUserInfo.TabIndex = 1;
            this.lblUserInfo.Text = "👤 Engr. Nicdao (Admin)";
            this.lblUserInfo.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblCurrentViewTitle
            // 
            this.lblCurrentViewTitle.AutoSize = true;
            this.lblCurrentViewTitle.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCurrentViewTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(61)))), ((int)(((byte)(115)))));
            this.lblCurrentViewTitle.Location = new System.Drawing.Point(27, 23);
            this.lblCurrentViewTitle.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblCurrentViewTitle.Name = "lblCurrentViewTitle";
            this.lblCurrentViewTitle.Size = new System.Drawing.Size(528, 32);
            this.lblCurrentViewTitle.TabIndex = 0;
            this.lblCurrentViewTitle.Text = "Dashboard Overview && Operations Summary";
            // 
            // pnlContent
            // 
            this.pnlContent.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(244)))), ((int)(((byte)(250)))));
            this.pnlContent.Controls.Add(this.pnlDashboard);
            this.pnlContent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlContent.Location = new System.Drawing.Point(320, 80);
            this.pnlContent.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.pnlContent.Name = "pnlContent";
            this.pnlContent.Size = new System.Drawing.Size(1387, 806);
            this.pnlContent.TabIndex = 2;
            // 
            // pnlDashboard
            // 
            this.pnlDashboard.Controls.Add(this.dataGridView1);
            this.pnlDashboard.Controls.Add(this.cmbFilter);
            this.pnlDashboard.Controls.Add(this.btnExcel);
            this.pnlDashboard.Controls.Add(this.btnSearch);
            this.pnlDashboard.Controls.Add(this.txtSearch);
            this.pnlDashboard.Controls.Add(this.lblSearch);
            this.pnlDashboard.Controls.Add(this.dgvUpcomingDues);
            this.pnlDashboard.Controls.Add(this.lblUpcomingTitle);
            this.pnlDashboard.Controls.Add(this.grpMetricOverdue);
            this.pnlDashboard.Controls.Add(this.grpMetricContracts);
            this.pnlDashboard.Controls.Add(this.grpMetricStock);
            this.pnlDashboard.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlDashboard.Location = new System.Drawing.Point(0, 0);
            this.pnlDashboard.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.pnlDashboard.Name = "pnlDashboard";
            this.pnlDashboard.Padding = new System.Windows.Forms.Padding(33, 31, 33, 31);
            this.pnlDashboard.Size = new System.Drawing.Size(1387, 806);
            this.pnlDashboard.TabIndex = 0;
            this.pnlDashboard.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlDashboard_Paint);
            // 
            // cmbFilter
            // 
            this.cmbFilter.FormattingEnabled = true;
            this.cmbFilter.Location = new System.Drawing.Point(600, 210);
            this.cmbFilter.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.cmbFilter.Name = "cmbFilter";
            this.cmbFilter.Size = new System.Drawing.Size(179, 24);
            this.cmbFilter.TabIndex = 9;
            this.cmbFilter.SelectedIndexChanged += new System.EventHandler(this.cmbFilter_SelectedIndexChanged);
            // 
            // btnExcel
            // 
            this.btnExcel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(21)))), ((int)(((byte)(128)))), ((int)(((byte)(61)))));
            this.btnExcel.FlatAppearance.BorderSize = 0;
            this.btnExcel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnExcel.Font = new System.Drawing.Font("Segoe UI Semibold", 8.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnExcel.ForeColor = System.Drawing.Color.White;
            this.btnExcel.Location = new System.Drawing.Point(1219, 208);
            this.btnExcel.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnExcel.Name = "btnExcel";
            this.btnExcel.Size = new System.Drawing.Size(135, 30);
            this.btnExcel.TabIndex = 10;
            this.btnExcel.Text = "Export Excel";
            this.btnExcel.UseVisualStyleBackColor = false;
            this.btnExcel.Click += new System.EventHandler(this.btnExcel_Click);
            // 
            // btnSearch
            // 
            this.btnSearch.Location = new System.Drawing.Point(1109, 208);
            this.btnSearch.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new System.Drawing.Size(100, 30);
            this.btnSearch.TabIndex = 7;
            this.btnSearch.Text = "Search";
            this.btnSearch.UseVisualStyleBackColor = true;
            // 
            // txtSearch
            // 
            this.txtSearch.Location = new System.Drawing.Point(853, 210);
            this.txtSearch.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Size = new System.Drawing.Size(245, 22);
            this.txtSearch.TabIndex = 6;
            this.txtSearch.TextChanged += new System.EventHandler(this.txtSearch_TextChanged);
            // 
            // lblSearch
            // 
            this.lblSearch.AutoSize = true;
            this.lblSearch.Location = new System.Drawing.Point(789, 214);
            this.lblSearch.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblSearch.Name = "lblSearch";
            this.lblSearch.Size = new System.Drawing.Size(53, 16);
            this.lblSearch.TabIndex = 8;
            this.lblSearch.Text = "Search:";
            // 
            // dgvUpcomingDues
            // 
            this.dgvUpcomingDues.AllowUserToAddRows = false;
            this.dgvUpcomingDues.AllowUserToDeleteRows = false;
            this.dgvUpcomingDues.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvUpcomingDues.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvUpcomingDues.BackgroundColor = System.Drawing.Color.White;
            this.dgvUpcomingDues.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvUpcomingDues.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colCustomer,
            this.colUnit,
            this.colDueDate,
            this.colAmountDue,
            this.colContact});
            this.dgvUpcomingDues.Location = new System.Drawing.Point(33, 252);
            this.dgvUpcomingDues.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.dgvUpcomingDues.Name = "dgvUpcomingDues";
            this.dgvUpcomingDues.ReadOnly = true;
            this.dgvUpcomingDues.RowHeadersWidth = 51;
            this.dgvUpcomingDues.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvUpcomingDues.Size = new System.Drawing.Size(1320, 306);
            this.dgvUpcomingDues.TabIndex = 4;
            this.dgvUpcomingDues.CellFormatting += new System.Windows.Forms.DataGridViewCellFormattingEventHandler(this.dgvUpcomingDues_CellFormatting);
            // 
            // colCustomer
            // 
            this.colCustomer.HeaderText = "Customer Name";
            this.colCustomer.MinimumWidth = 6;
            this.colCustomer.Name = "colCustomer";
            this.colCustomer.ReadOnly = true;
            // 
            // colUnit
            // 
            this.colUnit.HeaderText = "Unit Purchased";
            this.colUnit.MinimumWidth = 6;
            this.colUnit.Name = "colUnit";
            this.colUnit.ReadOnly = true;
            // 
            // colDueDate
            // 
            this.colDueDate.HeaderText = "Due Date";
            this.colDueDate.MinimumWidth = 6;
            this.colDueDate.Name = "colDueDate";
            this.colDueDate.ReadOnly = true;
            // 
            // colAmountDue
            // 
            this.colAmountDue.HeaderText = "Amount Due";
            this.colAmountDue.MinimumWidth = 6;
            this.colAmountDue.Name = "colAmountDue";
            this.colAmountDue.ReadOnly = true;
            // 
            // colContact
            // 
            this.colContact.HeaderText = "Contact #";
            this.colContact.MinimumWidth = 6;
            this.colContact.Name = "colContact";
            this.colContact.ReadOnly = true;
            // 
            // lblUpcomingTitle
            // 
            this.lblUpcomingTitle.AutoSize = true;
            this.lblUpcomingTitle.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblUpcomingTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(61)))), ((int)(((byte)(115)))));
            this.lblUpcomingTitle.Location = new System.Drawing.Point(29, 207);
            this.lblUpcomingTitle.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblUpcomingTitle.Name = "lblUpcomingTitle";
            this.lblUpcomingTitle.Size = new System.Drawing.Size(531, 28);
            this.lblUpcomingTitle.TabIndex = 3;
            this.lblUpcomingTitle.Text = "Upcoming Collections Due (Collections Alert Schedule)";
            // 
            // grpMetricOverdue
            // 
            this.grpMetricOverdue.BackColor = System.Drawing.Color.White;
            this.grpMetricOverdue.Controls.Add(this.lblCountOverdue);
            this.grpMetricOverdue.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpMetricOverdue.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(180)))), ((int)(((byte)(40)))), ((int)(((byte)(40)))));
            this.grpMetricOverdue.Location = new System.Drawing.Point(893, 31);
            this.grpMetricOverdue.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.grpMetricOverdue.Name = "grpMetricOverdue";
            this.grpMetricOverdue.Padding = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.grpMetricOverdue.Size = new System.Drawing.Size(400, 142);
            this.grpMetricOverdue.TabIndex = 2;
            this.grpMetricOverdue.TabStop = false;
            this.grpMetricOverdue.Text = "⚠️ Overdue Collections";
            this.grpMetricOverdue.Enter += new System.EventHandler(this.grpMetricOverdue_Enter);
            // 
            // lblCountOverdue
            // 
            this.lblCountOverdue.AutoSize = true;
            this.lblCountOverdue.Font = new System.Drawing.Font("Segoe UI", 32F, System.Drawing.FontStyle.Bold);
            this.lblCountOverdue.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(185)))), ((int)(((byte)(28)))), ((int)(((byte)(28)))));
            this.lblCountOverdue.Location = new System.Drawing.Point(33, 43);
            this.lblCountOverdue.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblCountOverdue.Name = "lblCountOverdue";
            this.lblCountOverdue.Size = new System.Drawing.Size(61, 72);
            this.lblCountOverdue.TabIndex = 0;
            this.lblCountOverdue.Text = "0";
            // 
            // grpMetricContracts
            // 
            this.grpMetricContracts.BackColor = System.Drawing.Color.White;
            this.grpMetricContracts.Controls.Add(this.lblCountContracts);
            this.grpMetricContracts.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpMetricContracts.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(61)))), ((int)(((byte)(115)))));
            this.grpMetricContracts.Location = new System.Drawing.Point(460, 31);
            this.grpMetricContracts.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.grpMetricContracts.Name = "grpMetricContracts";
            this.grpMetricContracts.Padding = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.grpMetricContracts.Size = new System.Drawing.Size(400, 142);
            this.grpMetricContracts.TabIndex = 1;
            this.grpMetricContracts.TabStop = false;
            this.grpMetricContracts.Text = "📋 Active Installment Contracts";
            // 
            // lblCountContracts
            // 
            this.lblCountContracts.AutoSize = true;
            this.lblCountContracts.Font = new System.Drawing.Font("Segoe UI", 32F, System.Drawing.FontStyle.Bold);
            this.lblCountContracts.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(61)))), ((int)(((byte)(115)))));
            this.lblCountContracts.Location = new System.Drawing.Point(33, 43);
            this.lblCountContracts.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblCountContracts.Name = "lblCountContracts";
            this.lblCountContracts.Size = new System.Drawing.Size(61, 72);
            this.lblCountContracts.TabIndex = 0;
            this.lblCountContracts.Text = "0";
            // 
            // grpMetricStock
            // 
            this.grpMetricStock.BackColor = System.Drawing.Color.White;
            this.grpMetricStock.Controls.Add(this.lblCountStock);
            this.grpMetricStock.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpMetricStock.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(21)))), ((int)(((byte)(128)))), ((int)(((byte)(61)))));
            this.grpMetricStock.Location = new System.Drawing.Point(33, 31);
            this.grpMetricStock.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.grpMetricStock.Name = "grpMetricStock";
            this.grpMetricStock.Padding = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.grpMetricStock.Size = new System.Drawing.Size(400, 142);
            this.grpMetricStock.TabIndex = 0;
            this.grpMetricStock.TabStop = false;
            this.grpMetricStock.Text = "📦 Physical Units in Stock";
            // 
            // lblCountStock
            // 
            this.lblCountStock.AutoSize = true;
            this.lblCountStock.Font = new System.Drawing.Font("Segoe UI", 32F, System.Drawing.FontStyle.Bold);
            this.lblCountStock.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(21)))), ((int)(((byte)(128)))), ((int)(((byte)(61)))));
            this.lblCountStock.Location = new System.Drawing.Point(33, 43);
            this.lblCountStock.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblCountStock.Name = "lblCountStock";
            this.lblCountStock.Size = new System.Drawing.Size(61, 72);
            this.lblCountStock.TabIndex = 0;
            this.lblCountStock.Text = "0";
            // 
            // dataGridView1
            // 
            this.dataGridView1.AllowUserToAddRows = false;
            this.dataGridView1.AllowUserToDeleteRows = false;
            this.dataGridView1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dataGridView1.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridView1.BackgroundColor = System.Drawing.Color.White;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.dataGridViewTextBoxColumn1,
            this.dataGridViewTextBoxColumn2,
            this.dataGridViewTextBoxColumn3,
            this.dataGridViewTextBoxColumn4,
            this.dataGridViewTextBoxColumn5});
            this.dataGridView1.Location = new System.Drawing.Point(33, 250);
            this.dataGridView1.Margin = new System.Windows.Forms.Padding(4);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.ReadOnly = true;
            this.dataGridView1.RowHeadersWidth = 51;
            this.dataGridView1.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridView1.Size = new System.Drawing.Size(1320, 306);
            this.dataGridView1.TabIndex = 11;
            // 
            // dataGridViewTextBoxColumn1
            // 
            this.dataGridViewTextBoxColumn1.HeaderText = "Customer Name";
            this.dataGridViewTextBoxColumn1.MinimumWidth = 6;
            this.dataGridViewTextBoxColumn1.Name = "dataGridViewTextBoxColumn1";
            this.dataGridViewTextBoxColumn1.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn2
            // 
            this.dataGridViewTextBoxColumn2.HeaderText = "Unit Purchased";
            this.dataGridViewTextBoxColumn2.MinimumWidth = 6;
            this.dataGridViewTextBoxColumn2.Name = "dataGridViewTextBoxColumn2";
            this.dataGridViewTextBoxColumn2.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn3
            // 
            this.dataGridViewTextBoxColumn3.HeaderText = "Due Date";
            this.dataGridViewTextBoxColumn3.MinimumWidth = 6;
            this.dataGridViewTextBoxColumn3.Name = "dataGridViewTextBoxColumn3";
            this.dataGridViewTextBoxColumn3.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn4
            // 
            this.dataGridViewTextBoxColumn4.HeaderText = "Amount Due";
            this.dataGridViewTextBoxColumn4.MinimumWidth = 6;
            this.dataGridViewTextBoxColumn4.Name = "dataGridViewTextBoxColumn4";
            this.dataGridViewTextBoxColumn4.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn5
            // 
            this.dataGridViewTextBoxColumn5.HeaderText = "Contact #";
            this.dataGridViewTextBoxColumn5.MinimumWidth = 6;
            this.dataGridViewTextBoxColumn5.Name = "dataGridViewTextBoxColumn5";
            this.dataGridViewTextBoxColumn5.ReadOnly = true;
            // 
            // FormMain
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1707, 886);
            this.Controls.Add(this.pnlContent);
            this.Controls.Add(this.pnlHeader);
            this.Controls.Add(this.pnlSidebar);
            this.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.Name = "FormMain";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Collaine RAC Services - Enterprise Installment & Inventory ERP System";
            this.Load += new System.EventHandler(this.FormMain_Load);
            this.pnlSidebar.ResumeLayout(false);
            this.pnlSubAdmin.ResumeLayout(false);
            this.pnlSubProcurement.ResumeLayout(false);
            this.pnlSubInventory.ResumeLayout(false);
            this.pnlSubSales.ResumeLayout(false);
            this.pnlBrand.ResumeLayout(false);
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.pnlContent.ResumeLayout(false);
            this.pnlDashboard.ResumeLayout(false);
            this.pnlDashboard.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvUpcomingDues)).EndInit();
            this.grpMetricOverdue.ResumeLayout(false);
            this.grpMetricOverdue.PerformLayout();
            this.grpMetricContracts.ResumeLayout(false);
            this.grpMetricContracts.PerformLayout();
            this.grpMetricStock.ResumeLayout(false);
            this.grpMetricStock.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlSidebar;
        private System.Windows.Forms.Panel pnlBrand;
        private System.Windows.Forms.Label lblBrandSub;
        private System.Windows.Forms.Label lblBrandTitle;
        private System.Windows.Forms.Button btnNavDashboard;
        private System.Windows.Forms.Button btnNavSales;
        private System.Windows.Forms.Panel pnlSubSales;
        private System.Windows.Forms.Button btnSubNewSale;
        private System.Windows.Forms.Button btnSubFullSale;
        private System.Windows.Forms.Button btnSubPayments;
        private System.Windows.Forms.Button btnSubTransactionLog;
        private System.Windows.Forms.Button btnSubInstallations;
        private System.Windows.Forms.Button btnSubCustomers;
        private System.Windows.Forms.Button btnNavInventory;
        private System.Windows.Forms.Panel pnlSubInventory;
        private System.Windows.Forms.Button btnSubStocks;
        private System.Windows.Forms.Button btnNavProcurement;
        private System.Windows.Forms.Panel pnlSubProcurement;
        private System.Windows.Forms.Button btnSubPOs;
        private System.Windows.Forms.Button btnNavAdmin;
        private System.Windows.Forms.Panel pnlSubAdmin;
        private System.Windows.Forms.Button btnSubMasterData;
        private System.Windows.Forms.Button btnSubUsers;
        private System.Windows.Forms.Button btnSignOut;
        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblCurrentViewTitle;
        private System.Windows.Forms.Label lblUserInfo;
        private System.Windows.Forms.Panel pnlContent;
        private System.Windows.Forms.Panel pnlDashboard;
        private System.Windows.Forms.GroupBox grpMetricStock;
        private System.Windows.Forms.Label lblCountStock;
        private System.Windows.Forms.GroupBox grpMetricContracts;
        private System.Windows.Forms.Label lblCountContracts;
        private System.Windows.Forms.GroupBox grpMetricOverdue;
        private System.Windows.Forms.Label lblCountOverdue;
        private System.Windows.Forms.Label lblUpcomingTitle;
        private System.Windows.Forms.DataGridView dgvUpcomingDues;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCustomer;
        private System.Windows.Forms.DataGridViewTextBoxColumn colUnit;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDueDate;
        private System.Windows.Forms.DataGridViewTextBoxColumn colAmountDue;
        private System.Windows.Forms.DataGridViewTextBoxColumn colContact;
        private System.Windows.Forms.Button btnSearch;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Label lblSearch;
        private System.Windows.Forms.ComboBox cmbFilter;
        private System.Windows.Forms.Button btnExcel;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn1;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn2;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn3;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn4;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn5;
    }
}
