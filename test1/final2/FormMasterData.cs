using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace test1
{
    public partial class FormMasterData : Form
    {
        // cian pc private string connectionString = @"Server=.\SQLEXPRESS;Database=RAC_DB;Integrated Security=True;TrustServerCertificate=True;";
        public static string connectionString = @"Server=localhost\SQLEXPRESS01;Database=RAC_DB;Integrated Security=True;TrustServerCertificate=True;";

        private int selectedSupplierBrandId = 0;
        private int selectedCatalogId = 0;

        public FormMasterData()
        {
            InitializeComponent();
        }

        private void FormMasterData_Load(object sender, EventArgs e)
        {
            LoadSuppliers();
            LoadBrandSuppliersDropdown();
            LoadBrandNamesDropdown();
            LoadBrands();
            LoadUnitTypes();
            LoadHorsepowers();
            LoadCatalogSuppliersDropdown();
            LoadCatalogUnitTypesDropdown();
            LoadCatalogHPDropdown();
            if (cmbCatInverter.Items.Count > 0) cmbCatInverter.SelectedIndex = 0;
            LoadSupplierCatalog();
            EnsurePaymentMethodsTable();
            LoadPaymentMethods();
        }

        private void LoadBrandNamesDropdown()
        {
            try
            {
                using (SqlConnection conn = DatabaseHelper.GetConnection())
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand("SELECT BrandName FROM Brands ORDER BY BrandName", conn))
                    using (SqlDataReader r = cmd.ExecuteReader())
                    {
                        cmbBrandName.Items.Clear();
                        while (r.Read())
                        {
                            cmbBrandName.Items.Add(r["BrandName"].ToString());
                        }
                    }
                    cmbBrandName.Text = "";
                }
            }
            catch { }
        }

        private void LoadBrandSuppliersDropdown()
        {
            try
            {
                using (SqlConnection conn = DatabaseHelper.GetConnection())
                {
                    conn.Open();
                    SqlDataAdapter da = new SqlDataAdapter("SELECT SupplierID, SupplierName FROM Suppliers ORDER BY SupplierName", conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    cmbBrandSupplier.DisplayMember = "SupplierName";
                    cmbBrandSupplier.ValueMember = "SupplierID";
                    cmbBrandSupplier.DataSource = dt;
                    if (dt.Rows.Count > 0) cmbBrandSupplier.SelectedIndex = 0;
                }
            }
            catch { }
        }

        // ===================== BRANDS TAB =====================
        public void LoadBrands()
        {
            try
            {
                using (SqlConnection conn = DatabaseHelper.GetConnection())
                {
                    conn.Open();
                    string query = @"SELECT sb.SupplierBrandID,
                                            ISNULL(s.SupplierName, '(Unassigned)') AS SupplierName,
                                            b.BrandID,
                                            b.BrandName,
                                            sb.SupplierID,
                                            b.IsActive
                                     FROM Brands b
                                     LEFT JOIN SupplierBrands sb ON b.BrandID = sb.BrandID
                                     LEFT JOIN Suppliers s ON sb.SupplierID = s.SupplierID
                                     ORDER BY b.BrandName, s.SupplierName";
                    SqlDataAdapter da = new SqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dgvBrands.DataSource = dt;
                    if (dgvBrands.Columns.Contains("SupplierBrandID"))
                        dgvBrands.Columns["SupplierBrandID"].Visible = false;
                    if (dgvBrands.Columns.Contains("SupplierID"))
                        dgvBrands.Columns["SupplierID"].Visible = false;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading brands: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvBrands_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || dgvBrands.CurrentRow == null) return;
            try
            {
                DataRow row = ((DataRowView)dgvBrands.CurrentRow.DataBoundItem).Row;
                selectedSupplierBrandId = row["SupplierBrandID"] == DBNull.Value ? 0 : Convert.ToInt32(row["SupplierBrandID"]);
                cmbBrandName.Text = row["BrandName"]?.ToString() ?? "";
                if (row["SupplierID"] != DBNull.Value)
                    cmbBrandSupplier.SelectedValue = Convert.ToInt32(row["SupplierID"]);
            }
            catch { }
        }

        /// <summary>
        /// Ensures the brand exists in Brands and is linked to supplierId in SupplierBrands.
        /// Returns true if a new SupplierBrands link was created, false if already linked.
        /// </summary>
        private bool EnsureBrandLinkedToSupplier(SqlConnection conn, SqlTransaction trans, int supplierId, string brandName)
        {
            int brandId;
            using (SqlCommand cmdFind = new SqlCommand("SELECT TOP 1 BrandID FROM Brands WHERE LOWER(BrandName) = LOWER(@Name)", conn, trans))
            {
                cmdFind.Parameters.AddWithValue("@Name", brandName);
                object existingId = cmdFind.ExecuteScalar();
                if (existingId != null && existingId != DBNull.Value)
                {
                    brandId = Convert.ToInt32(existingId);
                }
                else
                {
                    using (SqlCommand cmdIns = new SqlCommand("INSERT INTO Brands (BrandName, IsActive) OUTPUT INSERTED.BrandID VALUES (@Name, 1)", conn, trans))
                    {
                        cmdIns.Parameters.AddWithValue("@Name", brandName);
                        brandId = (int)cmdIns.ExecuteScalar();
                    }
                }
            }

            using (SqlCommand cmdCheck = new SqlCommand("SELECT COUNT(*) FROM SupplierBrands WHERE SupplierID = @SupplierID AND BrandID = @BrandID", conn, trans))
            {
                cmdCheck.Parameters.AddWithValue("@SupplierID", supplierId);
                cmdCheck.Parameters.AddWithValue("@BrandID", brandId);
                if ((int)cmdCheck.ExecuteScalar() > 0)
                    return false;
            }

            using (SqlCommand cmdLink = new SqlCommand("INSERT INTO SupplierBrands (SupplierID, BrandID) VALUES (@SupplierID, @BrandID)", conn, trans))
            {
                cmdLink.Parameters.AddWithValue("@SupplierID", supplierId);
                cmdLink.Parameters.AddWithValue("@BrandID", brandId);
                cmdLink.ExecuteNonQuery();
            }

            return true;
        }

        private void btnAddBrand_Click(object sender, EventArgs e)
        {
            string brandName = cmbBrandName.Text.Trim();
            if (cmbBrandSupplier.SelectedValue == null || !int.TryParse(cmbBrandSupplier.SelectedValue.ToString(), out int supplierId))
            {
                MessageBox.Show("Please select a Supplier first!", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (string.IsNullOrWhiteSpace(brandName))
            {
                MessageBox.Show("Please select or type a Brand Name!", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                bool linkedNow;
                using (SqlConnection conn = DatabaseHelper.GetConnection())
                {
                    conn.Open();
                    using (SqlTransaction trans = conn.BeginTransaction())
                    {
                        try
                        {
                            linkedNow = EnsureBrandLinkedToSupplier(conn, trans, supplierId, brandName);
                            trans.Commit();
                        }
                        catch
                        {
                            trans.Rollback();
                            throw;
                        }
                    }
                }

                if (!linkedNow)
                {
                    MessageBox.Show($"Brand '{brandName}' is already linked to '{cmbBrandSupplier.Text}'.", "Already Linked", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                selectedSupplierBrandId = 0;
                LoadBrandNamesDropdown();
                LoadBrands();
                RefreshCatalogBrandsForCurrentSupplier();
                MessageBox.Show($"Brand '{brandName}' linked to '{cmbBrandSupplier.Text}'!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Database error adding/linking brand: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnUnlinkBrand_Click(object sender, EventArgs e)
        {
            if (selectedSupplierBrandId <= 0)
            {
                MessageBox.Show("Please click a supplier-brand link row in the table first to unlink it.", "Select Link", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult confirm = MessageBox.Show(
                "Remove this supplier-to-brand link?\n\n(The brand itself and existing Inventory/PO records will NOT be deleted.)",
                "Confirm Unlink", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirm != DialogResult.Yes) return;

            try
            {
                using (SqlConnection conn = DatabaseHelper.GetConnection())
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand("DELETE FROM SupplierBrands WHERE SupplierBrandID = @ID", conn))
                    {
                        cmd.Parameters.AddWithValue("@ID", selectedSupplierBrandId);
                        cmd.ExecuteNonQuery();
                    }
                }
                selectedSupplierBrandId = 0;
                cmbBrandName.Text = "";
                LoadBrands();
                RefreshCatalogBrandsForCurrentSupplier();
                MessageBox.Show("Supplier-brand link removed.", "Unlinked", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to unlink brand: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ===================== UNIT TYPES TAB =====================
        public void LoadUnitTypes()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    SqlDataAdapter da = new SqlDataAdapter("SELECT TypeID, TypeName FROM UnitTypes ORDER BY TypeName", conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dgvTypes.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading unit types: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnAddType_Click(object sender, EventArgs e)
        {
            string typeName = txtTypeName.Text.Trim();
            if (string.IsNullOrWhiteSpace(typeName))
            {
                MessageBox.Show("Please type a Unit Type name!", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = "INSERT INTO UnitTypes (TypeName) VALUES (@Name)";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@Name", typeName);
                        cmd.ExecuteNonQuery();
                    }
                }
                txtTypeName.Clear();
                LoadUnitTypes();
                LoadCatalogUnitTypesDropdown();
                MessageBox.Show($"Unit Type '{typeName}' added successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Unit Type already exists or database error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ===================== HORSEPOWER TAB =====================
        public void LoadHorsepowers()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    SqlDataAdapter da = new SqlDataAdapter("SELECT HPID, HPRating FROM HorsepowerOptions ORDER BY HPID", conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dgvHP.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading HP options: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnAddHP_Click(object sender, EventArgs e)
        {
            string hpRating = txtHPRating.Text.Trim();
            if (string.IsNullOrWhiteSpace(hpRating))
            {
                MessageBox.Show("Please type an HP rating (e.g. '3.5 HP')!", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = "INSERT INTO HorsepowerOptions (HPRating) VALUES (@Rating)";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@Rating", hpRating);
                        cmd.ExecuteNonQuery();
                    }
                }
                txtHPRating.Clear();
                LoadHorsepowers();
                LoadCatalogHPDropdown();
                MessageBox.Show($"HP Rating '{hpRating}' added successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("HP Rating already exists or database error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ===================== SUPPLIERS TAB =====================
        public void LoadSuppliers()
        {
            try
            {
                using (SqlConnection conn = DatabaseHelper.GetConnection())
                {
                    conn.Open();
                    SqlDataAdapter da = new SqlDataAdapter("SELECT SupplierID, SupplierName, ContactPerson, ContactNumber, Address, CreatedAt FROM Suppliers ORDER BY SupplierName", conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dgvSuppliers.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading suppliers: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnAddSupplier_Click(object sender, EventArgs e)
        {
            string supName = txtSupName.Text.Trim();
            string supPerson = txtSupPerson.Text.Trim();
            string supContact = txtSupContact.Text.Trim();
            string supAddress = txtSupAddress.Text.Trim();

            if (string.IsNullOrWhiteSpace(supName) || string.IsNullOrWhiteSpace(supContact) || string.IsNullOrWhiteSpace(supAddress))
            {
                MessageBox.Show("Please enter Supplier Company Name, Contact No., and Address!", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (SqlConnection conn = DatabaseHelper.GetConnection())
                {
                    conn.Open();
                    string query = "INSERT INTO Suppliers (SupplierName, ContactPerson, ContactNumber, Address) VALUES (@Name, @Person, @Contact, @Address)";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@Name", supName);
                        cmd.Parameters.AddWithValue("@Person", string.IsNullOrWhiteSpace(supPerson) ? (object)DBNull.Value : supPerson);
                        cmd.Parameters.AddWithValue("@Contact", supContact);
                        cmd.Parameters.AddWithValue("@Address", supAddress);
                        cmd.ExecuteNonQuery();
                    }
                }
                txtSupName.Clear();
                txtSupPerson.Clear();
                txtSupContact.Clear();
                txtSupAddress.Clear();
                LoadSuppliers();
                LoadBrandSuppliersDropdown();
                LoadCatalogSuppliersDropdown();
                MessageBox.Show($"Supplier '{supName}' added successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to add supplier: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ===================== SUPPLIER MODELS / CATALOG TAB =====================
        private void LoadCatalogSuppliersDropdown()
        {
            try
            {
                using (SqlConnection conn = DatabaseHelper.GetConnection())
                {
                    conn.Open();
                    SqlDataAdapter da = new SqlDataAdapter("SELECT SupplierID, SupplierName FROM Suppliers ORDER BY SupplierName", conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    cmbCatSupplier.DisplayMember = "SupplierName";
                    cmbCatSupplier.ValueMember = "SupplierID";
                    cmbCatSupplier.DataSource = dt;
                    if (dt.Rows.Count > 0)
                    {
                        cmbCatSupplier.SelectedIndex = 0;
                        LoadCatalogBrandsDropdown(Convert.ToInt32(dt.Rows[0]["SupplierID"]));
                    }
                    else
                    {
                        cmbCatBrand.DataSource = null;
                    }
                }
            }
            catch { }
        }

        private void cmbCatSupplier_SelectedIndexChanged(object sender, EventArgs e)
        {
            RefreshCatalogBrandsForCurrentSupplier();
        }

        private void RefreshCatalogBrandsForCurrentSupplier()
        {
            if (cmbCatSupplier.SelectedItem is DataRowView drv && int.TryParse(drv["SupplierID"].ToString(), out int supplierId))
            {
                LoadCatalogBrandsDropdown(supplierId);
            }
        }

        private void LoadCatalogBrandsDropdown(int supplierId)
        {
            try
            {
                using (SqlConnection conn = DatabaseHelper.GetConnection())
                {
                    conn.Open();
                    string query = @"SELECT b.BrandName
                                     FROM SupplierBrands sb
                                     INNER JOIN Brands b ON sb.BrandID = b.BrandID
                                     WHERE sb.SupplierID = @SupplierID AND b.IsActive = 1
                                     ORDER BY b.BrandName";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@SupplierID", supplierId);
                        SqlDataAdapter da = new SqlDataAdapter(cmd);
                        DataTable dt = new DataTable();
                        da.Fill(dt);

                        cmbCatBrand.DisplayMember = "BrandName";
                        cmbCatBrand.ValueMember = "BrandName";
                        cmbCatBrand.DataSource = dt;
                        if (dt.Rows.Count > 0) cmbCatBrand.SelectedIndex = 0;
                    }
                }
            }
            catch { }
        }

        private void LoadCatalogUnitTypesDropdown()
        {
            try
            {
                using (SqlConnection conn = DatabaseHelper.GetConnection())
                {
                    conn.Open();
                    SqlDataAdapter da = new SqlDataAdapter("SELECT TypeName FROM UnitTypes ORDER BY TypeName", conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    cmbCatType.DisplayMember = "TypeName";
                    cmbCatType.ValueMember = "TypeName";
                    cmbCatType.DataSource = dt;
                    if (dt.Rows.Count > 0) cmbCatType.SelectedIndex = 0;
                }
            }
            catch { }
        }

        private void LoadCatalogHPDropdown()
        {
            try
            {
                using (SqlConnection conn = DatabaseHelper.GetConnection())
                {
                    conn.Open();
                    SqlDataAdapter da = new SqlDataAdapter("SELECT HPRating FROM HorsepowerOptions ORDER BY HPID", conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    cmbCatHP.DisplayMember = "HPRating";
                    cmbCatHP.ValueMember = "HPRating";
                    cmbCatHP.DataSource = dt;
                    if (dt.Rows.Count > 0) cmbCatHP.SelectedIndex = 0;
                }
            }
            catch { }
        }

        public void LoadSupplierCatalog()
        {
            try
            {
                using (SqlConnection conn = DatabaseHelper.GetConnection())
                {
                    conn.Open();
                    string query = @"SELECT cat.CatalogID, s.SupplierName, cat.SupplierID, cat.Brand, cat.ModelName,
                                            cat.UnitType, cat.Horsepower, cat.InverterStatus, cat.WholesaleCost, cat.UpdatedAt
                                     FROM SupplierCatalog cat
                                     INNER JOIN Suppliers s ON cat.SupplierID = s.SupplierID
                                     ORDER BY s.SupplierName, cat.Brand, cat.ModelName, cat.Horsepower";
                    SqlDataAdapter da = new SqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dgvCatalog.DataSource = dt;

                    if (dgvCatalog.Columns.Contains("SupplierID"))
                        dgvCatalog.Columns["SupplierID"].Visible = false;
                    if (dgvCatalog.Columns.Contains("WholesaleCost"))
                        dgvCatalog.Columns["WholesaleCost"].DefaultCellStyle.Format = "₱#,##0.00";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading supplier models: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvCatalog_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || dgvCatalog.CurrentRow == null) return;
            try
            {
                DataRow row = ((DataRowView)dgvCatalog.CurrentRow.DataBoundItem).Row;
                selectedCatalogId = Convert.ToInt32(row["CatalogID"]);
                cmbCatSupplier.SelectedValue = Convert.ToInt32(row["SupplierID"]);
                cmbCatBrand.Text = row["Brand"]?.ToString() ?? "";
                txtCatModel.Text = row["ModelName"]?.ToString() ?? "";
                cmbCatType.Text = row["UnitType"]?.ToString() ?? "";
                cmbCatHP.Text = row["Horsepower"]?.ToString() ?? "";
                cmbCatInverter.Text = row["InverterStatus"]?.ToString() ?? "Inverter";
                if (decimal.TryParse(row["WholesaleCost"]?.ToString(), out decimal cost))
                    nudCatCost.Value = Math.Min(nudCatCost.Maximum, Math.Max(nudCatCost.Minimum, cost));
            }
            catch { }
        }

        private void btnAddCatalogItem_Click(object sender, EventArgs e)
        {
            if (cmbCatSupplier.SelectedValue == null || !int.TryParse(cmbCatSupplier.SelectedValue.ToString(), out int supplierId))
            {
                MessageBox.Show("Please select a Supplier first!", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (string.IsNullOrWhiteSpace(cmbCatBrand.Text))
            {
                MessageBox.Show("This supplier has no assigned brand yet. Please add/assign a brand under the 'AC Brands' tab first!", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (string.IsNullOrWhiteSpace(txtCatModel.Text))
            {
                MessageBox.Show("Please enter the AC Model name!", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (nudCatCost.Value <= 0)
            {
                MessageBox.Show("Please enter a valid wholesale cost!", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (SqlConnection conn = DatabaseHelper.GetConnection())
                {
                    conn.Open();
                    string query = @"INSERT INTO SupplierCatalog
                                     (SupplierID, Brand, ModelName, UnitType, Horsepower, InverterStatus, WholesaleCost, AvailableStock, UpdatedAt)
                                     VALUES
                                     (@SupplierID, @Brand, @ModelName, @UnitType, @Horsepower, @InverterStatus, @WholesaleCost, 0, GETDATE())";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@SupplierID", supplierId);
                        cmd.Parameters.AddWithValue("@Brand", cmbCatBrand.Text.Trim());
                        cmd.Parameters.AddWithValue("@ModelName", txtCatModel.Text.Trim());
                        cmd.Parameters.AddWithValue("@UnitType", cmbCatType.Text.Trim());
                        cmd.Parameters.AddWithValue("@Horsepower", cmbCatHP.Text.Trim());
                        cmd.Parameters.AddWithValue("@InverterStatus", cmbCatInverter.Text.Trim());
                        cmd.Parameters.AddWithValue("@WholesaleCost", nudCatCost.Value);
                        cmd.ExecuteNonQuery();
                    }
                }
                btnClearCatalog_Click(sender, e);
                LoadSupplierCatalog();
                MessageBox.Show("Model added to supplier catalog! It is now available in Purchase Orders.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to add model: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnUpdateCatalogItem_Click(object sender, EventArgs e)
        {
            if (selectedCatalogId <= 0)
            {
                MessageBox.Show("Please click a model row from the table first to update it.", "Select Model", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (cmbCatSupplier.SelectedValue == null || !int.TryParse(cmbCatSupplier.SelectedValue.ToString(), out int supplierId))
            {
                MessageBox.Show("Please select a Supplier!", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (string.IsNullOrWhiteSpace(cmbCatBrand.Text) || string.IsNullOrWhiteSpace(txtCatModel.Text))
            {
                MessageBox.Show("Please select a Brand and enter a Model name!", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (SqlConnection conn = DatabaseHelper.GetConnection())
                {
                    conn.Open();
                    string query = @"UPDATE SupplierCatalog
                                     SET SupplierID = @SupplierID,
                                         Brand = @Brand,
                                         ModelName = @ModelName,
                                         UnitType = @UnitType,
                                         Horsepower = @Horsepower,
                                         InverterStatus = @InverterStatus,
                                         WholesaleCost = @WholesaleCost,
                                         UpdatedAt = GETDATE()
                                     WHERE CatalogID = @CatalogID";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@CatalogID", selectedCatalogId);
                        cmd.Parameters.AddWithValue("@SupplierID", supplierId);
                        cmd.Parameters.AddWithValue("@Brand", cmbCatBrand.Text.Trim());
                        cmd.Parameters.AddWithValue("@ModelName", txtCatModel.Text.Trim());
                        cmd.Parameters.AddWithValue("@UnitType", cmbCatType.Text.Trim());
                        cmd.Parameters.AddWithValue("@Horsepower", cmbCatHP.Text.Trim());
                        cmd.Parameters.AddWithValue("@InverterStatus", cmbCatInverter.Text.Trim());
                        cmd.Parameters.AddWithValue("@WholesaleCost", nudCatCost.Value);
                        cmd.ExecuteNonQuery();
                    }
                }
                btnClearCatalog_Click(sender, e);
                LoadSupplierCatalog();
                MessageBox.Show("Supplier model updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to update model: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnClearCatalog_Click(object sender, EventArgs e)
        {
            selectedCatalogId = 0;
            txtCatModel.Clear();
            nudCatCost.Value = 0;
            if (cmbCatType.Items.Count > 0) cmbCatType.SelectedIndex = 0;
            if (cmbCatHP.Items.Count > 0) cmbCatHP.SelectedIndex = 0;
            if (cmbCatInverter.Items.Count > 0) cmbCatInverter.SelectedIndex = 0;
        }

        // ===================== PAYMENT METHODS TAB =====================
        private void EnsurePaymentMethodsTable()
        {
            try
            {
                using (SqlConnection conn = DatabaseHelper.GetConnection())
                {
                    conn.Open();
                    string createTable = @"
                        IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='PaymentMethods' AND xtype='U')
                        BEGIN
                            CREATE TABLE PaymentMethods (
                                MethodID INT IDENTITY(1,1) PRIMARY KEY,
                                MethodName NVARCHAR(100) NOT NULL UNIQUE,
                                IsActive BIT NOT NULL DEFAULT 1
                            );
                            INSERT INTO PaymentMethods (MethodName, IsActive) VALUES
                                ('Cash', 1),
                                ('GCash', 1),
                                ('Bank Transfer', 1),
                                ('Check', 1);
                        END";
                    using (SqlCommand cmd = new SqlCommand(createTable, conn))
                        cmd.ExecuteNonQuery();
                }
            }
            catch { }
        }

        public void LoadPaymentMethods()
        {
            try
            {
                using (SqlConnection conn = DatabaseHelper.GetConnection())
                {
                    conn.Open();
                    SqlDataAdapter da = new SqlDataAdapter(
                        "SELECT MethodID, MethodName, IsActive FROM PaymentMethods ORDER BY MethodID", conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dgvPayMethods.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading payment methods: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnAddPayMethod_Click(object sender, EventArgs e)
        {
            string methodName = txtPayMethodName.Text.Trim();
            if (string.IsNullOrWhiteSpace(methodName))
            {
                MessageBox.Show("Please enter a payment method name (e.g. 'GCash', 'Maya', 'Bank Transfer').",
                    "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (SqlConnection conn = DatabaseHelper.GetConnection())
                {
                    conn.Open();
                    string query = "INSERT INTO PaymentMethods (MethodName, IsActive) VALUES (@Name, 1)";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@Name", methodName);
                        cmd.ExecuteNonQuery();
                    }
                }
                txtPayMethodName.Clear();
                LoadPaymentMethods();
                MessageBox.Show($"Payment method '{methodName}' added successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to add payment method: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
