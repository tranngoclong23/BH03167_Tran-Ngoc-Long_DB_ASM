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

        private void LoadKeys(string whereClause = "", SqlParameter[] parameters = null)
        {
            string query = @"SELECT k.KeyID, k.GameID, g.GameName, k.PlatID, p.PlatName, k.KeyCode, k.KeyStatus, pg.Status AS SaleStatus
                            FROM KeyGame k
                            JOIN Games g ON k.GameID = g.GameID
                            JOIN Platforms p ON k.PlatID = p.PlatID
                            LEFT JOIN PlatformGame pg ON k.GameID = pg.GameID AND k.PlatID = pg.PlatID";
            if (!string.IsNullOrEmpty(whereClause))
            {
                query += " WHERE " + whereClause;
            }
            dgvKeyGame.DataSource = DatabaseConnection.ExecuteQuery(query, parameters);
            if (dgvKeyGame.Columns["GameID"] != null)
                dgvKeyGame.Columns["GameID"].Visible = false;
            if (dgvKeyGame.Columns["PlatID"] != null)
                dgvKeyGame.Columns["PlatID"].Visible = false;
        }

        private void ClearFields()
        {
            selectedKeyID = 0;
            txtKeyCode.Clear();
            rdoAvailable.Checked = true;
            if (cboPlatform.Items.Count > 0)
            {
                cboPlatform.SelectedIndex = 0;
            }
        }

        private bool TryGetKeyInputs(out int gameID, out int platID, out string keyCode, out string status)
        {
            gameID = 0;
            platID = 0;
            keyCode = txtKeyCode.Text.Trim();
            status = rdoAvailable.Checked ? "Available" : "Sold";

            if (cboSelectGame.SelectedValue == null || !int.TryParse(cboSelectGame.SelectedValue.ToString(), out gameID) || gameID <= 0)
            {
                MessageBox.Show("Please select a valid game!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (cboPlatform.SelectedValue == null || !int.TryParse(cboPlatform.SelectedValue.ToString(), out platID) || platID <= 0)
            {
                MessageBox.Show("Please select a specific platform (not '-- All Platforms --')!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (string.IsNullOrEmpty(keyCode))
            {
                MessageBox.Show("Please enter the key code!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            string checkPlatGame = "SELECT COUNT(*) FROM PlatformGame WHERE GameID = @GameID AND PlatID = @PlatID";
            SqlParameter[] checkParams =
            {
                new SqlParameter("@GameID", gameID),
                new SqlParameter("@PlatID", platID)
            };
            object countObj = DatabaseConnection.ExecuteScalar(checkPlatGame, checkParams);
            if (countObj == null || Convert.ToInt32(countObj) == 0)
            {
                MessageBox.Show($"\"{cboSelectGame.Text}\" is not configured on platform \"{cboPlatform.Text}\". Please add it in Games first!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            return true;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (!TryGetKeyInputs(out int gameID, out int platID, out string keyCode, out string status))
            {
                return;
            }

            string query = "INSERT INTO KeyGame(KeyCode, KeyStatus, GameID, PlatID) VALUES (@Code, @Status, @GameID, @PlatID)";

            SqlParameter[] p =
            {
                new SqlParameter("@Code", keyCode),
                new SqlParameter("@Status", status),
                new SqlParameter("@GameID", gameID),
                new SqlParameter("@PlatID", platID)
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

            if (!TryGetKeyInputs(out int gameID, out int platID, out string keyCode, out string status))
            {
                return;
            }

            string query = "UPDATE KeyGame SET KeyCode = @Code, KeyStatus = @Status, GameID = @GameID, PlatID = @PlatID WHERE KeyID = @KeyID";
            SqlParameter[] p =
            {
                new SqlParameter("@Code", keyCode),
                new SqlParameter("@Status", status),
                new SqlParameter("@GameID", gameID),
                new SqlParameter("@PlatID", platID),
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
            string whereClause = "(k.KeyCode LIKE @Keyword OR g.GameName LIKE @Keyword)";

            var sqlParams = new List<SqlParameter>
            {
                new SqlParameter("@Keyword", "%" + keyword + "%")
            };

            if (cboPlatform.SelectedValue != null && int.TryParse(cboPlatform.SelectedValue.ToString(), out int platID) && platID > 0)
            {
                whereClause += " AND k.PlatID = @PlatID";
                sqlParams.Add(new SqlParameter("@PlatID", platID));
            }

            if (cboStatus.SelectedItem != null && cboStatus.SelectedItem.ToString() != "All Status")
            {
                whereClause += " AND k.KeyStatus = @Status";
                sqlParams.Add(new SqlParameter("@Status", cboStatus.SelectedItem.ToString()));
            }

            LoadKeys(whereClause, sqlParams.ToArray());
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

                if (row.Cells["GameID"]?.Value != null && row.Cells["GameID"].Value != DBNull.Value)
                {
                    cboSelectGame.SelectedValue = row.Cells["GameID"].Value;
                }
                if (row.Cells["PlatID"]?.Value != null && row.Cells["PlatID"].Value != DBNull.Value)
                {
                    cboPlatform.SelectedValue = row.Cells["PlatID"].Value;
                }
            }
        }
    }
}
