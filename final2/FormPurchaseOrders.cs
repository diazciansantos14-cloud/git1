using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace test1
{
    public partial class FormPurchaseOrders : Form
    {
        public FormPurchaseOrders()
        {
            InitializeComponent();
        }

        private void FormPurchaseOrders_Load(object sender, EventArgs e)
        {
            InitCart();
            LoadSuppliersDropdown();
            LoadPurchaseOrders();
        }

        private void LoadSuppliersDropdown()
        {
            try
            {
                using (SqlConnection conn = DatabaseHelper.GetConnection())
                {
                    conn.Open();
                    SqlDataAdapter da = new SqlDataAdapter("SELECT SupplierID, SupplierName FROM Suppliers ORDER BY SupplierName", conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    cmbSupplier.DataSource = dt;
                    cmbSupplier.DisplayMember = "SupplierName";
                    cmbSupplier.ValueMember = "SupplierID";
                    cmbSupplier.SelectedIndex = 0; // Trigger selection of first supplier
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading suppliers: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // CASCADING DROPDOWN: Filters AC items specifically to the selected supplier!
        private void cmbSupplier_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbSupplier.SelectedValue != null && int.TryParse(cmbSupplier.SelectedValue.ToString(), out int supplierId))
            {
                LoadItemsBySupplier(supplierId);
            }
        }

        private void LoadItemsBySupplier(int supplierId)
        {
            try
            {
                using (SqlConnection conn = DatabaseHelper.GetConnection())
                {
                    conn.Open();

                    // PRIMARY: Pull directly from SupplierCatalog so ALL models the supplier offers
                    // are shown — even ones not yet in Inventory (that's the whole point of a PO).
                    // LEFT JOIN Inventory so we can still get the ItemID if it exists, and show
                    // catalog items that have no Inventory row yet (ItemID will be NULL for those).
                    string query = @"
                        SELECT  cat.CatalogID,
                                ISNULL(inv.ItemID, -1)                                   AS ItemID,
                                cat.Brand + ' ' + cat.ModelName
                                    + ' (' + cat.Horsepower + ' ' + cat.UnitType + ')'  AS DisplayName,
                                cat.WholesaleCost                                        AS CostPrice
                        FROM    SupplierCatalog cat
                        OUTER APPLY (
                            SELECT TOP 1 i.ItemID
                            FROM Inventory i
                            WHERE i.Brand = cat.Brand 
                              AND i.Model = cat.ModelName
                              AND i.UnitType = cat.UnitType
                              AND i.Horsepower = cat.Horsepower
                        ) inv
                        WHERE   cat.SupplierID = @SupplierID
                        ORDER BY cat.Brand, cat.ModelName, cat.Horsepower";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@SupplierID", supplierId);
                        SqlDataAdapter da = new SqlDataAdapter(cmd);
                        DataTable dt = new DataTable();
                        da.Fill(dt);

                        // Fallback: if SupplierCatalog has nothing for this supplier,
                        // fall back to Inventory filtered by brand.
                        if (dt.Rows.Count == 0)
                        {
                            string fallback = @"
                                SELECT  ItemID AS CatalogID,
                                        ItemID,
                                        Brand + ' ' + Model + ' (' + Horsepower + ' ' + UnitType + ')' AS DisplayName,
                                        CostPrice
                                FROM    Inventory
                                WHERE   Brand IN (SELECT DISTINCT Brand FROM SupplierCatalog WHERE SupplierID = @SupplierID)
                                ORDER BY Brand, Model";
                            using (SqlCommand cmdFb = new SqlCommand(fallback, conn))
                            {
                                cmdFb.Parameters.AddWithValue("@SupplierID", supplierId);
                                SqlDataAdapter daFb = new SqlDataAdapter(cmdFb);
                                daFb.Fill(dt);
                            }
                        }

                        cmbItem.DataSource = dt;
                        cmbItem.DisplayMember = "DisplayName";
                        cmbItem.ValueMember = "CatalogID";
                        if (dt.Rows.Count > 0)
                        {
                            cmbItem.SelectedIndex = 0;
                            cmbItem_SelectedIndexChanged(null, null);
                        }
                        else
                        {
                            cmbItem.SelectedIndex = -1;
                            nudUnitCost.Value = 0;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading supplier models: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public void LoadPurchaseOrders()
        {
            try
            {
                using (SqlConnection conn = DatabaseHelper.GetConnection())
                {
                    conn.Open();
                    string query = @"SELECT po.POID, po.PONumber, s.SupplierName, 
                                            inv.Brand + ' ' + inv.Model + ' (' + inv.Horsepower + ')' AS ACUnit,
                                            poi.QuantityOrdered, poi.UnitCost, poi.TotalCost,
                                            po.OrderDate, po.Status, po.ReceivedDate
                                     FROM PurchaseOrders po
                                     INNER JOIN Suppliers s ON po.SupplierID = s.SupplierID
                                     INNER JOIN PurchaseOrderItems poi ON po.POID = poi.POID
                                     INNER JOIN Inventory inv ON poi.ItemID = inv.ItemID
                                     ORDER BY po.POID DESC";

                    SqlDataAdapter da = new SqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    colPOID.DataPropertyName = "POID";
                    colPONumber.DataPropertyName = "PONumber";
                    colSupplier.DataPropertyName = "SupplierName";
                    colACUnit.DataPropertyName = "ACUnit";
                    colQty.DataPropertyName = "QuantityOrdered";
                    colCost.DataPropertyName = "UnitCost";
                    colTotal.DataPropertyName = "TotalCost";
                    colDate.DataPropertyName = "OrderDate";
                    colStatus.DataPropertyName = "Status";
                    colReceived.DataPropertyName = "ReceivedDate";

                    colCost.DefaultCellStyle.Format = "₱#,##0.00";
                    colTotal.DefaultCellStyle.Format = "₱#,##0.00";

                    dgvPOs.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading POs: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void cmbItem_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbItem.SelectedItem is DataRowView drv)
            {
                if (decimal.TryParse(drv["CostPrice"].ToString(), out decimal cost))
                {
                    nudUnitCost.Value = Math.Min(nudUnitCost.Maximum, Math.Max(nudUnitCost.Minimum, cost));
                }
            }
        }

        private string GenerateUniquePONumber(SqlConnection conn, SqlTransaction trans)
        {
            string basePrefix = "PO-" + DateTime.Now.ToString("yyMMdd-HHmmss");
            int suffix = 1;
            while (true)
            {
                string candidate = suffix == 1 ? basePrefix : $"{basePrefix}-{suffix}";
                using (SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM PurchaseOrders WHERE PONumber = @PONumber", conn, trans))
                {
                    cmd.Parameters.AddWithValue("@PONumber", candidate);
                    if ((int)cmd.ExecuteScalar() == 0)
                        return candidate;
                }
                suffix++;
            }
        }

        // 1. CREATE PURCHASE ORDER (Status = 'Ordered' -> Stock does NOT increase yet!)
        private void btnCreatePO_Click(object sender, EventArgs e)
        {
            if (cartTable.Rows.Count == 0)
            {
                MessageBox.Show("Your cart is empty. Add at least one AC model.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int totalItems = cartTable.Rows.Count;
            decimal grandTotal = GetCartTotal();
            var createdPOs = new System.Collections.Generic.List<string>();

            // Group cart items by SupplierID so one cart can include items from one or multiple suppliers
            var supplierGroups = new System.Collections.Generic.Dictionary<int, System.Collections.Generic.List<DataRow>>();
            foreach (DataRow row in cartTable.Rows)
            {
                int supId = Convert.ToInt32(row["SupplierID"]);
                if (!supplierGroups.ContainsKey(supId))
                    supplierGroups[supId] = new System.Collections.Generic.List<DataRow>();
                supplierGroups[supId].Add(row);
            }

            try
            {
                using (SqlConnection conn = DatabaseHelper.GetConnection())
                {
                    conn.Open();
                    using (SqlTransaction trans = conn.BeginTransaction())
                    {
                        try
                        {
                            string insertPO = @"INSERT INTO PurchaseOrders (PONumber, SupplierID, OrderDate, ExpectedDelivery, TotalAmount, Status, Notes, CreatedBy)
                                        OUTPUT INSERTED.POID
                                        VALUES (@PONumber, @SupplierID, GETDATE(), @ExpectedDelivery, @TotalAmount, 'Ordered', @Notes, @CreatedBy)";

                            string insertItem = @"INSERT INTO PurchaseOrderItems (POID, ItemID, QuantityOrdered, QuantityReceived, UnitCost)
                                          VALUES (@POID, @ItemID, @Qty, 0, @UnitCost)";

                            foreach (var group in supplierGroups)
                            {
                                int supplierId = group.Key;
                                var rows = group.Value;

                                decimal supplierTotal = 0m;
                                foreach (DataRow row in rows)
                                {
                                    supplierTotal += Convert.ToInt32(row["Qty"]) * Convert.ToDecimal(row["UnitCost"]);
                                }

                                string poNumber = GenerateUniquePONumber(conn, trans);
                                int poId;
                                using (SqlCommand cmdPO = new SqlCommand(insertPO, conn, trans))
                                {
                                    cmdPO.Parameters.AddWithValue("@PONumber", poNumber);
                                    cmdPO.Parameters.AddWithValue("@SupplierID", supplierId);
                                    cmdPO.Parameters.AddWithValue("@ExpectedDelivery", dtpExpectedDelivery.Value.Date);
                                    cmdPO.Parameters.AddWithValue("@TotalAmount", supplierTotal);
                                    cmdPO.Parameters.AddWithValue("@Notes", string.IsNullOrWhiteSpace(txtNotes.Text) ? (object)DBNull.Value : txtNotes.Text.Trim());
                                    cmdPO.Parameters.AddWithValue("@CreatedBy", UserSession.FullName ?? "Admin");
                                    poId = (int)cmdPO.ExecuteScalar();
                                }

                                // Insert one PO item per cart row for this supplier
                                foreach (DataRow row in rows)
                                {
                                    int itemId = Convert.ToInt32(row["ItemID"]);
                                    if (itemId == -1)
                                        itemId = EnsureInventoryItem(conn, trans, Convert.ToInt32(row["CatalogID"]));

                                    using (SqlCommand cmdItem = new SqlCommand(insertItem, conn, trans))
                                    {
                                        cmdItem.Parameters.AddWithValue("@POID", poId);
                                        cmdItem.Parameters.AddWithValue("@ItemID", itemId);
                                        cmdItem.Parameters.AddWithValue("@Qty", Convert.ToInt32(row["Qty"]));
                                        cmdItem.Parameters.AddWithValue("@UnitCost", Convert.ToDecimal(row["UnitCost"]));
                                        cmdItem.ExecuteNonQuery();
                                    }
                                }

                                createdPOs.Add(poNumber);
                            }

                            trans.Commit();
                        }
                        catch
                        {
                            trans.Rollback();
                            throw;
                        }
                    }
                }

                MessageBox.Show(
                    $"Purchase Order(s) {string.Join(", ", createdPOs)} successfully placed!\n\nItems: {totalItems}\nTotal: ₱{grandTotal:N2}\n\nNotice: Physical inventory stock has NOT increased yet.\nStock will increase when you click 'Confirm Delivery / Goods Receipt' once the supplier arrives.",
                    "PO Placed (SAP MM Integration)", MessageBoxButtons.OK, MessageBoxIcon.Information);

                cartTable.Clear();
                txtNotes.Clear();
                RefreshCartState();
                LoadPurchaseOrders();
                if (cmbSupplier.SelectedValue != null && int.TryParse(cmbSupplier.SelectedValue.ToString(), out int currentSupId))
                    LoadItemsBySupplier(currentSupId);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to create PO: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // 2. GOODS RECEIPT (THIS IS WHERE PHYSICAL STOCK INCREASES!)
        private void btnReceiveGoods_Click(object sender, EventArgs e)
        {
            if (dgvPOs.CurrentRow == null)
            {
                MessageBox.Show("Please select a Purchase Order from the table to receive goods!", "Select Order", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                int poId = Convert.ToInt32(dgvPOs.CurrentRow.Cells["colPOID"].Value);
                string status = dgvPOs.CurrentRow.Cells["colStatus"].Value?.ToString() ?? "";

                if (status == "Received")
                {
                    MessageBox.Show("This shipment has ALREADY been received! Stock was already incremented.", "Already Received", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                // Business Rule: Can only receive if Supplier marked it as Dispatched
                //if (!status.StartsWith("Dispatched", StringComparison.OrdinalIgnoreCase))
                //{
                //    MessageBox.Show(
                //        $"Cannot receive this shipment yet!\n\nCurrent Status: '{status}'\n\nThe supplier must first dispatch the order from their B2B Supplier Portal before COLLAINE RAC can confirm delivery arrival and receive goods into stock.",
                //        "Shipment Not Dispatched", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                //    return;
                //}

                DialogResult result = MessageBox.Show(
                    $"Confirm goods receipt for PO #{poId}?\n\nThis will increment the physical warehouse stock quantity in Inventory.",
                    "Confirm Goods Receipt (SAP MM)", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (result != DialogResult.Yes) return;

                using (SqlConnection conn = DatabaseHelper.GetConnection())
                {
                    conn.Open();
                    using (SqlTransaction trans = conn.BeginTransaction())
                    {
                        try
                        {
                            // 1. Get all PO Item details
                            string getItemQuery = "SELECT ItemID, QuantityOrdered FROM PurchaseOrderItems WHERE POID = @POID";
                            var poItems = new System.Collections.Generic.List<(int ItemId, int Qty)>();
                            using (SqlCommand cmdGet = new SqlCommand(getItemQuery, conn, trans))
                            {
                                cmdGet.Parameters.AddWithValue("@POID", poId);
                                using (SqlDataReader r = cmdGet.ExecuteReader())
                                {
                                    while (r.Read())
                                    {
                                        poItems.Add((Convert.ToInt32(r["ItemID"]), Convert.ToInt32(r["QuantityOrdered"])));
                                    }
                                }
                            }

                            // 2. INCREMENT PHYSICAL STOCK IN INVENTORY FOR EVERY ITEM IN THE PO
                            int totalQtyReceived = 0;
                            string updateStock = "UPDATE Inventory SET StockQty = StockQty + @Qty WHERE ItemID = @ItemID";
                            foreach (var poItem in poItems)
                            {
                                using (SqlCommand cmdStock = new SqlCommand(updateStock, conn, trans))
                                {
                                    cmdStock.Parameters.AddWithValue("@Qty", poItem.Qty);
                                    cmdStock.Parameters.AddWithValue("@ItemID", poItem.ItemId);
                                    cmdStock.ExecuteNonQuery();
                                }
                                totalQtyReceived += poItem.Qty;
                            }

                            // 3. Update PO Item received count
                            string updatePOItem = "UPDATE PurchaseOrderItems SET QuantityReceived = QuantityOrdered WHERE POID = @POID";
                            using (SqlCommand cmdItem = new SqlCommand(updatePOItem, conn, trans))
                            {
                                cmdItem.Parameters.AddWithValue("@POID", poId);
                                cmdItem.ExecuteNonQuery();
                            }

                            // 4. Update PO Header status to 'Received'
                            string updatePO = "UPDATE PurchaseOrders SET Status = 'Received', ReceivedDate = GETDATE() WHERE POID = @POID";
                            using (SqlCommand cmdPO = new SqlCommand(updatePO, conn, trans))
                            {
                                cmdPO.Parameters.AddWithValue("@POID", poId);
                                cmdPO.ExecuteNonQuery();
                            }

                            trans.Commit();

                            MessageBox.Show(
                                $"Goods Receipt Confirmed!\n\nAdded +{totalQtyReceived} units across {poItems.Count} item(s) to Inventory Stock.\nPO Status updated to 'Received'.",
                                "Goods Receipt Complete", MessageBoxButtons.OK, MessageBoxIcon.Information);

                            LoadPurchaseOrders();
                        }
                        catch (Exception exInner)
                        {
                            trans.Rollback();
                            throw exInner;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Goods receipt failed: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private DataTable cartTable = new DataTable();
        private static readonly Random rng = new Random();

        private void InitCart()
        {
            cartTable.Columns.Add("SupplierID", typeof(int));
            cartTable.Columns.Add("Supplier", typeof(string));
            cartTable.Columns.Add("CatalogID", typeof(int));
            cartTable.Columns.Add("ItemID", typeof(int));
            cartTable.Columns.Add("Unit", typeof(string));
            cartTable.Columns.Add("Qty", typeof(int));
            cartTable.Columns.Add("UnitCost", typeof(decimal));
            cartTable.Columns.Add("Total", typeof(decimal), "Qty * UnitCost");

            RefreshCartState();
        }

        private decimal GetCartTotal()
        {
            object sum = cartTable.Compute("SUM(Total)", "");
            return sum == DBNull.Value ? 0m : Convert.ToDecimal(sum);
        }

        private void RefreshCartState()
        {
            btnViewCart.Text = $"View Cart ({cartTable.Rows.Count})";
            // Lock the supplier dropdown while the cart has items; unlock once cleared (after Create PO or removing all items)
            cmbSupplier.Enabled = cartTable.Rows.Count == 0;
            btnCreatePO.Enabled = cartTable.Rows.Count > 0;
        }


        // Creates the Inventory row (0 stock) for a catalog model that has none yet.
        // Runs inside the PO transaction, so it is rolled back if the PO fails.
        private int EnsureInventoryItem(SqlConnection conn, SqlTransaction trans, int catalogId)
        {
            string brand, model, utype, hp, inverter;
            decimal cost;

            string getCat = @"SELECT Brand, ModelName, UnitType, Horsepower, InverterStatus, WholesaleCost
                      FROM SupplierCatalog WHERE CatalogID = @CatalogID";
            using (SqlCommand cmdCat = new SqlCommand(getCat, conn, trans))
            {
                cmdCat.Parameters.AddWithValue("@CatalogID", catalogId);
                using (SqlDataReader r = cmdCat.ExecuteReader())
                {
                    if (!r.Read()) throw new Exception("Catalog item #" + catalogId + " was not found.");
                    brand = r["Brand"].ToString();
                    model = r["ModelName"].ToString();
                    utype = r["UnitType"].ToString();
                    hp = r["Horsepower"].ToString();
                    inverter = r["InverterStatus"].ToString();
                    cost = r["WholesaleCost"] == DBNull.Value ? 0m : Convert.ToDecimal(r["WholesaleCost"]);
                }
            }

            string brandCode = brand.Length >= 3 ? brand.Substring(0, 3).ToUpper() : brand.ToUpper();
            string hpClean = hp.Replace(" ", "").Replace("HP", "").Replace(".", "");
            string autoSerial = $"{brandCode}-{hpClean}-{rng.Next(1000, 9999)}";

            string insertInv = @"INSERT INTO Inventory
                         (Brand, Model, UnitType, Horsepower, InverterStatus, SerialNumber, StockQty, CostPrice, CashPrice, InstallmentPrice)
                         OUTPUT INSERTED.ItemID
                         VALUES (@Brand, @Model, @UnitType, @HP, @Inv, @Serial, 0, @Cost, @Cost, @Cost)";
            using (SqlCommand cmdInv = new SqlCommand(insertInv, conn, trans))
            {
                cmdInv.Parameters.AddWithValue("@Brand", brand);
                cmdInv.Parameters.AddWithValue("@Model", model);
                cmdInv.Parameters.AddWithValue("@UnitType", utype);
                cmdInv.Parameters.AddWithValue("@HP", hp);
                cmdInv.Parameters.AddWithValue("@Inv", inverter);
                cmdInv.Parameters.AddWithValue("@Serial", autoSerial);
                cmdInv.Parameters.AddWithValue("@Cost", cost);
                return (int)cmdInv.ExecuteScalar();
            }
        }
        private void btnAddToCart_Click(object sender, EventArgs e)
        {
            DataRowView drv = cmbItem.SelectedItem as DataRowView;
            if (cmbSupplier.SelectedIndex == -1 || drv == null ||
                cmbSupplier.SelectedValue == null || !int.TryParse(cmbSupplier.SelectedValue.ToString(), out int supplierId))
            {
                MessageBox.Show("Please select both a Supplier and an AC Model.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int qty = (int)nudQuantity.Value;
            decimal cost = nudUnitCost.Value;
            if (qty <= 0)
            {
                MessageBox.Show("Quantity must be at least 1.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int catalogId = Convert.ToInt32(drv["CatalogID"]);
            int itemId = Convert.ToInt32(drv["ItemID"]);   // -1 if not in Inventory yet

            // Same supplier + model already in the cart: add to its quantity
            DataRow[] existing = cartTable.Select($"SupplierID = {supplierId} AND CatalogID = {catalogId}");
            if (existing.Length > 0)
            {
                existing[0]["Qty"] = (int)existing[0]["Qty"] + qty;
                existing[0]["UnitCost"] = cost;
            }
            else
            {
                cartTable.Rows.Add(supplierId, cmbSupplier.Text, catalogId, itemId, drv["DisplayName"].ToString(), qty, cost);
            }

            nudQuantity.Value = 1;
            RefreshCartState();
        }

        private void btnViewCart_Click(object sender, EventArgs e)
        {
            if (cartTable.Rows.Count == 0)
            {
                MessageBox.Show("Your cart is empty.", "Cart", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using (Form f = new Form())
            {
                f.Text = "Purchase Cart";
                f.StartPosition = FormStartPosition.CenterParent;
                f.ClientSize = new System.Drawing.Size(720, 360);
                f.FormBorderStyle = FormBorderStyle.FixedDialog;
                f.MaximizeBox = false;
                f.MinimizeBox = false;

                DataGridView grid = new DataGridView();
                grid.Dock = DockStyle.Fill;
                grid.ReadOnly = true;
                grid.AllowUserToAddRows = false;
                grid.MultiSelect = false;
                grid.RowHeadersVisible = false;
                grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                grid.BackgroundColor = System.Drawing.Color.White;

                Panel bottom = new Panel();
                bottom.Dock = DockStyle.Bottom;
                bottom.Height = 50;

                Label lblTotal = new Label();
                lblTotal.AutoSize = true;
                lblTotal.Left = 12;
                lblTotal.Top = 16;
                lblTotal.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);

                Button btnRemove = new Button();
                btnRemove.Text = "Remove Selected";
                btnRemove.Width = 130;
                btnRemove.Top = 10;
                btnRemove.Left = 470;
                

                Button btnClose = new Button();
                btnClose.Text = "Close";
                btnClose.Width = 90;
                btnClose.Top = 10;
                btnClose.Left = 612;
                
                btnClose.DialogResult = DialogResult.OK;

                Action updateTotal = () => lblTotal.Text = "Cart Total: ₱" + GetCartTotal().ToString("N2");
                updateTotal();

                btnRemove.Click += (s, ev) =>
                {
                    if (grid.CurrentRow == null) return;
                    DataRow row = ((DataRowView)grid.CurrentRow.DataBoundItem).Row;
                    cartTable.Rows.Remove(row);
                    updateTotal();
                    if (cartTable.Rows.Count == 0) f.Close();
                };

                bottom.Controls.Add(lblTotal);
                bottom.Controls.Add(btnRemove);
                bottom.Controls.Add(btnClose);

                // Add controls to the form BEFORE setting DataSource so BindingContext exists and columns auto-generate
                f.Controls.Add(grid);
                f.Controls.Add(bottom);
                f.CancelButton = btnClose;

                grid.DataSource = cartTable;
                if (grid.Columns.Contains("SupplierID")) grid.Columns["SupplierID"].Visible = false;
                if (grid.Columns.Contains("CatalogID")) grid.Columns["CatalogID"].Visible = false;
                if (grid.Columns.Contains("ItemID")) grid.Columns["ItemID"].Visible = false;
                if (grid.Columns.Contains("Unit")) grid.Columns["Unit"].HeaderText = "AC Unit";
                if (grid.Columns.Contains("UnitCost"))
                {
                    grid.Columns["UnitCost"].HeaderText = "Unit Cost";
                    grid.Columns["UnitCost"].DefaultCellStyle.Format = "₱#,##0.00";
                }
                if (grid.Columns.Contains("Total"))
                    grid.Columns["Total"].DefaultCellStyle.Format = "₱#,##0.00";

                f.ShowDialog(this);
            }

            RefreshCartState();
        }

        private void cmbSupplier_DropDown(object sender, EventArgs e)
        {
            if (cartTable.Rows.Count > 0)
            {
                // Prevents the dropdown list from opening while the cart has items
                BeginInvoke(new Action(() => cmbSupplier.DroppedDown = false));
            }
        }

        private void btnExcel_Click(object sender, EventArgs e)
        {
            ExcelExportHelper.ExportDataGridView(this, dgvPOs, "PurchaseOrders", "Purchase Orders");
        }
    }
}
