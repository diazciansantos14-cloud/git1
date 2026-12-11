using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace test1
{
    public partial class FormInventory : Form
    {
        private bool isLoadingFilters = false;

        public FormInventory()
        {
            InitializeComponent();
        }

        private void FormInventory_Load(object sender, EventArgs e)
        {
            isLoadingFilters = true;
            try
            {
                LoadMasterDataDropdowns();

                if (cmbBrandFilter.Items.Count > 0) cmbBrandFilter.SelectedIndex = 0; 
                if (cmbTypeFilter.Items.Count > 0) cmbTypeFilter.SelectedIndex = 0;
            }
            finally
            {
                isLoadingFilters = false;
            }

            colItemID.DataPropertyName = "ItemID";
            colBrand.DataPropertyName = "Brand";
            colModel.DataPropertyName = "Model";
            colUnitType.DataPropertyName = "UnitType";
            colHP.DataPropertyName = "Horsepower";
            colInverter.DataPropertyName = "InverterStatus";
            colSerial.DataPropertyName = "SerialNumber";
            colCashPrice.DataPropertyName = "CashPrice";
            colInstallPrice.DataPropertyName = "InstallmentPrice";
            colStockQty.DataPropertyName = "StockQty";

            colCashPrice.DefaultCellStyle.Format = "₱#,##0.00";
            colInstallPrice.DefaultCellStyle.Format = "₱#,##0.00";

            LoadInventoryData();
        }

        private void LoadMasterDataDropdowns()
        {
            try
            {
                using (SqlConnection conn = DatabaseHelper.GetConnection())
                {
                    conn.Open();

                    // Brands
                    using (SqlCommand cmd = new SqlCommand("SELECT BrandName FROM Brands WHERE IsActive = 1 ORDER BY BrandName", conn))
                    using (SqlDataReader r = cmd.ExecuteReader())
                    {
                        cmbBrandFilter.Items.Clear();
                        cmbBrandFilter.Items.Add("All Brands");
                        while (r.Read())
                        {
                            cmbBrandFilter.Items.Add(r["BrandName"].ToString());
                        }
                    }

                    // Unit Types
                    using (SqlCommand cmd = new SqlCommand("SELECT TypeName FROM UnitTypes ORDER BY TypeName", conn))
                    using (SqlDataReader r = cmd.ExecuteReader())
                    {
                        cmbTypeFilter.Items.Clear();
                        cmbTypeFilter.Items.Add("All Types");
                        while (r.Read())
                        {
                            cmbTypeFilter.Items.Add(r["TypeName"].ToString());
                        }
                    }
                }
            }
            catch
            {
                // Keep designer fallback items if DB lookup fails
            }
        }

        public void LoadInventoryData()
        {
            try
            {
                using (SqlConnection conn = DatabaseHelper.GetConnection())
                {
                    conn.Open();
                    string query = @"SELECT ItemID, Brand, Model, UnitType, Horsepower, 
                                            InverterStatus, SerialNumber, CostPrice, CashPrice, 
                                            InstallmentPrice, StockQty 
                                     FROM Inventory 
                                     WHERE 1=1";

                    if (!string.IsNullOrWhiteSpace(txtSearch.Text))
                    {
                        query += @" AND (Model LIKE @search
                                      OR SerialNumber LIKE @search
                                      OR Brand LIKE @search
                                      OR UnitType LIKE @search
                                      OR Horsepower LIKE @search
                                      OR InverterStatus LIKE @search)";
                    }
                    if (cmbBrandFilter.SelectedIndex > 0 && cmbBrandFilter.SelectedItem != null)
                    {
                        query += " AND Brand = @brand";
                    }
                    if (cmbTypeFilter.SelectedIndex > 0 && cmbTypeFilter.SelectedItem != null)
                    {
                        query += " AND UnitType = @unitType";
                    }
                    if (chkInStockOnly.Checked)
                    {
                        query += " AND StockQty > 0";
                    }

                    query += " ORDER BY Brand, Horsepower";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        if (!string.IsNullOrWhiteSpace(txtSearch.Text))
                            cmd.Parameters.AddWithValue("@search", "%" + txtSearch.Text.Trim() + "%");

                        if (cmbBrandFilter.SelectedIndex > 0 && cmbBrandFilter.SelectedItem != null)
                            cmd.Parameters.AddWithValue("@brand", cmbBrandFilter.SelectedItem.ToString());

                        if (cmbTypeFilter.SelectedIndex > 0 && cmbTypeFilter.SelectedItem != null)
                            cmd.Parameters.AddWithValue("@unitType", cmbTypeFilter.SelectedItem.ToString());

                        SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                        DataTable dt = new DataTable();
                        adapter.Fill(dt);
                        dgvInventory.DataSource = dt;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading inventory: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            if (isLoadingFilters) return;
            LoadInventoryData();
        }

        private void cmbBrandFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (isLoadingFilters) return;
            LoadInventoryData();
        }

        private void cmbTypeFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (isLoadingFilters) return;
            LoadInventoryData();
        }

        private void chkInStockOnly_CheckedChanged(object sender, EventArgs e)
        {
            if (isLoadingFilters) return;
            LoadInventoryData();
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            isLoadingFilters = true;
            try
            {
                txtSearch.Clear();
                chkInStockOnly.Checked = false;
                LoadMasterDataDropdowns();
                if (cmbBrandFilter.Items.Count > 0) cmbBrandFilter.SelectedIndex = 0;
                if (cmbTypeFilter.Items.Count > 0) cmbTypeFilter.SelectedIndex = 0;
            }
            finally
            {
                isLoadingFilters = false;
            }
            LoadInventoryData();
        }

        private void btnExcel_Click(object sender, EventArgs e)
        {
            ExcelExportHelper.ExportDataGridView(this, dgvInventory, "Inventory", "Inventory");
        }
    }
}
