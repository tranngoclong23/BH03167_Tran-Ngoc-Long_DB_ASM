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
    public partial class Keys : UserControl
    {
        private int selectedKeyID = 0;
        public Keys()
        {
            InitializeComponent();
            LoadCombos();
            LoadKeys();
        }

        private void LoadCombos()
        {
            try
            {
                string qGame = "SELECT GameID, GameName FROM Games";
                cboSelectGame.DataSource = DatabaseConnection.ExecuteQuery(qGame);
                cboSelectGame.DisplayMember = "GameName";
                cboSelectGame.ValueMember = "GameID";

                string qPlat = "SELECT PlatID, PlatName FROM Platforms";
                DataTable dtPlat = DatabaseConnection.ExecuteQuery(qPlat);
                DataRow allPlat = dtPlat.NewRow();
                allPlat["PlatID"] = 0;
                allPlat["PlatName"] = "-- All Platforms --";
                dtPlat.Rows.InsertAt(allPlat, 0);

                cboPlatform.DataSource = dtPlat;
                cboPlatform.DisplayMember = "PlatName";
                cboPlatform.ValueMember = "PlatID";

                cboStatus.Items.Clear();
                cboStatus.Items.Add("All Status");
                cboStatus.Items.Add("Available");
                cboStatus.Items.Add("Sold");
                cboStatus.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading combos: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadKeys()
        {
            string query = @"SELECT k.KeyID, g.GameName, p.PlatName, k.KeyCode, k.KeyStatus
                            FROM KeyGame k
                            JOIN Games g ON k.GameID = g.GameID
                            JOIN PlatformGame pg ON g.GameID = pg.GameID
                            JOIN Platforms p ON pg.PlatID = p.PlatID";
            dgvKeyGame.DataSource = DatabaseConnection.ExecuteQuery(query);
        }

        private void ClearFields()
        {
            selectedKeyID = 0;
            txtKeyCode.Clear();
            rdoAvailable.Checked = true;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtKeyCode.Text) || cboSelectGame.SelectedValue == null)
            {
                MessageBox.Show("Please select a game and enter the key code!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string status = rdoAvailable.Checked ? "Available" : "Sold";
            string query = "INSERT INTO KeyGame(KeyCode, KeyStatus, GameID) VALUES (@Code, @Status, @GameID)";

            SqlParameter[] p =
            {
                new SqlParameter("@Code", txtKeyCode.Text.Trim()),
                new SqlParameter("@Status", status),
                new SqlParameter("@GameID", cboSelectGame.SelectedValue)
            };

            try
            {
                DatabaseConnection.ExecuteNonQuery(query, p);
                MessageBox.Show("Activation key added successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadKeys();
                ClearFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error adding key: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (selectedKeyID == 0)
            {
                MessageBox.Show("Please select a key from the table to edit!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrEmpty(txtKeyCode.Text.Trim()) || cboSelectGame.SelectedValue == null)
            {
                MessageBox.Show("Please select a game and enter the key code!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string status = rdoAvailable.Checked ? "Available" : "Sold";
            string query = "UPDATE KeyGame SET KeyCode = @Code, KeyStatus = @Status, GameID = @GameID WHERE KeyID = @KeyID";
            SqlParameter[] p =
            {
                new SqlParameter("@Code", txtKeyCode.Text.Trim()),
                new SqlParameter("@Status", status),
                new SqlParameter("@GameID", cboSelectGame.SelectedValue),
                new SqlParameter("@KeyID", selectedKeyID)
            };

            try
            {
                DatabaseConnection.ExecuteNonQuery(query, p);
                MessageBox.Show("Activation key updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadKeys();
                ClearFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error updating key: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (selectedKeyID == 0)
            {
                MessageBox.Show("Please select a key to delete!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string query = "DELETE FROM KeyGame WHERE KeyID = @KeyID";
            SqlParameter[] p = { new SqlParameter("@KeyID", selectedKeyID) };

            try
            {
                DatabaseConnection.ExecuteNonQuery(query, p);
                MessageBox.Show("Activation key deleted successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadKeys();
                ClearFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error deleting key: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            string keyword = txtSearch.Text.Trim();
            string query = @"SELECT k.KeyID, g.GameName, p.PlatName, k.KeyCode, k.KeyStatus
                            FROM KeyGame k
                            JOIN Games g ON k.GameID = g.GameID
                            LEFT JOIN PlatformGame pg ON pg.GameID = g.GameID
                            LEFT JOIN Platforms p ON pg.PlatID = p.PlatID
                            WHERE (k.KeyCode LIKE @Keyword OR g.GameName LIKE @Keyword)";

            var sqlParams = new System.Collections.Generic.List<SqlParameter>();
            sqlParams.Add(new SqlParameter("@Keyword", "%" + keyword + "%"));

            if (cboPlatform.SelectedValue != null && int.TryParse(cboPlatform.SelectedValue.ToString(), out int platID) && platID > 0)
            {
                query += " AND pg.PlatID = @PlatID";
                sqlParams.Add(new SqlParameter("@PlatID", platID));
            }

            if (cboStatus.SelectedItem != null && cboStatus.SelectedItem.ToString() != "All Status")
            {
                query += " AND k.KeyStatus = @Status";
                sqlParams.Add(new SqlParameter("@Status", cboStatus.SelectedItem.ToString()));
            }

            dgvKeyGame.DataSource = DatabaseConnection.ExecuteQuery(query, sqlParams.ToArray());
        }

        private void dgvKeyGame_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvKeyGame.Rows[e.RowIndex];
                selectedKeyID = Convert.ToInt32(row.Cells["KeyID"].Value);
                txtKeyCode.Text = row.Cells["KeyCode"].Value.ToString();

                string status = row.Cells["KeyStatus"].Value.ToString();
                if (status == "Available")
                    rdoAvailable.Checked = true;
                else
                    rdoSold.Checked = true;

                string gameName = row.Cells["GameName"].Value.ToString();
                cboSelectGame.Text = gameName;
            }
        }
    }
}
