using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BH03167_Tran_Ngoc_Long_PCP_ASM1
{
    public partial class Games : UserControl
    {
        private string imagePath = "";
        private int selectedGameID = 0;
        private int selectedPlatID = 0;
        private string selectedStatus = "Active";
        public Games()
        {
            InitializeComponent();
            LoadCombos();
            LoadGame();
        }

        private void LoadCombos()
        {
            string qPlat = "SELECT PlatID, PlatName FROM Platforms";
            DataTable dtPlatInput = DatabaseConnection.ExecuteQuery(qPlat);
            cboPlatInput.DataSource = dtPlatInput;
            cboPlatInput.DisplayMember = "PlatName";
            cboPlatInput.ValueMember = "PlatID";

            DataTable dtPlatSearch = dtPlatInput.Copy();
            DataRow allPlat = dtPlatSearch.NewRow();
            allPlat["PlatID"] = 0;
            allPlat["PlatName"] = "-- All Platforms --";
            dtPlatSearch.Rows.InsertAt(allPlat, 0);
            cboPlatSearch.DataSource = dtPlatSearch;
            cboPlatSearch.DisplayMember = "PlatName";
            cboPlatSearch.ValueMember = "PlatID";

            string qCate = "SELECT CateID, CateName FROM Categories";
            cboGener.DataSource = DatabaseConnection.ExecuteQuery(qCate);
            cboGener.DisplayMember = "CateName";
            cboGener.ValueMember = "CateID";

            cboStatusSearch.Items.Clear();
            cboStatusSearch.Items.Add("All Status");
            cboStatusSearch.Items.Add("Active");
            cboStatusSearch.Items.Add("Inactive");
            cboStatusSearch.SelectedIndex = 0;
        }

        private void LoadGame(string whereClause = "", SqlParameter[] parameters = null)
        {
            string query = @"SELECT g.GameID, g.GameName, p.PlatID, p.PlatName, g.BasePrice, 
                            (SELECT COUNT(*) FROM KeyGame k WHERE k.GameID = g.GameID AND k.PlatID = pg.PlatID AND k.KeyStatus = 'Available') AS InStock,
                            pg.Status, cg.CateID, g.DiscountPercent, g.GameDescription, g.GameImage, p.Status
                            FROM Games g
                            LEFT JOIN PlatformGame pg ON g.GameID = pg.GameID
                            LEFT JOIN Platforms p ON pg.PlatID = p.PlatID
                            LEFT JOIN CategoryGame cg ON g.GameID = cg.GameID";
            if (!string.IsNullOrEmpty(whereClause))
            {
                query += " WHERE " + whereClause;
            }
            dgvGames.DataSource = DatabaseConnection.ExecuteQuery(query, parameters);
            if (dgvGames.Columns["PlatID"] != null)
                dgvGames.Columns["PlatID"].Visible = false;
            if (dgvGames.Columns["CateID"] != null)
                dgvGames.Columns["CateID"].Visible = false;
        }

        private void ClearFields()
        {
            selectedGameID = 0;
            selectedPlatID = 0;
            selectedStatus = "Active";
            txtGameID.Clear();
            txtGameTitle.Clear();
            txtPrice.Clear();
            txtDiscount.Text = "0";
            txtDescription.Clear();
            rdoActive.Checked = true;
            btnDelete.Text = "Inactive";
            if (pbGame.Image != null)
            {
                pbGame.Image.Dispose();
                pbGame.Image = null;
            }
            imagePath = string.Empty;
            txtSearch.Clear();
            if (cboPlatSearch.Items.Count > 0)
            {
                cboPlatSearch.SelectedIndex = 0;
            }
            if (cboStatusSearch.Items.Count > 0)
            {
                cboStatusSearch.SelectedIndex = 0;
            }
        }

        private bool TryParseGameInputs(out string gameName, out decimal basePrice, out int discountPercent)
        {
            gameName = txtGameTitle.Text.Trim();
            basePrice = 0;
            discountPercent = 0;

            string priceText = txtPrice.Text.Trim().Replace(".", "").Replace(",", "");
            if (string.IsNullOrEmpty(gameName) || string.IsNullOrEmpty(priceText))
            {
                MessageBox.Show("Please enter Game Title and Unit Price!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (!decimal.TryParse(priceText, out basePrice) || basePrice < 0)
            {
                MessageBox.Show("Please enter a valid Unit Price!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            string discountText = txtDiscount.Text.Trim();
            if (!string.IsNullOrEmpty(discountText))
            {
                if (!int.TryParse(discountText, out discountPercent) || discountPercent < 0 || discountPercent > 100)
                {
                    MessageBox.Show("Discount (%) must be a whole number from 0 to 100!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return false;
                }
            }

            return true;
        }

        private string GetSelectedStatus()
        {
            return rdoActive.Checked ? "Active" : "Inactive";
        }

        private void InsertCategoryRelation(SqlConnection conn, SqlTransaction transaction, int gameID)
        {
            if (cboGener.SelectedValue != null && cboGener.SelectedValue != DBNull.Value)
            {
                string insertCate = "INSERT INTO CategoryGame (GameID, CateID) VALUES (@GameID, @CateID)";
                using (SqlCommand cmdCate = new SqlCommand(insertCate, conn, transaction))
                {
                    cmdCate.Parameters.AddWithValue("@GameID", gameID);
                    cmdCate.Parameters.AddWithValue("@CateID", cboGener.SelectedValue);
                    cmdCate.ExecuteNonQuery();
                }
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            ClearFields();
            LoadGame();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (!TryParseGameInputs(out string gameName, out decimal basePrice, out int discountPercent))
            {
                return;
            }

            if (cboPlatInput.SelectedValue == null || !int.TryParse(cboPlatInput.SelectedValue.ToString(), out int platID))
            {
                MessageBox.Show("Please select a Platform!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string status = GetSelectedStatus();

            using (SqlConnection conn = DatabaseConnection.GetConnection())
            {
                conn.Open();

                using (SqlTransaction transaction = conn.BeginTransaction())
                {
                    try
                    {
                        int targetGameID = 0;
                        using (SqlCommand cmdFindGame = new SqlCommand("SELECT TOP 1 GameID FROM Games WHERE LOWER(GameName) = LOWER(@Name)", conn, transaction))
                        {
                            cmdFindGame.Parameters.AddWithValue("@Name", gameName);
                            object existingId = cmdFindGame.ExecuteScalar();
                            if (existingId != null && existingId != DBNull.Value)
                            {
                                targetGameID = Convert.ToInt32(existingId);
                            }
                        }

                        if (targetGameID == 0)
                        {
                            string query = @"INSERT INTO Games (GameName, GameDescription, BasePrice, DiscountPercent, GameImage, ReleaseDate, Publisher)
                                     VALUES (@Name, @Desc, @Price, @Discount, @Image, GETDATE(), 'Standard Publisher');
                                     SELECT SCOPE_IDENTITY();";

                            using (SqlCommand cmdGame = new SqlCommand(query, conn, transaction))
                            {
                                cmdGame.Parameters.AddWithValue("@Name", gameName);
                                cmdGame.Parameters.AddWithValue("@Desc", txtDescription.Text.Trim());
                                cmdGame.Parameters.AddWithValue("@Price", basePrice);
                                cmdGame.Parameters.AddWithValue("@Discount", discountPercent);

                                if (string.IsNullOrEmpty(imagePath))
                                    cmdGame.Parameters.AddWithValue("@Image", DBNull.Value);
                                else
                                    cmdGame.Parameters.AddWithValue("@Image", imagePath);

                                object scalarId = cmdGame.ExecuteScalar();
                                if (scalarId == null || scalarId == DBNull.Value)
                                {
                                    throw new Exception("Failed to retrieve the new Game ID.");
                                }

                                targetGameID = Convert.ToInt32(scalarId);
                            }

                            InsertCategoryRelation(conn, transaction, targetGameID);
                        }
                        else
                        {
                            string checkPlatSql = "SELECT COUNT(*) FROM PlatformGame WHERE GameID = @GameID AND PlatID = @PlatID";
                            using (SqlCommand cmdCheck = new SqlCommand(checkPlatSql, conn, transaction))
                            {
                                cmdCheck.Parameters.AddWithValue("@GameID", targetGameID);
                                cmdCheck.Parameters.AddWithValue("@PlatID", platID);
                                if (Convert.ToInt32(cmdCheck.ExecuteScalar()) > 0)
                                {
                                    transaction.Rollback();
                                    MessageBox.Show("This game already exists on the selected platform!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                    return;
                                }
                            }
                        }

                        string insertPlat = "INSERT INTO PlatformGame (PlatID, GameID, Status) VALUES (@PlatID, @GameID, @Status)";
                        using (SqlCommand cmdPlat = new SqlCommand(insertPlat, conn, transaction))
                        {
                            cmdPlat.Parameters.AddWithValue("@PlatID", platID);
                            cmdPlat.Parameters.AddWithValue("@GameID", targetGameID);
                            cmdPlat.Parameters.AddWithValue("@Status", status);
                            cmdPlat.ExecuteNonQuery();
                        }

                        transaction.Commit();
                        MessageBox.Show("Game platform entry added successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadGame();
                        ClearFields();
                    }
                    catch (Exception ex)
                    {
                        transaction.Rollback();
                        MessageBox.Show("Error adding game: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtGameID.Text.Trim(), out int gameID))
            {
                MessageBox.Show("Please select a game from the table to edit!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!TryParseGameInputs(out string gameName, out decimal basePrice, out int discountPercent))
            {
                return;
            }

            if (cboPlatInput.SelectedValue == null || !int.TryParse(cboPlatInput.SelectedValue.ToString(), out int newPlatID))
            {
                MessageBox.Show("Please select a Platform!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string status = GetSelectedStatus();

            using (SqlConnection conn = DatabaseConnection.GetConnection())
            {
                conn.Open();
                using (SqlTransaction transaction = conn.BeginTransaction())
                {
                    try
                    {
                        string query = @"UPDATE Games
                                SET GameName = @Name, GameDescription = @Desc, BasePrice = @Price, DiscountPercent = @Discount, GameImage = @Image
                                WHERE GameID = @ID";
                        using (SqlCommand cmdEdit = new SqlCommand(query, conn, transaction))
                        {
                            cmdEdit.Parameters.AddWithValue("@Name", gameName);
                            cmdEdit.Parameters.AddWithValue("@Desc", txtDescription.Text.Trim());
                            cmdEdit.Parameters.AddWithValue("@Price", basePrice);
                            cmdEdit.Parameters.AddWithValue("@Discount", discountPercent);
                            if (string.IsNullOrEmpty(imagePath))
                                cmdEdit.Parameters.AddWithValue("@Image", DBNull.Value);
                            else
                                cmdEdit.Parameters.AddWithValue("@Image", imagePath);
                            cmdEdit.Parameters.AddWithValue("@ID", gameID);
                            cmdEdit.ExecuteNonQuery();
                        }

                        using (SqlCommand cmdDelCate = new SqlCommand("DELETE FROM CategoryGame WHERE GameID = @GameID", conn, transaction))
                        {
                            cmdDelCate.Parameters.AddWithValue("@GameID", gameID);
                            cmdDelCate.ExecuteNonQuery();
                        }
                        InsertCategoryRelation(conn, transaction, gameID);

                        if (selectedPlatID == 0)
                        {
                            string insertPlat = "INSERT INTO PlatformGame (PlatID, GameID, Status) VALUES (@PlatID, @GameID, @Status)";
                            using (SqlCommand cmdInsertPlat = new SqlCommand(insertPlat, conn, transaction))
                            {
                                cmdInsertPlat.Parameters.AddWithValue("@PlatID", newPlatID);
                                cmdInsertPlat.Parameters.AddWithValue("@GameID", gameID);
                                cmdInsertPlat.Parameters.AddWithValue("@Status", status);
                                cmdInsertPlat.ExecuteNonQuery();
                            }
                        }
                        else if (newPlatID == selectedPlatID)
                        {
                            string updatePlat = "UPDATE PlatformGame SET Status = @Status WHERE GameID = @GameID AND PlatID = @PlatID";
                            using (SqlCommand cmdUpdatePlat = new SqlCommand(updatePlat, conn, transaction))
                            {
                                cmdUpdatePlat.Parameters.AddWithValue("@Status", status);
                                cmdUpdatePlat.Parameters.AddWithValue("@GameID", gameID);
                                cmdUpdatePlat.Parameters.AddWithValue("@PlatID", selectedPlatID);
                                cmdUpdatePlat.ExecuteNonQuery();
                            }
                        }
                        else
                        {
                            string checkTarget = "SELECT COUNT(*) FROM PlatformGame WHERE GameID = @GameID AND PlatID = @NewPlatID";
                            using (SqlCommand cmdCheckTarget = new SqlCommand(checkTarget, conn, transaction))
                            {
                                cmdCheckTarget.Parameters.AddWithValue("@GameID", gameID);
                                cmdCheckTarget.Parameters.AddWithValue("@NewPlatID", newPlatID);
                                if (Convert.ToInt32(cmdCheckTarget.ExecuteScalar()) > 0)
                                {
                                    transaction.Rollback();
                                    MessageBox.Show("This game already has an entry on the target platform!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                    return;
                                }
                            }

                            string checkKeys = "SELECT COUNT(*) FROM KeyGame WHERE GameID = @GameID AND PlatID = @OldPlatID";
                            using (SqlCommand cmdCheckKeys = new SqlCommand(checkKeys, conn, transaction))
                            {
                                cmdCheckKeys.Parameters.AddWithValue("@GameID", gameID);
                                cmdCheckKeys.Parameters.AddWithValue("@OldPlatID", selectedPlatID);
                                if (Convert.ToInt32(cmdCheckKeys.ExecuteScalar()) > 0)
                                {
                                    transaction.Rollback();
                                    MessageBox.Show("Cannot change platform because this platform already has activation keys. Use Add to add the new platform instead!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                    return;
                                }
                            }

                            string updatePlat = "UPDATE PlatformGame SET PlatID = @NewPlatID, Status = @Status WHERE GameID = @GameID AND PlatID = @OldPlatID";
                            using (SqlCommand cmdUpdatePlat = new SqlCommand(updatePlat, conn, transaction))
                            {
                                cmdUpdatePlat.Parameters.AddWithValue("@NewPlatID", newPlatID);
                                cmdUpdatePlat.Parameters.AddWithValue("@Status", status);
                                cmdUpdatePlat.Parameters.AddWithValue("@GameID", gameID);
                                cmdUpdatePlat.Parameters.AddWithValue("@OldPlatID", selectedPlatID);
                                cmdUpdatePlat.ExecuteNonQuery();
                            }
                        }

                        transaction.Commit();
                        MessageBox.Show("Game updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadGame();
                        ClearFields();
                    }
                    catch (Exception ex)
                    {
                        transaction.Rollback();
                        MessageBox.Show("Error editing game: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (selectedGameID <= 0 || selectedPlatID <= 0)
            {
                MessageBox.Show("Please select a game platform row from the table!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string newStatus = selectedStatus == "Active" ? "Inactive" : "Active";
            string actionDesc = newStatus == "Inactive"
                ? "stop selling (set Inactive)"
                : "resume selling (set Active)";

            DialogResult confirm = MessageBox.Show(
                $"Do you want to {actionDesc} \"{txtGameTitle.Text.Trim()}\" on platform \"{cboPlatInput.Text}\"?",
                "Confirm Status Change",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirm != DialogResult.Yes) return;

            try
            {
                string query = "UPDATE PlatformGame SET Status = @Status WHERE GameID = @GameID AND PlatID = @PlatID";
                SqlParameter[] p =
                {
                    new SqlParameter("@Status", newStatus),
                    new SqlParameter("@GameID", selectedGameID),
                    new SqlParameter("@PlatID", selectedPlatID)
                };

                DatabaseConnection.ExecuteNonQuery(query, p);
                MessageBox.Show($"Platform status updated to {newStatus}!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadGame();
                ClearFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error updating status: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvGames_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvGames.Rows[e.RowIndex];
                selectedGameID = int.TryParse(row.Cells["GameID"]?.Value?.ToString(), out int gid) ? gid : 0;
                selectedPlatID = (row.Cells["PlatID"]?.Value != null && row.Cells["PlatID"].Value != DBNull.Value)
                    ? Convert.ToInt32(row.Cells["PlatID"].Value)
                    : 0;
                selectedStatus = row.Cells["Status"]?.Value?.ToString() ?? "Active";

                txtGameID.Text = selectedGameID > 0 ? selectedGameID.ToString() : "";
                txtGameTitle.Text = row.Cells["GameName"]?.Value?.ToString() ?? "";
                if (selectedPlatID > 0)
                {
                    cboPlatInput.SelectedValue = selectedPlatID;
                }
                txtPrice.Text = row.Cells["BasePrice"]?.Value?.ToString() ?? "";
                if (row.Cells["CateID"]?.Value != null && row.Cells["CateID"].Value != DBNull.Value)
                {
                    cboGener.SelectedValue = row.Cells["CateID"].Value;
                }    
                txtDiscount.Text = row.Cells["DiscountPercent"]?.Value?.ToString() ?? "0";
                txtDescription.Text = row.Cells["GameDescription"]?.Value?.ToString() ?? "";

                if (selectedStatus == "Inactive")
                {
                    rdoInactive.Checked = true;
                    btnDelete.Text = "Activate";
                }
                else
                {
                    rdoActive.Checked = true;
                    btnDelete.Text = "Inactive";
                }

                string imgPath = row.Cells["GameImage"]?.Value?.ToString().Trim() ?? "";
                if (pbGame.Image != null)
                {
                    pbGame.Image.Dispose();
                    pbGame.Image = null;
                }
                if (!string.IsNullOrEmpty(imgPath) &&
                    !imgPath.Equals("null", StringComparison.OrdinalIgnoreCase) &&
                    System.IO.File.Exists(imgPath))
                {
                    pbGame.SizeMode = PictureBoxSizeMode.StretchImage;
                    pbGame.Image = Image.FromFile(imgPath);
                    imagePath = imgPath;
                }
                else
                {
                    imagePath = string.Empty;
                }
            }
        }

        private void btnUpImage_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp";
            if (ofd.ShowDialog() == DialogResult.OK)
            {
                if (pbGame.Image != null)
                {
                    pbGame.Image.Dispose();
                    pbGame.Image = null;
                }
                imagePath = ofd.FileName;
                pbGame.SizeMode = PictureBoxSizeMode.StretchImage;
                pbGame.Image = Image.FromFile(imagePath);
            }
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            string keyword = txtSearch.Text.Trim();
            string whereClause = "g.GameName LIKE @Keyword";

            var sqlParams = new List<SqlParameter>
            {
                new SqlParameter("@Keyword", "%" + keyword + "%")
            };

            if (cboPlatSearch.SelectedValue != null && int.TryParse(cboPlatSearch.SelectedValue.ToString(), out int platID) && platID > 0)
            {
                whereClause += " AND pg.PlatID = @PlatID";
                sqlParams.Add(new SqlParameter("@PlatID", platID));
            }

            if (cboStatusSearch.SelectedItem != null && cboStatusSearch.SelectedItem.ToString() != "All Status")
            {
                whereClause += " AND pg.Status = @Status";
                sqlParams.Add(new SqlParameter("@Status", cboStatusSearch.SelectedItem.ToString()));
            }

            LoadGame(whereClause, sqlParams.ToArray());
        }
    }
}
