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
    public partial class Customers : UserControl
    {
        private int selectCusID = 0;
        public Customers()
        {
            InitializeComponent();
            LoadTierCombos();
            LoadCustomer();
        }

        private void LoadTierCombos()
        {
            try
            {
                cboTier.Items.Clear();
                cboTier.Items.Add("All Tiers");
                cboTier.Items.Add("Bronze");
                cboTier.Items.Add("Silver");
                cboTier.Items.Add("Gold");
                cboTier.Items.Add("Platinum");
                cboTier.Items.Add("Diamond");
                cboTier.SelectedIndex = 0;

                cboMembership.Items.Clear();
                cboMembership.Items.Add("Bronze");
                cboMembership.Items.Add("Silver");
                cboMembership.Items.Add("Gold");
                cboMembership.Items.Add("Platinum");
                cboMembership.Items.Add("Diamond");
                cboMembership.SelectedIndex = 0;
            }
            catch (Exception e)
            {
                MessageBox.Show("Error loading tier data: " + e.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadCustomer()
        {
            string query = "SELECT CusID, CusName, Phone, Email, TotalOrders, RewardPoints, RankLevel FROM Customers";
            dgvCustomers.DataSource = DatabaseConnection.ExecuteQuery(query);
        }

        private void ClearFields()
        {
            selectCusID = 0;
            txtCusID.Clear();
            txtCusName.Clear();
            txtPhone.Clear();
            txtEmail.Clear();
            txtTotalOrder.Clear();
            txtRewardPoints.Clear();
            cboMembership.SelectedIndex = 0;
            txtSearch.Clear();
            cboTier.SelectedIndex = 0;
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            string keyword = txtSearch.Text.Trim();
            string query = @"SELECT CusID, CusName, Phone, Email, TotalOrders, RewardPoints, RankLevel FROM Customers WHERE Phone LIKE @Keyword";
                       
            var sqlParams = new System.Collections.Generic.List<SqlParameter>();
            sqlParams.Add(new SqlParameter("@Keyword", "%" + keyword + "%"));
            if (cboTier.SelectedItem != null && cboTier.SelectedItem.ToString() != "All Tiers")
            {
                query += " AND RankLevel = @Tier";
                sqlParams.Add(new SqlParameter("@Tier", cboTier.SelectedItem.ToString()));
            }
            dgvCustomers.DataSource = DatabaseConnection.ExecuteQuery(query, sqlParams.ToArray());
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtCusName.Text) || string.IsNullOrEmpty(txtPhone.Text))
            {
                MessageBox.Show("Please enter full name and phone number!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string membership = cboMembership.SelectedItem?.ToString() ?? "Bronze";
            string query = @"INSERT INTO Customers (CusName, Phone, Email, TotalOrders, RewardPoints, RankLevel)
                            VALUES (@Name, @Phone, @Email, 0, 0, @Tier)";
            SqlParameter[] p =
            {
                new SqlParameter("@Name", txtCusName.Text.Trim()),
                new SqlParameter("@Phone", txtPhone.Text.Trim()),
                new SqlParameter("@Email", txtEmail.Text.Trim()),
                new SqlParameter("@Tier", membership)
            };

            try
            {
                DatabaseConnection.ExecuteNonQuery(query, p);
                MessageBox.Show("Customer added successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadCustomer();
                ClearFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error adding customer: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (selectCusID == 0)
            {
                MessageBox.Show("Please select a customer from the table to edit!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            
            string membership = cboMembership.SelectedItem?.ToString() ?? "Bronze";
            string query = @"UPDATE Customers
                            SET CusName = @Name, Phone = @Phone, Email = @Email, RankLevel = @Tier
                            WHERE CusID = @ID";

            SqlParameter[] p =
            {
                new SqlParameter("@Name", txtCusName.Text.Trim()),
                new SqlParameter("@Phone", txtPhone.Text.Trim()),
                new SqlParameter("@Email", txtEmail.Text.Trim()),
                new SqlParameter("@Tier", membership),
                new SqlParameter("@ID", selectCusID)
            };

            try
            {
                DatabaseConnection.ExecuteNonQuery(query, p);
                MessageBox.Show("Customer updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadCustomer();
                ClearFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error updating customer: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (selectCusID == 0)
            {
                MessageBox.Show("Please select a customer from the table to delete!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string query = @"DELETE FROM Customers
                            WHERE CusID = @ID";
            SqlParameter[] p = { new SqlParameter("@ID", selectCusID) };

            try
            {
                DatabaseConnection.ExecuteNonQuery(query, p);
                MessageBox.Show("Customer deleted successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadCustomer();
                ClearFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error deleting customer: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearFields();
            LoadCustomer();
        }

        private void dgvCustomers_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvCustomers.Rows[e.RowIndex];
                selectCusID = Convert.ToInt32(row.Cells["CusID"].Value);
                txtCusID.Text = selectCusID.ToString();
                txtCusName.Text = row.Cells["CusName"].Value.ToString();
                txtPhone.Text = row.Cells["Phone"].Value?.ToString() ?? "";
                txtEmail.Text = row.Cells["Email"].Value?.ToString() ?? "";
                txtTotalOrder.Text = row.Cells["TotalOrders"].Value?.ToString() ?? "0";
                txtRewardPoints.Text = row.Cells["RewardPoints"].Value?.ToString() ?? "0";
                string tier = row.Cells["RankLevel"].Value?.ToString() ?? "Bronze";
                cboMembership.Text = tier;
            }
        }
    }
}
