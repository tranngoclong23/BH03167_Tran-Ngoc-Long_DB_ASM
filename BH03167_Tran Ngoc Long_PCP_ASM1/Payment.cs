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
            txtEmID.Text = UserSession.EmployeeID.ToString();
            txtEmName.Text = UserSession.EmployeeName.ToString();
        }

        private void InitCart()
        {
            cartTable = new DataTable();
            cartTable.Columns.Add("GameID", typeof(int));
            cartTable.Columns.Add("GameTitle", typeof(string));
            cartTable.Columns.Add("UnitPrice", typeof(decimal));
            cartTable.Columns.Add("KeyID", typeof(int));
            cartTable.Columns.Add("KeyCode", typeof(string));

            dgvProduct.DataSource = cartTable;
        }

        private void LoadCatelog(string keyword)
        {
            flpGames.Controls.Clear();
            string query = @"SELECT g.GameID, g.GameName, g.BasePrice, g.DiscountPercent
                            FROM Games g
                            WHERE EXISTS (SELECT 1 FROM KeyGame k WHERE k.GameID = g.GameID AND k.KeyStatus = 'Available')";
            if (!string.IsNullOrEmpty(keyword))
            {
                query += " AND g.GameName LIKE N'%" + keyword + "%'";
            }
            DataTable dt = DatabaseConnection.ExecuteQuery(query);

            foreach (DataRow row in dt.Rows)
            {
                Button btnGame = new Button();
                btnGame.Width = 120;
                btnGame.Height = 80;
                decimal finalPrice = Convert.ToDecimal(row["BasePrice"]) * (1 - Convert.ToDecimal(row["DiscountPercent"]) / 100);
                btnGame.Text = $"{row["GameName"]}\n{finalPrice:N0} VND";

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

            string query = @"SELECT TOP 1 KeyID, KeyCode FROM KeyGame WHERE GameID = " + gameID + " AND KeyStatus = 'Available' ORDER BY NEWID()";

            DataTable dtKey = DatabaseConnection.ExecuteQuery(query);

            if (dtKey.Rows.Count > 0)
            {
                DataRow keyRow = dtKey.Rows[0];
                int keyID = Convert.ToInt32(keyRow["KeyID"]);
                string keyCode = keyRow["KeyCode"].ToString();
                string gameTitle = gameRow["GameName"].ToString();
                decimal finalPrice = Convert.ToDecimal(gameRow["BasePrice"]) * (1 - Convert.ToDecimal(gameRow["DiscountPercent"]) / 100);

                cartTable.Rows.Add(gameID, gameTitle, finalPrice, keyID, keyCode);

                CalculateTotal();
            }
            else
            {
                MessageBox.Show("This game is out of keys!", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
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

        }

        private void btnComplete_Click(object sender, EventArgs e)
        {
            if (cartTable.Rows.Count == 0)
            {
                MessageBox.Show("The shopping cart is empty!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string customerInput = txtCustomer.Text.Trim();
            if (string.IsNullOrEmpty(customerInput))
            {
                MessageBox.Show("Please enter customer name or phone!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string payMethod = rdoCash.Checked ? "Cash" : (rdoBank.Checked ? "Bank Tranfer" : "Other");
            string status = chkCompleted.Checked ? "Completed" : "Pending";
            decimal totalAmount = Convert.ToDecimal(txtTotalAmount.Text.Replace(".", "").Replace(",", ""));

            decimal commissionRate = 0.06m;
            decimal earnedCommission = (status == "Completed") ? (totalAmount * commissionRate) : 0;

            using (SqlConnection conn = DatabaseConnection.GetConnection())
            {
                conn.Open();

                int cusID = 0;
                string findCus = "SELECT CusID FROM Customers WHERE Phone = @Input OR CusName = @Input";
                using (SqlCommand cmdFind = new SqlCommand(findCus, conn))
                {
                    cmdFind.Parameters.AddWithValue("@Input", customerInput);
                    object result = cmdFind.ExecuteScalar();
                    if (result != null)
                    {
                        cusID = Convert.ToInt32(result);
                    }
                }
                if (cusID == 0)
                {
                    string insertCus = @"INSERT INTO Customers (CusName, Phone, TotalOrders, RewardPoints, RankLevel)
                            VALUES (@Name, @Phone, 0, 0, @Tier)";
                    using (SqlCommand cmdInsert = new SqlCommand(insertCus, conn))
                    {
                        bool isPhone = long.TryParse(customerInput, out _);
                        cmdInsert.Parameters.AddWithValue("@Phone", isPhone ? customerInput : "");
                        cmdInsert.Parameters.AddWithValue("@Name", isPhone ? "Retail Customer" : customerInput);
                        cusID = Convert.ToInt32(cmdInsert.ExecuteScalar());
                    }
                }

                SqlTransaction transaction = conn.BeginTransaction();
                try
                {
                    //them vao Order
                    string insertOrder = @"INSERT INTO Orders (OrderDate, TotalAmount, PaymentStatus, PaymentMethod, CusID, EmID, Commission) 
                                           VALUES (GETDATE(), @Total, @Status, @Method, @CusID, @EmID, @Commission);
                                           SELECT SCOPE_IDENTITY();";
                    SqlCommand cmdOrder = new SqlCommand(insertOrder, conn, transaction);
                    cmdOrder.Parameters.AddWithValue("@Total", totalAmount);
                    cmdOrder.Parameters.AddWithValue("@Status", status);
                    cmdOrder.Parameters.AddWithValue("@Method", payMethod);
                    cmdOrder.Parameters.AddWithValue("@CusID", cusID);
                    cmdOrder.Parameters.AddWithValue("@EmID", UserSession.EmployeeID);
                    cmdOrder.Parameters.AddWithValue("@Commission", earnedCommission);

                    int orderID = Convert.ToInt32(cmdOrder.ExecuteScalar());

                    //them vao oderdetails va update key status
                    foreach(DataRow row in cartTable.Rows)
                    {
                        string insertDetails = @"INSERT INTO OrderDetails (UnitPrice, OrderID, GameID, KeyID) 
                                                VALUES (@Price, @OrderID, @GameID, @KeyID)";
                        SqlCommand cmdDetail = new SqlCommand(insertDetails, conn, transaction);
                        cmdDetail.Parameters.AddWithValue("@Price", row["UnitPrice"]);
                        cmdDetail.Parameters.AddWithValue("@OrderID", orderID);
                        cmdDetail.Parameters.AddWithValue("@GameID", row["GameID"]);
                        cmdDetail.Parameters.AddWithValue("@KeyID", row["KeyID"]);
                        cmdDetail.ExecuteNonQuery();

                        string updateKey = "UPDATE KeyGame SET KeyStatus = 'Sold' WHERE KeyID = @KeyID";
                        SqlCommand cmdKey = new SqlCommand(updateKey, conn, transaction);
                        cmdKey.Parameters.AddWithValue("@KeyID", row["KeyID"]);
                        cmdKey.ExecuteNonQuery();
                    }
                    if (status == "Completed")
                    {
                        string updateCusOrder = @"UPDATE Customers
                                                SET TotalOrders = TotalOders + 1,
                                                    RankLevel = CASE
                                                        WHEN TotalOders + >= 20 THEN 'Platinum'
                                                        WHEN TotalOders + >= 10 THEN 'Gold'
                                                        WHEN TotalOders + >= 4 THEN 'Silver'
                                                        ELSE 'Bronze'
                                                    END
                                                WHERE CusID = @CusID";
                        SqlCommand cmdCus = new SqlCommand(updateCusOrder, conn, transaction);
                        cmdCus.Parameters.AddWithValue("@CusID", cusID);
                        cmdCus.ExecuteNonQuery();

                        if (earnedCommission > 0)
                        {
                            string updateSalary = @"UPDATE Employees
                                                  SET Salary = ISNULL(Salary, 0) + @EarnedC
                                                  WHERE EmID = @EmID";
                            SqlCommand cmdEm = new SqlCommand(updateSalary, conn, transaction);
                            cmdEm.Parameters.AddWithValue("@EarnedC", earnedCommission);
                            cmdEm.Parameters.AddWithValue("@EmID", UserSession.EmployeeID);
                            cmdEm.ExecuteNonQuery();
                        }
                    }

                    transaction.Commit();
                    MessageBox.Show("Payment completed successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    cartTable.Clear();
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

        private void btnCancel_Click(object sender, EventArgs e)
        {
            cartTable.Clear();
            CalculateTotal();
            rdoCash.Checked = false;
            rdoBank.Checked = false;
            chkCompleted.Checked = false;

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

        private void btnSearch_Click(object sender, EventArgs e)
        {
            LoadCatelog(txtSearch.Text.Trim());
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtSearch.Text.Trim()))
            {
                LoadCatelog("");
            }
        }

        private void txtSearch_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == System.Windows.Forms.Keys.Enter)
            {
                LoadCatelog(txtSearch.Text.Trim());
                e.SuppressKeyPress = true;
            }
        }
    }
}