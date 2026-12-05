namespace test1
{
    partial class FormMasterData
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
            this.pnlTop = new System.Windows.Forms.Panel();
            this.tabMaster = new System.Windows.Forms.TabControl();
            this.tabBrands = new System.Windows.Forms.TabPage();
            this.dgvBrands = new System.Windows.Forms.DataGridView();
            this.pnlBrandInput = new System.Windows.Forms.Panel();
            this.btnUnlinkBrand = new System.Windows.Forms.Button();
            this.btnAddBrand = new System.Windows.Forms.Button();
            this.cmbBrandName = new System.Windows.Forms.ComboBox();
            this.lblBrandName = new System.Windows.Forms.Label();
            this.cmbBrandSupplier = new System.Windows.Forms.ComboBox();
            this.lblBrandSupplier = new System.Windows.Forms.Label();
            this.tabTypes = new System.Windows.Forms.TabPage();
            this.dgvTypes = new System.Windows.Forms.DataGridView();
            this.pnlTypeInput = new System.Windows.Forms.Panel();
            this.btnAddType = new System.Windows.Forms.Button();
            this.txtTypeName = new System.Windows.Forms.TextBox();
            this.lblTypeName = new System.Windows.Forms.Label();
            this.tabHP = new System.Windows.Forms.TabPage();
            this.dgvHP = new System.Windows.Forms.DataGridView();
            this.pnlHPInput = new System.Windows.Forms.Panel();
            this.btnAddHP = new System.Windows.Forms.Button();
            this.txtHPRating = new System.Windows.Forms.TextBox();
            this.lblHP = new System.Windows.Forms.Label();
            this.tabSuppliers = new System.Windows.Forms.TabPage();
            this.dgvSuppliers = new System.Windows.Forms.DataGridView();
            this.pnlSupplierInput = new System.Windows.Forms.Panel();
            this.txtSupAddress = new System.Windows.Forms.TextBox();
            this.lblSupAddress = new System.Windows.Forms.Label();
            this.btnAddSupplier = new System.Windows.Forms.Button();
            this.txtSupContact = new System.Windows.Forms.TextBox();
            this.lblSupContact = new System.Windows.Forms.Label();
            this.txtSupPerson = new System.Windows.Forms.TextBox();
            this.lblSupPerson = new System.Windows.Forms.Label();
            this.txtSupName = new System.Windows.Forms.TextBox();
            this.lblSupName = new System.Windows.Forms.Label();
            this.tabCatalog = new System.Windows.Forms.TabPage();
            this.dgvCatalog = new System.Windows.Forms.DataGridView();
            this.pnlCatalogInput = new System.Windows.Forms.Panel();
            this.btnClearCatalog = new System.Windows.Forms.Button();
            this.btnUpdateCatalogItem = new System.Windows.Forms.Button();
            this.btnAddCatalogItem = new System.Windows.Forms.Button();
            this.nudCatCost = new System.Windows.Forms.NumericUpDown();
            this.lblCatCost = new System.Windows.Forms.Label();
            this.cmbCatInverter = new System.Windows.Forms.ComboBox();
            this.lblCatInverter = new System.Windows.Forms.Label();
            this.cmbCatHP = new System.Windows.Forms.ComboBox();
            this.lblCatHP = new System.Windows.Forms.Label();
            this.cmbCatType = new System.Windows.Forms.ComboBox();
            this.lblCatType = new System.Windows.Forms.Label();
            this.txtCatModel = new System.Windows.Forms.TextBox();
            this.lblCatModel = new System.Windows.Forms.Label();
            this.cmbCatBrand = new System.Windows.Forms.ComboBox();
            this.lblCatBrand = new System.Windows.Forms.Label();
            this.cmbCatSupplier = new System.Windows.Forms.ComboBox();
            this.lblCatSupplier = new System.Windows.Forms.Label();
            this.tabPayMethods = new System.Windows.Forms.TabPage();
            this.dgvPayMethods = new System.Windows.Forms.DataGridView();
            this.pnlPayMethodInput = new System.Windows.Forms.Panel();
            this.btnAddPayMethod = new System.Windows.Forms.Button();
            this.txtPayMethodName = new System.Windows.Forms.TextBox();
            this.lblPayMethodName = new System.Windows.Forms.Label();
            this.tabMaster.SuspendLayout();
            this.tabBrands.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvBrands)).BeginInit();
            this.pnlBrandInput.SuspendLayout();
            this.tabTypes.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTypes)).BeginInit();
            this.pnlTypeInput.SuspendLayout();
            this.tabHP.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvHP)).BeginInit();
            this.pnlHPInput.SuspendLayout();
            this.tabSuppliers.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSuppliers)).BeginInit();
            this.pnlSupplierInput.SuspendLayout();
            this.tabCatalog.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCatalog)).BeginInit();
            this.pnlCatalogInput.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudCatCost)).BeginInit();
            this.tabPayMethods.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPayMethods)).BeginInit();
            this.pnlPayMethodInput.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlTop
            // 
            this.pnlTop.BackColor = System.Drawing.Color.White;
            this.pnlTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTop.Location = new System.Drawing.Point(0, 0);
            this.pnlTop.Name = "pnlTop";
            this.pnlTop.Size = new System.Drawing.Size(1000, 75);
            this.pnlTop.TabIndex = 0;
            // 
            // tabMaster
            // 
            this.tabMaster.Controls.Add(this.tabBrands);
            this.tabMaster.Controls.Add(this.tabTypes);
            this.tabMaster.Controls.Add(this.tabHP);
            this.tabMaster.Controls.Add(this.tabSuppliers);
            this.tabMaster.Controls.Add(this.tabCatalog);
            this.tabMaster.Controls.Add(this.tabPayMethods);
            this.tabMaster.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabMaster.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tabMaster.Location = new System.Drawing.Point(0, 75);
            this.tabMaster.Name = "tabMaster";
            this.tabMaster.SelectedIndex = 0;
            this.tabMaster.Size = new System.Drawing.Size(1000, 525);
            this.tabMaster.TabIndex = 1;
            // 
            // tabBrands
            // 
            this.tabBrands.Controls.Add(this.dgvBrands);
            this.tabBrands.Controls.Add(this.pnlBrandInput);
            this.tabBrands.Location = new System.Drawing.Point(4, 26);
            this.tabBrands.Name = "tabBrands";
            this.tabBrands.Padding = new System.Windows.Forms.Padding(15);
            this.tabBrands.Size = new System.Drawing.Size(992, 495);
            this.tabBrands.TabIndex = 0;
            this.tabBrands.Text = "🏷️ AC Brands";
            this.tabBrands.UseVisualStyleBackColor = true;
            // 
            // dgvBrands
            // 
            this.dgvBrands.AllowUserToAddRows = false;
            this.dgvBrands.AllowUserToDeleteRows = false;
            this.dgvBrands.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvBrands.BackgroundColor = System.Drawing.Color.White;
            this.dgvBrands.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvBrands.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvBrands.Location = new System.Drawing.Point(15, 75);
            this.dgvBrands.Name = "dgvBrands";
            this.dgvBrands.ReadOnly = true;
            this.dgvBrands.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvBrands.Size = new System.Drawing.Size(962, 405);
            this.dgvBrands.TabIndex = 1;
            this.dgvBrands.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvBrands_CellClick);
            // 
            // pnlBrandInput
            // 
            this.pnlBrandInput.Controls.Add(this.btnUnlinkBrand);
            this.pnlBrandInput.Controls.Add(this.btnAddBrand);
            this.pnlBrandInput.Controls.Add(this.cmbBrandName);
            this.pnlBrandInput.Controls.Add(this.lblBrandName);
            this.pnlBrandInput.Controls.Add(this.cmbBrandSupplier);
            this.pnlBrandInput.Controls.Add(this.lblBrandSupplier);
            this.pnlBrandInput.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlBrandInput.Location = new System.Drawing.Point(15, 15);
            this.pnlBrandInput.Name = "pnlBrandInput";
            this.pnlBrandInput.Size = new System.Drawing.Size(962, 60);
            this.pnlBrandInput.TabIndex = 0;
            // 
            // btnUnlinkBrand
            // 
            this.btnUnlinkBrand.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(185)))), ((int)(((byte)(28)))), ((int)(((byte)(28)))));
            this.btnUnlinkBrand.FlatAppearance.BorderSize = 0;
            this.btnUnlinkBrand.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnUnlinkBrand.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnUnlinkBrand.ForeColor = System.Drawing.Color.White;
            this.btnUnlinkBrand.Location = new System.Drawing.Point(810, 12);
            this.btnUnlinkBrand.Name = "btnUnlinkBrand";
            this.btnUnlinkBrand.Size = new System.Drawing.Size(145, 32);
            this.btnUnlinkBrand.TabIndex = 5;
            this.btnUnlinkBrand.Text = "🗑  Unlink Brand";
            this.btnUnlinkBrand.UseVisualStyleBackColor = false;
            this.btnUnlinkBrand.Click += new System.EventHandler(this.btnUnlinkBrand_Click);
            // 
            // btnAddBrand
            // 
            this.btnAddBrand.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(61)))), ((int)(((byte)(115)))));
            this.btnAddBrand.FlatAppearance.BorderSize = 0;
            this.btnAddBrand.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddBrand.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAddBrand.ForeColor = System.Drawing.Color.White;
            this.btnAddBrand.Location = new System.Drawing.Point(640, 12);
            this.btnAddBrand.Name = "btnAddBrand";
            this.btnAddBrand.Size = new System.Drawing.Size(160, 32);
            this.btnAddBrand.TabIndex = 4;
            this.btnAddBrand.Text = "➕  Add / Link Brand";
            this.btnAddBrand.UseVisualStyleBackColor = false;
            this.btnAddBrand.Click += new System.EventHandler(this.btnAddBrand_Click);
            // 
            // cmbBrandName
            // 
            this.cmbBrandName.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbBrandName.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbBrandName.FormattingEnabled = true;
            this.cmbBrandName.Location = new System.Drawing.Point(440, 15);
            this.cmbBrandName.Name = "cmbBrandName";
            this.cmbBrandName.Size = new System.Drawing.Size(190, 25);
            this.cmbBrandName.TabIndex = 3;
            // 
            // lblBrandName
            // 
            this.lblBrandName.AutoSize = true;
            this.lblBrandName.Location = new System.Drawing.Point(345, 19);
            this.lblBrandName.Name = "lblBrandName";
            this.lblBrandName.Size = new System.Drawing.Size(90, 17);
            this.lblBrandName.TabIndex = 2;
            this.lblBrandName.Text = "Brand Name:";
            // 
            // cmbBrandSupplier
            // 
            this.cmbBrandSupplier.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbBrandSupplier.FormattingEnabled = true;
            this.cmbBrandSupplier.Location = new System.Drawing.Point(85, 15);
            this.cmbBrandSupplier.Name = "cmbBrandSupplier";
            this.cmbBrandSupplier.Size = new System.Drawing.Size(250, 25);
            this.cmbBrandSupplier.TabIndex = 1;
            // 
            // lblBrandSupplier
            // 
            this.lblBrandSupplier.AutoSize = true;
            this.lblBrandSupplier.Location = new System.Drawing.Point(15, 19);
            this.lblBrandSupplier.Name = "lblBrandSupplier";
            this.lblBrandSupplier.Size = new System.Drawing.Size(64, 17);
            this.lblBrandSupplier.TabIndex = 0;
            this.lblBrandSupplier.Text = "Supplier:";
            // 
            // tabTypes
            // 
            this.tabTypes.Controls.Add(this.dgvTypes);
            this.tabTypes.Controls.Add(this.pnlTypeInput);
            this.tabTypes.Location = new System.Drawing.Point(4, 26);
            this.tabTypes.Name = "tabTypes";
            this.tabTypes.Padding = new System.Windows.Forms.Padding(15);
            this.tabTypes.Size = new System.Drawing.Size(992, 495);
            this.tabTypes.TabIndex = 1;
            this.tabTypes.Text = "❄️ AC Unit Types";
            this.tabTypes.UseVisualStyleBackColor = true;
            // 
            // dgvTypes
            // 
            this.dgvTypes.AllowUserToAddRows = false;
            this.dgvTypes.AllowUserToDeleteRows = false;
            this.dgvTypes.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvTypes.BackgroundColor = System.Drawing.Color.White;
            this.dgvTypes.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvTypes.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvTypes.Location = new System.Drawing.Point(15, 75);
            this.dgvTypes.Name = "dgvTypes";
            this.dgvTypes.ReadOnly = true;
            this.dgvTypes.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvTypes.Size = new System.Drawing.Size(962, 405);
            this.dgvTypes.TabIndex = 2;
            // 
            // pnlTypeInput
            // 
            this.pnlTypeInput.Controls.Add(this.btnAddType);
            this.pnlTypeInput.Controls.Add(this.txtTypeName);
            this.pnlTypeInput.Controls.Add(this.lblTypeName);
            this.pnlTypeInput.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTypeInput.Location = new System.Drawing.Point(15, 15);
            this.pnlTypeInput.Name = "pnlTypeInput";
            this.pnlTypeInput.Size = new System.Drawing.Size(962, 60);
            this.pnlTypeInput.TabIndex = 1;
            // 
            // btnAddType
            // 
            this.btnAddType.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(61)))), ((int)(((byte)(115)))));
            this.btnAddType.FlatAppearance.BorderSize = 0;
            this.btnAddType.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddType.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAddType.ForeColor = System.Drawing.Color.White;
            this.btnAddType.Location = new System.Drawing.Point(400, 12);
            this.btnAddType.Name = "btnAddType";
            this.btnAddType.Size = new System.Drawing.Size(160, 32);
            this.btnAddType.TabIndex = 2;
            this.btnAddType.Text = "➕  Add Unit Type";
            this.btnAddType.UseVisualStyleBackColor = false;
            this.btnAddType.Click += new System.EventHandler(this.btnAddType_Click);
            // 
            // txtTypeName
            // 
            this.txtTypeName.Location = new System.Drawing.Point(145, 16);
            this.txtTypeName.Name = "txtTypeName";
            this.txtTypeName.Size = new System.Drawing.Size(235, 25);
            this.txtTypeName.TabIndex = 1;
            // 
            // lblTypeName
            // 
            this.lblTypeName.AutoSize = true;
            this.lblTypeName.Location = new System.Drawing.Point(15, 19);
            this.lblTypeName.Name = "lblTypeName";
            this.lblTypeName.Size = new System.Drawing.Size(104, 17);
            this.lblTypeName.TabIndex = 0;
            this.lblTypeName.Text = "Unit Type Name:";
            // 
            // tabHP
            // 
            this.tabHP.Controls.Add(this.dgvHP);
            this.tabHP.Controls.Add(this.pnlHPInput);
            this.tabHP.Location = new System.Drawing.Point(4, 26);
            this.tabHP.Name = "tabHP";
            this.tabHP.Padding = new System.Windows.Forms.Padding(15);
            this.tabHP.Size = new System.Drawing.Size(992, 495);
            this.tabHP.TabIndex = 2;
            this.tabHP.Text = "⚡ Horsepower (HP)";
            this.tabHP.UseVisualStyleBackColor = true;
            // 
            // dgvHP
            // 
            this.dgvHP.AllowUserToAddRows = false;
            this.dgvHP.AllowUserToDeleteRows = false;
            this.dgvHP.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvHP.BackgroundColor = System.Drawing.Color.White;
            this.dgvHP.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvHP.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvHP.Location = new System.Drawing.Point(15, 75);
            this.dgvHP.Name = "dgvHP";
            this.dgvHP.ReadOnly = true;
            this.dgvHP.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvHP.Size = new System.Drawing.Size(962, 405);
            this.dgvHP.TabIndex = 2;
            // 
            // pnlHPInput
            // 
            this.pnlHPInput.Controls.Add(this.btnAddHP);
            this.pnlHPInput.Controls.Add(this.txtHPRating);
            this.pnlHPInput.Controls.Add(this.lblHP);
            this.pnlHPInput.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHPInput.Location = new System.Drawing.Point(15, 15);
            this.pnlHPInput.Name = "pnlHPInput";
            this.pnlHPInput.Size = new System.Drawing.Size(962, 60);
            this.pnlHPInput.TabIndex = 1;
            // 
            // btnAddHP
            // 
            this.btnAddHP.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(61)))), ((int)(((byte)(115)))));
            this.btnAddHP.FlatAppearance.BorderSize = 0;
            this.btnAddHP.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddHP.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAddHP.ForeColor = System.Drawing.Color.White;
            this.btnAddHP.Location = new System.Drawing.Point(400, 12);
            this.btnAddHP.Name = "btnAddHP";
            this.btnAddHP.Size = new System.Drawing.Size(160, 32);
            this.btnAddHP.TabIndex = 2;
            this.btnAddHP.Text = "➕  Add HP Rating";
            this.btnAddHP.UseVisualStyleBackColor = false;
            this.btnAddHP.Click += new System.EventHandler(this.btnAddHP_Click);
            // 
            // txtHPRating
            // 
            this.txtHPRating.Location = new System.Drawing.Point(145, 16);
            this.txtHPRating.Name = "txtHPRating";
            this.txtHPRating.Size = new System.Drawing.Size(235, 25);
            this.txtHPRating.TabIndex = 1;
            // 
            // lblHP
            // 
            this.lblHP.AutoSize = true;
            this.lblHP.Location = new System.Drawing.Point(15, 19);
            this.lblHP.Name = "lblHP";
            this.lblHP.Size = new System.Drawing.Size(98, 17);
            this.lblHP.TabIndex = 0;
            this.lblHP.Text = "New HP Rating:";
            // 
            // tabSuppliers
            // 
            this.tabSuppliers.Controls.Add(this.dgvSuppliers);
            this.tabSuppliers.Controls.Add(this.pnlSupplierInput);
            this.tabSuppliers.Location = new System.Drawing.Point(4, 26);
            this.tabSuppliers.Name = "tabSuppliers";
            this.tabSuppliers.Padding = new System.Windows.Forms.Padding(15);
            this.tabSuppliers.Size = new System.Drawing.Size(992, 495);
            this.tabSuppliers.TabIndex = 3;
            this.tabSuppliers.Text = "🏢 Suppliers";
            this.tabSuppliers.UseVisualStyleBackColor = true;
            // 
            // dgvSuppliers
            // 
            this.dgvSuppliers.AllowUserToAddRows = false;
            this.dgvSuppliers.AllowUserToDeleteRows = false;
            this.dgvSuppliers.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvSuppliers.BackgroundColor = System.Drawing.Color.White;
            this.dgvSuppliers.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvSuppliers.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvSuppliers.Location = new System.Drawing.Point(15, 140);
            this.dgvSuppliers.Name = "dgvSuppliers";
            this.dgvSuppliers.ReadOnly = true;
            this.dgvSuppliers.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvSuppliers.Size = new System.Drawing.Size(962, 340);
            this.dgvSuppliers.TabIndex = 1;
            // 
            // pnlSupplierInput
            // 
            this.pnlSupplierInput.Controls.Add(this.txtSupAddress);
            this.pnlSupplierInput.Controls.Add(this.lblSupAddress);
            this.pnlSupplierInput.Controls.Add(this.btnAddSupplier);
            this.pnlSupplierInput.Controls.Add(this.txtSupContact);
            this.pnlSupplierInput.Controls.Add(this.lblSupContact);
            this.pnlSupplierInput.Controls.Add(this.txtSupPerson);
            this.pnlSupplierInput.Controls.Add(this.lblSupPerson);
            this.pnlSupplierInput.Controls.Add(this.txtSupName);
            this.pnlSupplierInput.Controls.Add(this.lblSupName);
            this.pnlSupplierInput.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlSupplierInput.Location = new System.Drawing.Point(15, 15);
            this.pnlSupplierInput.Name = "pnlSupplierInput";
            this.pnlSupplierInput.Size = new System.Drawing.Size(962, 125);
            this.pnlSupplierInput.TabIndex = 0;
            // 
            // txtSupAddress
            // 
            this.txtSupAddress.Location = new System.Drawing.Point(145, 82);
            this.txtSupAddress.Name = "txtSupAddress";
            this.txtSupAddress.Size = new System.Drawing.Size(605, 25);
            this.txtSupAddress.TabIndex = 7;
            // 
            // lblSupAddress
            // 
            this.lblSupAddress.AutoSize = true;
            this.lblSupAddress.Location = new System.Drawing.Point(15, 85);
            this.lblSupAddress.Name = "lblSupAddress";
            this.lblSupAddress.Size = new System.Drawing.Size(59, 17);
            this.lblSupAddress.TabIndex = 6;
            this.lblSupAddress.Text = "Address:";
            // 
            // btnAddSupplier
            // 
            this.btnAddSupplier.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(61)))), ((int)(((byte)(115)))));
            this.btnAddSupplier.FlatAppearance.BorderSize = 0;
            this.btnAddSupplier.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddSupplier.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAddSupplier.ForeColor = System.Drawing.Color.White;
            this.btnAddSupplier.Location = new System.Drawing.Point(775, 78);
            this.btnAddSupplier.Name = "btnAddSupplier";
            this.btnAddSupplier.Size = new System.Drawing.Size(170, 34);
            this.btnAddSupplier.TabIndex = 8;
            this.btnAddSupplier.Text = "➕  Add Supplier";
            this.btnAddSupplier.UseVisualStyleBackColor = false;
            this.btnAddSupplier.Click += new System.EventHandler(this.btnAddSupplier_Click);
            // 
            // txtSupContact
            // 
            this.txtSupContact.Location = new System.Drawing.Point(560, 46);
            this.txtSupContact.Name = "txtSupContact";
            this.txtSupContact.Size = new System.Drawing.Size(190, 25);
            this.txtSupContact.TabIndex = 5;
            // 
            // lblSupContact
            // 
            this.lblSupContact.AutoSize = true;
            this.lblSupContact.Location = new System.Drawing.Point(450, 49);
            this.lblSupContact.Name = "lblSupContact";
            this.lblSupContact.Size = new System.Drawing.Size(80, 17);
            this.lblSupContact.TabIndex = 4;
            this.lblSupContact.Text = "Contact No.:";
            // 
            // txtSupPerson
            // 
            this.txtSupPerson.Location = new System.Drawing.Point(145, 46);
            this.txtSupPerson.Name = "txtSupPerson";
            this.txtSupPerson.Size = new System.Drawing.Size(270, 25);
            this.txtSupPerson.TabIndex = 3;
            // 
            // lblSupPerson
            // 
            this.lblSupPerson.AutoSize = true;
            this.lblSupPerson.Location = new System.Drawing.Point(15, 49);
            this.lblSupPerson.Name = "lblSupPerson";
            this.lblSupPerson.Size = new System.Drawing.Size(99, 17);
            this.lblSupPerson.TabIndex = 2;
            this.lblSupPerson.Text = "Contact Person:";
            // 
            // txtSupName
            // 
            this.txtSupName.Location = new System.Drawing.Point(145, 10);
            this.txtSupName.Name = "txtSupName";
            this.txtSupName.Size = new System.Drawing.Size(605, 25);
            this.txtSupName.TabIndex = 1;
            // 
            // lblSupName
            // 
            this.lblSupName.AutoSize = true;
            this.lblSupName.Location = new System.Drawing.Point(15, 13);
            this.lblSupName.Name = "lblSupName";
            this.lblSupName.Size = new System.Drawing.Size(118, 17);
            this.lblSupName.TabIndex = 0;
            this.lblSupName.Text = "Supplier Company:";
            // 
            // tabCatalog
            // 
            this.tabCatalog.Controls.Add(this.dgvCatalog);
            this.tabCatalog.Controls.Add(this.pnlCatalogInput);
            this.tabCatalog.Location = new System.Drawing.Point(4, 26);
            this.tabCatalog.Name = "tabCatalog";
            this.tabCatalog.Padding = new System.Windows.Forms.Padding(15);
            this.tabCatalog.Size = new System.Drawing.Size(992, 495);
            this.tabCatalog.TabIndex = 4;
            this.tabCatalog.Text = "📦 Supplier Models";
            this.tabCatalog.UseVisualStyleBackColor = true;
            // 
            // dgvCatalog
            // 
            this.dgvCatalog.AllowUserToAddRows = false;
            this.dgvCatalog.AllowUserToDeleteRows = false;
            this.dgvCatalog.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvCatalog.BackgroundColor = System.Drawing.Color.White;
            this.dgvCatalog.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvCatalog.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvCatalog.Location = new System.Drawing.Point(15, 150);
            this.dgvCatalog.Name = "dgvCatalog";
            this.dgvCatalog.ReadOnly = true;
            this.dgvCatalog.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvCatalog.Size = new System.Drawing.Size(962, 330);
            this.dgvCatalog.TabIndex = 1;
            this.dgvCatalog.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvCatalog_CellClick);
            // 
            // pnlCatalogInput
            // 
            this.pnlCatalogInput.Controls.Add(this.btnClearCatalog);
            this.pnlCatalogInput.Controls.Add(this.btnUpdateCatalogItem);
            this.pnlCatalogInput.Controls.Add(this.btnAddCatalogItem);
            this.pnlCatalogInput.Controls.Add(this.nudCatCost);
            this.pnlCatalogInput.Controls.Add(this.lblCatCost);
            this.pnlCatalogInput.Controls.Add(this.cmbCatInverter);
            this.pnlCatalogInput.Controls.Add(this.lblCatInverter);
            this.pnlCatalogInput.Controls.Add(this.cmbCatHP);
            this.pnlCatalogInput.Controls.Add(this.lblCatHP);
            this.pnlCatalogInput.Controls.Add(this.cmbCatType);
            this.pnlCatalogInput.Controls.Add(this.lblCatType);
            this.pnlCatalogInput.Controls.Add(this.txtCatModel);
            this.pnlCatalogInput.Controls.Add(this.lblCatModel);
            this.pnlCatalogInput.Controls.Add(this.cmbCatBrand);
            this.pnlCatalogInput.Controls.Add(this.lblCatBrand);
            this.pnlCatalogInput.Controls.Add(this.cmbCatSupplier);
            this.pnlCatalogInput.Controls.Add(this.lblCatSupplier);
            this.pnlCatalogInput.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlCatalogInput.Location = new System.Drawing.Point(15, 15);
            this.pnlCatalogInput.Name = "pnlCatalogInput";
            this.pnlCatalogInput.Size = new System.Drawing.Size(962, 135);
            this.pnlCatalogInput.TabIndex = 0;
            // 
            // btnClearCatalog
            // 
            this.btnClearCatalog.Location = new System.Drawing.Point(845, 85);
            this.btnClearCatalog.Name = "btnClearCatalog";
            this.btnClearCatalog.Size = new System.Drawing.Size(105, 34);
            this.btnClearCatalog.TabIndex = 16;
            this.btnClearCatalog.Text = "Clear";
            this.btnClearCatalog.UseVisualStyleBackColor = true;
            this.btnClearCatalog.Click += new System.EventHandler(this.btnClearCatalog_Click);
            // 
            // btnUpdateCatalogItem
            // 
            this.btnUpdateCatalogItem.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(21)))), ((int)(((byte)(128)))), ((int)(((byte)(61)))));
            this.btnUpdateCatalogItem.FlatAppearance.BorderSize = 0;
            this.btnUpdateCatalogItem.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnUpdateCatalogItem.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnUpdateCatalogItem.ForeColor = System.Drawing.Color.White;
            this.btnUpdateCatalogItem.Location = new System.Drawing.Point(690, 85);
            this.btnUpdateCatalogItem.Name = "btnUpdateCatalogItem";
            this.btnUpdateCatalogItem.Size = new System.Drawing.Size(145, 34);
            this.btnUpdateCatalogItem.TabIndex = 15;
            this.btnUpdateCatalogItem.Text = "💾  Update Model";
            this.btnUpdateCatalogItem.UseVisualStyleBackColor = false;
            this.btnUpdateCatalogItem.Click += new System.EventHandler(this.btnUpdateCatalogItem_Click);
            // 
            // btnAddCatalogItem
            // 
            this.btnAddCatalogItem.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(61)))), ((int)(((byte)(115)))));
            this.btnAddCatalogItem.FlatAppearance.BorderSize = 0;
            this.btnAddCatalogItem.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddCatalogItem.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAddCatalogItem.ForeColor = System.Drawing.Color.White;
            this.btnAddCatalogItem.Location = new System.Drawing.Point(535, 85);
            this.btnAddCatalogItem.Name = "btnAddCatalogItem";
            this.btnAddCatalogItem.Size = new System.Drawing.Size(145, 34);
            this.btnAddCatalogItem.TabIndex = 14;
            this.btnAddCatalogItem.Text = "➕  Add Model";
            this.btnAddCatalogItem.UseVisualStyleBackColor = false;
            this.btnAddCatalogItem.Click += new System.EventHandler(this.btnAddCatalogItem_Click);
            // 
            // nudCatCost
            // 
            this.nudCatCost.DecimalPlaces = 2;
            this.nudCatCost.Location = new System.Drawing.Point(790, 46);
            this.nudCatCost.Maximum = new decimal(new int[] {
            500000,
            0,
            0,
            0});
            this.nudCatCost.Name = "nudCatCost";
            this.nudCatCost.Size = new System.Drawing.Size(160, 25);
            this.nudCatCost.TabIndex = 13;
            this.nudCatCost.ThousandsSeparator = true;
            // 
            // lblCatCost
            // 
            this.lblCatCost.AutoSize = true;
            this.lblCatCost.Location = new System.Drawing.Point(720, 49);
            this.lblCatCost.Name = "lblCatCost";
            this.lblCatCost.Size = new System.Drawing.Size(64, 17);
            this.lblCatCost.TabIndex = 12;
            this.lblCatCost.Text = "Cost (₱):";
            // 
            // cmbCatInverter
            // 
            this.cmbCatInverter.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbCatInverter.FormattingEnabled = true;
            this.cmbCatInverter.Items.AddRange(new object[] {
            "Inverter",
            "Non-Inverter"});
            this.cmbCatInverter.Location = new System.Drawing.Point(560, 46);
            this.cmbCatInverter.Name = "cmbCatInverter";
            this.cmbCatInverter.Size = new System.Drawing.Size(145, 25);
            this.cmbCatInverter.TabIndex = 11;
            // 
            // lblCatInverter
            // 
            this.lblCatInverter.AutoSize = true;
            this.lblCatInverter.Location = new System.Drawing.Point(490, 49);
            this.lblCatInverter.Name = "lblCatInverter";
            this.lblCatInverter.Size = new System.Drawing.Size(60, 17);
            this.lblCatInverter.TabIndex = 10;
            this.lblCatInverter.Text = "Inverter:";
            // 
            // cmbCatHP
            // 
            this.cmbCatHP.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbCatHP.FormattingEnabled = true;
            this.cmbCatHP.Location = new System.Drawing.Point(340, 46);
            this.cmbCatHP.Name = "cmbCatHP";
            this.cmbCatHP.Size = new System.Drawing.Size(135, 25);
            this.cmbCatHP.TabIndex = 9;
            // 
            // lblCatHP
            // 
            this.lblCatHP.AutoSize = true;
            this.lblCatHP.Location = new System.Drawing.Point(300, 49);
            this.lblCatHP.Name = "lblCatHP";
            this.lblCatHP.Size = new System.Drawing.Size(31, 17);
            this.lblCatHP.TabIndex = 8;
            this.lblCatHP.Text = "HP:";
            // 
            // cmbCatType
            // 
            this.cmbCatType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbCatType.FormattingEnabled = true;
            this.cmbCatType.Location = new System.Drawing.Point(100, 46);
            this.cmbCatType.Name = "cmbCatType";
            this.cmbCatType.Size = new System.Drawing.Size(185, 25);
            this.cmbCatType.TabIndex = 7;
            // 
            // lblCatType
            // 
            this.lblCatType.AutoSize = true;
            this.lblCatType.Location = new System.Drawing.Point(15, 49);
            this.lblCatType.Name = "lblCatType";
            this.lblCatType.Size = new System.Drawing.Size(72, 17);
            this.lblCatType.TabIndex = 6;
            this.lblCatType.Text = "Unit Type:";
            // 
            // txtCatModel
            // 
            this.txtCatModel.Location = new System.Drawing.Point(735, 10);
            this.txtCatModel.Name = "txtCatModel";
            this.txtCatModel.Size = new System.Drawing.Size(215, 25);
            this.txtCatModel.TabIndex = 5;
            // 
            // lblCatModel
            // 
            this.lblCatModel.AutoSize = true;
            this.lblCatModel.Location = new System.Drawing.Point(675, 13);
            this.lblCatModel.Name = "lblCatModel";
            this.lblCatModel.Size = new System.Drawing.Size(52, 17);
            this.lblCatModel.TabIndex = 4;
            this.lblCatModel.Text = "Model:";
            // 
            // cmbCatBrand
            // 
            this.cmbCatBrand.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbCatBrand.FormattingEnabled = true;
            this.cmbCatBrand.Location = new System.Drawing.Point(460, 10);
            this.cmbCatBrand.Name = "cmbCatBrand";
            this.cmbCatBrand.Size = new System.Drawing.Size(200, 25);
            this.cmbCatBrand.TabIndex = 3;
            // 
            // lblCatBrand
            // 
            this.lblCatBrand.AutoSize = true;
            this.lblCatBrand.Location = new System.Drawing.Point(400, 13);
            this.lblCatBrand.Name = "lblCatBrand";
            this.lblCatBrand.Size = new System.Drawing.Size(49, 17);
            this.lblCatBrand.TabIndex = 2;
            this.lblCatBrand.Text = "Brand:";
            // 
            // cmbCatSupplier
            // 
            this.cmbCatSupplier.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbCatSupplier.FormattingEnabled = true;
            this.cmbCatSupplier.Location = new System.Drawing.Point(100, 10);
            this.cmbCatSupplier.Name = "cmbCatSupplier";
            this.cmbCatSupplier.Size = new System.Drawing.Size(285, 25);
            this.cmbCatSupplier.TabIndex = 1;
            this.cmbCatSupplier.SelectedIndexChanged += new System.EventHandler(this.cmbCatSupplier_SelectedIndexChanged);
            // 
            // lblCatSupplier
            // 
            this.lblCatSupplier.AutoSize = true;
            this.lblCatSupplier.Location = new System.Drawing.Point(15, 13);
            this.lblCatSupplier.Name = "lblCatSupplier";
            this.lblCatSupplier.Size = new System.Drawing.Size(64, 17);
            this.lblCatSupplier.TabIndex = 0;
            this.lblCatSupplier.Text = "Supplier:";
            // 
            // tabPayMethods
            // 
            this.tabPayMethods.Controls.Add(this.dgvPayMethods);
            this.tabPayMethods.Controls.Add(this.pnlPayMethodInput);
            this.tabPayMethods.Location = new System.Drawing.Point(4, 26);
            this.tabPayMethods.Name = "tabPayMethods";
            this.tabPayMethods.Padding = new System.Windows.Forms.Padding(15);
            this.tabPayMethods.Size = new System.Drawing.Size(992, 495);
            this.tabPayMethods.TabIndex = 5;
            this.tabPayMethods.Text = "Payment Methods";
            this.tabPayMethods.UseVisualStyleBackColor = true;
            // 
            // dgvPayMethods
            // 
            this.dgvPayMethods.AllowUserToAddRows = false;
            this.dgvPayMethods.AllowUserToDeleteRows = false;
            this.dgvPayMethods.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvPayMethods.BackgroundColor = System.Drawing.Color.White;
            this.dgvPayMethods.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvPayMethods.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvPayMethods.Location = new System.Drawing.Point(15, 75);
            this.dgvPayMethods.Name = "dgvPayMethods";
            this.dgvPayMethods.ReadOnly = true;
            this.dgvPayMethods.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvPayMethods.Size = new System.Drawing.Size(962, 405);
            this.dgvPayMethods.TabIndex = 1;
            // 
            // pnlPayMethodInput
            // 
            this.pnlPayMethodInput.Controls.Add(this.btnAddPayMethod);
            this.pnlPayMethodInput.Controls.Add(this.txtPayMethodName);
            this.pnlPayMethodInput.Controls.Add(this.lblPayMethodName);
            this.pnlPayMethodInput.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlPayMethodInput.Location = new System.Drawing.Point(15, 15);
            this.pnlPayMethodInput.Name = "pnlPayMethodInput";
            this.pnlPayMethodInput.Size = new System.Drawing.Size(962, 60);
            this.pnlPayMethodInput.TabIndex = 0;
            // 
            // btnAddPayMethod
            // 
            this.btnAddPayMethod.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(61)))), ((int)(((byte)(115)))));
            this.btnAddPayMethod.FlatAppearance.BorderSize = 0;
            this.btnAddPayMethod.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddPayMethod.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAddPayMethod.ForeColor = System.Drawing.Color.White;
            this.btnAddPayMethod.Location = new System.Drawing.Point(400, 12);
            this.btnAddPayMethod.Name = "btnAddPayMethod";
            this.btnAddPayMethod.Size = new System.Drawing.Size(200, 32);
            this.btnAddPayMethod.TabIndex = 2;
            this.btnAddPayMethod.Text = "Add Payment Method";
            this.btnAddPayMethod.UseVisualStyleBackColor = false;
            this.btnAddPayMethod.Click += new System.EventHandler(this.btnAddPayMethod_Click);
            // 
            // txtPayMethodName
            // 
            this.txtPayMethodName.Location = new System.Drawing.Point(145, 16);
            this.txtPayMethodName.Name = "txtPayMethodName";
            this.txtPayMethodName.Size = new System.Drawing.Size(235, 25);
            this.txtPayMethodName.TabIndex = 1;
            // 
            // lblPayMethodName
            // 
            this.lblPayMethodName.AutoSize = true;
            this.lblPayMethodName.Location = new System.Drawing.Point(15, 19);
            this.lblPayMethodName.Name = "lblPayMethodName";
            this.lblPayMethodName.Size = new System.Drawing.Size(96, 17);
            this.lblPayMethodName.TabIndex = 0;
            this.lblPayMethodName.Text = "Method Name:";
            // 
            // FormMasterData
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(244)))), ((int)(((byte)(250)))));
            this.ClientSize = new System.Drawing.Size(1000, 600);
            this.Controls.Add(this.tabMaster);
            this.Controls.Add(this.pnlTop);
            this.Name = "FormMasterData";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "File Management & Master Data";
            this.Load += new System.EventHandler(this.FormMasterData_Load);
            this.tabMaster.ResumeLayout(false);
            this.tabBrands.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvBrands)).EndInit();
            this.pnlBrandInput.ResumeLayout(false);
            this.pnlBrandInput.PerformLayout();
            this.tabTypes.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvTypes)).EndInit();
            this.pnlTypeInput.ResumeLayout(false);
            this.pnlTypeInput.PerformLayout();
            this.tabHP.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvHP)).EndInit();
            this.pnlHPInput.ResumeLayout(false);
            this.pnlHPInput.PerformLayout();
            this.tabSuppliers.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvSuppliers)).EndInit();
            this.pnlSupplierInput.ResumeLayout(false);
            this.pnlSupplierInput.PerformLayout();
            this.tabCatalog.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvCatalog)).EndInit();
            this.pnlCatalogInput.ResumeLayout(false);
            this.pnlCatalogInput.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudCatCost)).EndInit();
            this.tabPayMethods.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvPayMethods)).EndInit();
            this.pnlPayMethodInput.ResumeLayout(false);
            this.pnlPayMethodInput.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlTop;
        private System.Windows.Forms.TabControl tabMaster;
        private System.Windows.Forms.TabPage tabBrands;
        private System.Windows.Forms.DataGridView dgvBrands;
        private System.Windows.Forms.Panel pnlBrandInput;
        private System.Windows.Forms.Button btnAddBrand;
        private System.Windows.Forms.Button btnUnlinkBrand;
        private System.Windows.Forms.ComboBox cmbBrandName;
        private System.Windows.Forms.Label lblBrandName;
        private System.Windows.Forms.ComboBox cmbBrandSupplier;
        private System.Windows.Forms.Label lblBrandSupplier;
        private System.Windows.Forms.TabPage tabTypes;
        private System.Windows.Forms.DataGridView dgvTypes;
        private System.Windows.Forms.Panel pnlTypeInput;
        private System.Windows.Forms.Button btnAddType;
        private System.Windows.Forms.TextBox txtTypeName;
        private System.Windows.Forms.Label lblTypeName;
        private System.Windows.Forms.TabPage tabHP;
        private System.Windows.Forms.DataGridView dgvHP;
        private System.Windows.Forms.Panel pnlHPInput;
        private System.Windows.Forms.Button btnAddHP;
        private System.Windows.Forms.TextBox txtHPRating;
        private System.Windows.Forms.Label lblHP;
        private System.Windows.Forms.TabPage tabSuppliers;
        private System.Windows.Forms.DataGridView dgvSuppliers;
        private System.Windows.Forms.Panel pnlSupplierInput;
        private System.Windows.Forms.Button btnAddSupplier;
        private System.Windows.Forms.TextBox txtSupContact;
        private System.Windows.Forms.Label lblSupContact;
        private System.Windows.Forms.TextBox txtSupPerson;
        private System.Windows.Forms.Label lblSupPerson;
        private System.Windows.Forms.TextBox txtSupName;
        private System.Windows.Forms.Label lblSupName;
        private System.Windows.Forms.TextBox txtSupAddress;
        private System.Windows.Forms.Label lblSupAddress;
        private System.Windows.Forms.TabPage tabCatalog;
        private System.Windows.Forms.DataGridView dgvCatalog;
        private System.Windows.Forms.Panel pnlCatalogInput;
        private System.Windows.Forms.Button btnClearCatalog;
        private System.Windows.Forms.Button btnUpdateCatalogItem;
        private System.Windows.Forms.Button btnAddCatalogItem;
        private System.Windows.Forms.NumericUpDown nudCatCost;
        private System.Windows.Forms.Label lblCatCost;
        private System.Windows.Forms.ComboBox cmbCatInverter;
        private System.Windows.Forms.Label lblCatInverter;
        private System.Windows.Forms.ComboBox cmbCatHP;
        private System.Windows.Forms.Label lblCatHP;
        private System.Windows.Forms.ComboBox cmbCatType;
        private System.Windows.Forms.Label lblCatType;
        private System.Windows.Forms.TextBox txtCatModel;
        private System.Windows.Forms.Label lblCatModel;
        private System.Windows.Forms.ComboBox cmbCatBrand;
        private System.Windows.Forms.Label lblCatBrand;
        private System.Windows.Forms.ComboBox cmbCatSupplier;
        private System.Windows.Forms.Label lblCatSupplier;
        private System.Windows.Forms.TabPage tabPayMethods;
        private System.Windows.Forms.DataGridView dgvPayMethods;
        private System.Windows.Forms.Panel pnlPayMethodInput;
        private System.Windows.Forms.Button btnAddPayMethod;
        private System.Windows.Forms.TextBox txtPayMethodName;
        private System.Windows.Forms.Label lblPayMethodName;
    }
}
