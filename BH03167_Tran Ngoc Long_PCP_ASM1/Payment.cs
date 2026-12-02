using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;

namespace BH03167_Tran_Ngoc_Long_PCP_ASM1
{
    public partial class Payment : UserControl
    {
        private DataTable cartTable;
        public Payment()
        {
            InitializeComponent();
            InitCart();
            LoadEmployeeInfo();
            LoadCatelog("");
            picQR.Visible = false;
        }

        private void LoadEmployeeInfo()
        {
            txtEmID.Text = UserSession.EmployeeID ?? "";
            txtEmName.Text = UserSession.EmployeeName ?? "";
        }

        private void InitCart()
        {
            cartTable = new DataTable();
            cartTable.Columns.Add("GameID", typeof(int));
            cartTable.Columns.Add("GameTitle", typeof(string));
            cartTable.Columns.Add("PlatID", typeof(int));
            cartTable.Columns.Add("Platform", typeof(string));
            cartTable.Columns.Add("UnitPrice", typeof(decimal));
            cartTable.Columns.Add("KeyID", typeof(int));
            cartTable.Columns.Add("KeyCode", typeof(string));

            dgvProduct.DataSource = cartTable;
            if (dgvProduct.Columns["GameID"] != null) dgvProduct.Columns["GameID"].Visible = false;
            if (dgvProduct.Columns["PlatID"] != null) dgvProduct.Columns["PlatID"].Visible = false;
            if (dgvProduct.Columns["KeyID"] != null) dgvProduct.Columns["KeyID"].Visible = false;
        }

        private void LoadCatelog(string keyword)
        {
            flpGames.Controls.Clear();
            string query = @"SELECT g.GameID, g.GameName, p.PlatID, p.PlatName, g.BasePrice, g.DiscountPercent
                            FROM Games g
                            JOIN PlatformGame pg ON g.GameID = pg.GameID
                            JOIN Platforms p ON pg.PlatID = p.PlatID
                            WHERE pg.Status = 'Active'
                              AND EXISTS (
                                  SELECT 1 FROM KeyGame k
                                  WHERE k.GameID = g.GameID AND k.PlatID = p.PlatID AND k.KeyStatus = 'Available'
                              )";
            var sqlParams = new List<SqlParameter>();
            if (!string.IsNullOrEmpty(keyword))
            {
                query += " AND g.GameName LIKE @Keyword";
                sqlParams.Add(new SqlParameter("@Keyword", "%" + keyword + "%"));
            }
            query += " ORDER BY g.GameName, p.PlatName";
            DataTable dt = DatabaseConnection.ExecuteQuery(query, sqlParams.ToArray());

            foreach (DataRow row in dt.Rows)
            {
                Button btnGame = new Button();
                btnGame.Width = 125;
                btnGame.Height = 88;
                decimal finalPrice = Convert.ToDecimal(row["BasePrice"]) * (1 - Convert.ToDecimal(row["DiscountPercent"]) / 100);
                btnGame.Text = $"{row["GameName"]}\n({row["PlatName"]})\n{finalPrice:N0} VND";

                //luu thong tin vao btnGame
                btnGame.Tag = row;
                btnGame.Click += BtnGame_Click;
                flpGames.Controls.Add(btnGame);
            }
        }

