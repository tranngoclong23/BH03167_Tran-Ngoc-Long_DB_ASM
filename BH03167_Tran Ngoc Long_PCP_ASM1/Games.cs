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
        }

        private void LoadGame(string whereClause = "", SqlParameter[] parameters = null)
        {
            string query = @"SELECT g.GameID, g.GameName, p.PlatID, p.PlatName, g.BasePrice, 
                            (SELECT COUNT(*) FROM KeyGame k WHERE k.GameID = g.GameID AND k.KeyStatus = 'Available') AS InStock, cg.CateID, g.DiscountPercent,
                            g.GameDescription, g.GameImage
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
            txtGameID.Clear();
            txtGameTitle.Clear();
            txtPrice.Clear();
            txtDiscount.Text = "0";
            txtDescription.Clear();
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

        private void InsertGameRelations(SqlConnection conn, SqlTransaction transaction, int gameID)
        {
            if (cboPlatInput.SelectedValue != null && cboPlatInput.SelectedValue != DBNull.Value)
            {
                string insertPlat = "INSERT INTO PlatformGame (PlatID, GameID) VALUES (@PlatID, @GameID)";
                using (SqlCommand cmdPlat = new SqlCommand(insertPlat, conn, transaction))
                {
                    cmdPlat.Parameters.AddWithValue("@PlatID", cboPlatInput.SelectedValue);
                    cmdPlat.Parameters.AddWithValue("@GameID", gameID);
                    cmdPlat.ExecuteNonQuery();
                }
            }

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

            using (SqlConnection conn = DatabaseConnection.GetConnection())
            {
                conn.Open();

                using (SqlTransaction transaction = conn.BeginTransaction())
                {
                    try
                    {
                        string query = @"INSERT INTO Games (GameName, GameDescription, BasePrice, DiscountPercent, GameImage, ReleaseDate, Publisher)
                                 VALUES (@Name, @Desc, @Price, @Discount, @Image, GETDATE(), 'Standard Publisher');
                                 SELECT SCOPE_IDENTITY();";

                        int newGameID;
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

                            newGameID = Convert.ToInt32(scalarId);
                        }

                        InsertGameRelations(conn, transaction, newGameID);

                        transaction.Commit();
                        MessageBox.Show("Game added successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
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

                        using (SqlCommand cmdDelPlat = new SqlCommand("DELETE FROM PlatformGame WHERE GameID = @GameID", conn, transaction))
                        {
                            cmdDelPlat.Parameters.AddWithValue("@GameID", gameID);
                            cmdDelPlat.ExecuteNonQuery();
                        }

                        using (SqlCommand cmdDelCate = new SqlCommand("DELETE FROM CategoryGame WHERE GameID = @GameID", conn, transaction))
                        {
                            cmdDelCate.Parameters.AddWithValue("@GameID", gameID);
                            cmdDelCate.ExecuteNonQuery();
                        }

                        InsertGameRelations(conn, transaction, gameID);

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
            if (!int.TryParse(txtGameID.Text.Trim(), out int gameID))
            {
                MessageBox.Show("Please select a game from the table to delete!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                string query = @"DELETE FROM Games WHERE GameID = @ID";
                SqlParameter[] p = { new SqlParameter("@ID", gameID) };

                DatabaseConnection.ExecuteNonQuery(query, p);
                MessageBox.Show("Game deleted successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadGame();
                ClearFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error deleting game: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvGames_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvGames.Rows[e.RowIndex];
                txtGameID.Text = row.Cells["GameID"]?.Value?.ToString() ?? "";
                txtGameTitle.Text = row.Cells["GameName"]?.Value?.ToString() ?? "";
                if (row.Cells["PlatID"]?.Value != null && row.Cells["PlatID"].Value != DBNull.Value)
                {
                    cboPlatInput.SelectedValue = row.Cells["PlatID"].Value;
                }
                txtPrice.Text = row.Cells["BasePrice"]?.Value?.ToString() ?? "";
                if (row.Cells["CateID"]?.Value != null && row.Cells["CateID"].Value != DBNull.Value)
                {
                    cboGener.SelectedValue = row.Cells["CateID"].Value;
                }    
                txtDiscount.Text = row.Cells["DiscountPercent"]?.Value?.ToString() ?? "0";
                txtDescription.Text = row.Cells["GameDescription"]?.Value?.ToString() ?? "";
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

            LoadGame(whereClause, sqlParams.ToArray());
        }
    }
}