        private void BtnGame_Click(object sender, EventArgs e)
        {
            Button btn = sender as Button;
            if (btn == null) return;

            DataRow gameRow = btn.Tag as DataRow;
            if (gameRow == null) return;

            int gameID = Convert.ToInt32(gameRow["GameID"]);
            int platID = Convert.ToInt32(gameRow["PlatID"]);
            string platName = gameRow["PlatName"].ToString();

            var usedKeyIds = cartTable.AsEnumerable()
                .Select(r => Convert.ToInt32(r["KeyID"]))
                .ToList();

            var sqlParams = new List<SqlParameter>
            {
                new SqlParameter("@GameID", gameID),
                new SqlParameter("@PlatID", platID)
            };
            string query = @"SELECT TOP 1 k.KeyID, k.KeyCode
                             FROM KeyGame k
                             JOIN PlatformGame pg ON k.GameID = pg.GameID AND k.PlatID = pg.PlatID
                             WHERE k.GameID = @GameID AND k.PlatID = @PlatID AND k.KeyStatus = 'Available' AND pg.Status = 'Active'";
            if (usedKeyIds.Count > 0)
            {
                var paramNames = new List<string>();
                for (int i = 0; i < usedKeyIds.Count; i++)
                {
                    string pName = "@UsedKey" + i;
                    paramNames.Add(pName);
                    sqlParams.Add(new SqlParameter(pName, usedKeyIds[i]));
                }
                query += $" AND k.KeyID NOT IN ({string.Join(", ", paramNames)})";
            }
            query += " ORDER BY NEWID()";

            DataTable dtKey = DatabaseConnection.ExecuteQuery(query, sqlParams.ToArray());

            if (dtKey.Rows.Count > 0)
            {
                DataRow keyRow = dtKey.Rows[0];
                int keyID = Convert.ToInt32(keyRow["KeyID"]);
                string keyCode = keyRow["KeyCode"].ToString();
                string gameTitle = gameRow["GameName"].ToString();
                decimal finalPrice = Convert.ToDecimal(gameRow["BasePrice"]) * (1 - Convert.ToDecimal(gameRow["DiscountPercent"]) / 100);

                cartTable.Rows.Add(gameID, gameTitle, platID, platName, finalPrice, keyID, keyCode);

                CalculateTotal();
            }
            else
            {
                MessageBox.Show($"\"{gameRow["GameName"]}\" ({platName}) is out of keys or inactive!", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void CalculateTotal()
        {
            decimal total = 0;
            foreach (DataRow r in cartTable.Rows)
            {
                total += Convert.ToDecimal(r["UnitPrice"]);
            }
            txtTotal.Text = total.ToString("N0");
            txtDiscount.Text = "0";
            txtTotalAmount.Text = total.ToString("N0");
        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void Payment_Load(object sender, EventArgs e)
        {
            LoadEmployeeInfo();
        }

        private void btnComplete_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(UserSession.EmployeeID))
            {
                MessageBox.Show("Employee session is missing. Please log in again!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (cartTable.Rows.Count == 0)
            {
                MessageBox.Show("The shopping cart is empty!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string cusName = txtCustomer.Text.Trim();
            string cusPhone = txtPhoneCus.Text.Trim();

            if (string.IsNullOrEmpty(cusName) || string.IsNullOrEmpty(cusPhone))
            {
                MessageBox.Show("Please enter both customer name and phone number!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string payMethod = rdoCash.Checked ? "Cash" : (rdoBank.Checked ? "Bank Transfer" : "Other");
            string status = chkCompleted.Checked ? "Completed" : "Pending";
            if (!decimal.TryParse(txtTotalAmount.Text.Replace(".", "").Replace(",", ""), out decimal totalAmount))
            {
                MessageBox.Show("Invalid total amount!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }


            decimal commissionRate = 0.06m;
            decimal earnedCommission = (status == "Completed") ? (totalAmount * commissionRate) : 0;

            using (SqlConnection conn = DatabaseConnection.GetConnection())
            {
                conn.Open();

                using (SqlTransaction transaction = conn.BeginTransaction())
                {
                    try
                    {
                        int cusID = 0;

                        // 1. Tìm khách hàng đã tồn tại theo Phone hoặc CusName
                        string findCus = "SELECT TOP 1 CusID FROM Customers WHERE Phone = @Phone OR CusName = @Name";
                        using (SqlCommand cmdFind = new SqlCommand(findCus, conn, transaction))
                        {
                            cmdFind.Parameters.AddWithValue("@Phone", cusPhone);
                            cmdFind.Parameters.AddWithValue("@Name", cusName);
                            object result = cmdFind.ExecuteScalar();
                            if (result != null && result != DBNull.Value)
                            {
                                cusID = Convert.ToInt32(result);
                            }
                        }

                        // 2. Nếu chưa có thì thêm khách mới với đủ Tên và SĐT
                        if (cusID == 0)
                        {
                            string insertCus = @"INSERT INTO Customers (CusName, Phone, TotalOrders, RewardPoints, RankLevel)
                                         VALUES (@Name, @Phone, 0, 0, @Tier);
                                         SELECT SCOPE_IDENTITY();";

                            using (SqlCommand cmdInsert = new SqlCommand(insertCus, conn, transaction))
                            {
                                cmdInsert.Parameters.AddWithValue("@Name", cusName);
                                cmdInsert.Parameters.AddWithValue("@Phone", cusPhone);
                                cmdInsert.Parameters.AddWithValue("@Tier", "Bronze");

                                object newCusId = cmdInsert.ExecuteScalar();
                                if (newCusId != null && newCusId != DBNull.Value)
                                {
                                    cusID = Convert.ToInt32(newCusId);
                                }
                            }
                        }

                        if (cusID <= 0)
                        {
                            throw new Exception("Unable to resolve or create customer.");
                        }

                        // 3. Thêm vào bảng Orders
                        string insertOrder = @"INSERT INTO Orders (OrderDate, TotalAmount, PaymentStatus, PaymentMethod, CusID, EmID, Commission)
                                       VALUES (GETDATE(), @Total, @Status, @Method, @CusID, @EmID, @Commission);
                                       SELECT SCOPE_IDENTITY();";

                        int orderID;
                        using (SqlCommand cmdOrder = new SqlCommand(insertOrder, conn, transaction))
                        {
                            cmdOrder.Parameters.AddWithValue("@Total", totalAmount);
                            cmdOrder.Parameters.AddWithValue("@Status", status);
                            cmdOrder.Parameters.AddWithValue("@Method", payMethod);
                            cmdOrder.Parameters.AddWithValue("@CusID", cusID);
                            cmdOrder.Parameters.AddWithValue("@EmID", UserSession.EmployeeID);
                            cmdOrder.Parameters.AddWithValue("@Commission", earnedCommission);

                            object newOrderId = cmdOrder.ExecuteScalar();
                            orderID = Convert.ToInt32(newOrderId);
                        }

                        // 4. Thêm vào OrderDetails và cập nhật trạng thái KeyGame
                        foreach (DataRow row in cartTable.Rows)
                        {
                            string checkPlatStatus = "SELECT Status FROM PlatformGame WHERE GameID = @GameID AND PlatID = @PlatID";
                            using (SqlCommand cmdStatus = new SqlCommand(checkPlatStatus, conn, transaction))
                            {
                                cmdStatus.Parameters.AddWithValue("@GameID", row["GameID"]);
                                cmdStatus.Parameters.AddWithValue("@PlatID", row["PlatID"]);
                                object statusObj = cmdStatus.ExecuteScalar();
                                if (statusObj == null || statusObj.ToString() != "Active")
                                {
                                    throw new Exception($"\"{row["GameTitle"]}\" ({row["Platform"]}) is currently Inactive and cannot be sold.");
                                }
                            }

                            string updateKey = "UPDATE KeyGame SET KeyStatus = 'Sold' WHERE KeyID = @KeyID AND KeyStatus = 'Available'";
                            using (SqlCommand cmdKey = new SqlCommand(updateKey, conn, transaction))
                            {
                                cmdKey.Parameters.AddWithValue("@KeyID", row["KeyID"]);
                                int affected = cmdKey.ExecuteNonQuery();
                                if (affected == 0)
                                {
                                    throw new Exception($"Key \"{row["KeyCode"]}\" is no longer available.");
                                }
                            }

                            string insertDetails = @"INSERT INTO OrderDetails (UnitPrice, OrderID, GameID, KeyID)
                                             VALUES (@Price, @OrderID, @GameID, @KeyID)";
                            using (SqlCommand cmdDetail = new SqlCommand(insertDetails, conn, transaction))
                            {
                                cmdDetail.Parameters.AddWithValue("@Price", row["UnitPrice"]);
                                cmdDetail.Parameters.AddWithValue("@OrderID", orderID);
                                cmdDetail.Parameters.AddWithValue("@GameID", row["GameID"]);
                                cmdDetail.Parameters.AddWithValue("@KeyID", row["KeyID"]);
                                cmdDetail.ExecuteNonQuery();
                            }
                        }

                        // 5. Cập nhật TotalOrders, RankLevel và hoa hồng nhân viên nếu đơn đã Completed
                        if (status == "Completed")
                        {
                            string updateCusOrder = @"UPDATE Customers
                                              SET RankLevel = CASE
                                                  WHEN (ISNULL(TotalOrders, 0) + 1) >= 20 THEN 'Platinum'
                                                  WHEN (ISNULL(TotalOrders, 0) + 1) >= 10 THEN 'Gold'
                                                  WHEN (ISNULL(TotalOrders, 0) + 1) >= 4 THEN 'Silver'
                                                  ELSE 'Bronze'
                                              END,
                                              TotalOrders = ISNULL(TotalOrders, 0) + 1
                                              WHERE CusID = @CusID";

                            using (SqlCommand cmdCus = new SqlCommand(updateCusOrder, conn, transaction))
                            {
                                cmdCus.Parameters.AddWithValue("@CusID", cusID);
                                cmdCus.ExecuteNonQuery();
                            }

                            if (earnedCommission > 0)
                            {
                                string updateSalary = @"UPDATE Employees
                                                SET Salary = ISNULL(Salary, 0) + @EarnedC
                                                WHERE EmID = @EmID";
                                using (SqlCommand cmdEm = new SqlCommand(updateSalary, conn, transaction))
                                {
                                    cmdEm.Parameters.AddWithValue("@EarnedC", earnedCommission);
                                    cmdEm.Parameters.AddWithValue("@EmID", UserSession.EmployeeID);
                                    cmdEm.ExecuteNonQuery();
                                }
                            }
                        }

                        transaction.Commit();
                        MessageBox.Show("Payment completed successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        cartTable.Clear();
                        txtCustomer.Clear();
                        txtPhoneCus.Clear();
                        CalculateTotal();
                        LoadCatelog("");
                    }
                    catch (Exception ex)
                    {
                        transaction.Rollback();
                        MessageBox.Show("Payment error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            cartTable.Clear();
            CalculateTotal();
            rdoCash.Checked = false;
            rdoBank.Checked = false;
            chkCompleted.Checked = false;
            txtCustomer.Clear();
            txtPhoneCus.Clear();

            MessageBox.Show("Transaction cancelled and cart cleared!", "Notice", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void rdoCash_CheckedChanged(object sender, EventArgs e)
        {
            if (rdoCash.Checked)
            {
                picQR.Visible = false;
                picQR.Image = null;
            }
        }

        private void rdoBank_CheckedChanged(object sender, EventArgs e)
        {
            if (rdoBank.Checked)
            {
                picQR.Visible = true;
                picQR.Image = BH03167_Tran_Ngoc_Long_PCP_ASM1.Properties.Resources.QRCode;
            }
            else
            {
                picQR.Visible = false;
                picQR.Image = null;
            }
        }

        private void dgvProduct_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == System.Windows.Forms.Keys.Delete && dgvProduct.SelectedRows.Count > 0)
            {
                DialogResult dr = MessageBox.Show("Do you want to remove this game from shopping cart?", "Question", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (dr == DialogResult.Yes)
                {
                    foreach (DataGridViewRow row in dgvProduct.SelectedRows)
                    {
                        if (!row.IsNewRow)
                        {
                            dgvProduct.Rows.Remove(row);
                        }
                    }

                    CalculateTotal();
                }
            }
        }

        private void txtSearch_Enter(object sender, EventArgs e)
        {
            if (txtSearch.Text == "Search")
            {
                txtSearch.Text = "";
                txtSearch.ForeColor = Color.Black;
            }
        }

        private void txtSearch_Leave(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtSearch.Text))
            {
                txtSearch.Text = "Search";
                txtSearch.ForeColor = Color.Gray;
            }
        }

        private string GetSearchKeyword()
        {
            if (txtSearch.ForeColor == Color.Gray && txtSearch.Text == "Search")
            {
                return "";
            }
            return txtSearch.Text.Trim();
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            LoadCatelog(GetSearchKeyword());
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(GetSearchKeyword()))
            {
                LoadCatelog("");
            }
        }

        private void txtSearch_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == System.Windows.Forms.Keys.Enter)
            {
                LoadCatelog(GetSearchKeyword());
                e.SuppressKeyPress = true;
            }
        }

        private void label10_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private bool isAutoFilling = false;
        private void txtCustomer_Leave(object sender, EventArgs e)
        {
            if (isAutoFilling) return;
            string name = txtCustomer.Text.Trim();
            if (string.IsNullOrEmpty(name)) return;

            using (SqlConnection conn = DatabaseConnection.GetConnection())
            {
                conn.Open();
                string sql = "SELECT TOP 1 Phone FROM Customers WHERE CusName = @Name";
                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@Name", name);
                    object phone = cmd.ExecuteScalar();
                    if (phone != null && phone != DBNull.Value)
                    {
                        isAutoFilling = true;
                        txtPhoneCus.Text = phone.ToString();
                        isAutoFilling = false;
                    }
                }
            }
        }

        private void txtPhoneCus_Leave(object sender, EventArgs e)
        {
            if (isAutoFilling) return;
            string phone = txtPhoneCus.Text.Trim();
            if (string.IsNullOrEmpty(phone)) return;

            using (SqlConnection conn = DatabaseConnection.GetConnection())
            {
                conn.Open();
                string sql = "SELECT TOP 1 CusName FROM Customers WHERE Phone = @Phone";
                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@Phone", phone);
                    object name = cmd.ExecuteScalar();
                    if (name != null && name != DBNull.Value)
                    {
                        isAutoFilling = true;
                        txtCustomer.Text = name.ToString();
                        isAutoFilling = false;
                    }
                }
            }
        }
    }
}