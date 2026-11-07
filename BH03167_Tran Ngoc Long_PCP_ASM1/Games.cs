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
            cboPlatInput.DataSource = DatabaseConnection.ExecuteQuery(qPlat);
            cboPlatInput.DisplayMember = "PlatName";
            cboPlatInput.ValueMember = "PlatID";

            string qCate = "SELECT CateID, CateName FROM Categories";
            cboGener.DataSource = DatabaseConnection.ExecuteQuery(qCate);
            cboGener.DisplayMember = "CateName";
            cboGener.ValueMember = "CateID";
        }
        
        private void LoadGame()
        {
            string query = @"SELECT g.GameID, g.GameName, p.PlatName, g.BasePrice, 
                            (SELECT COUNT(*) FROM KeyGame k WHERE k.GameID = g.GameID AND k.KeyStatus = 'Available') AS InStock,
                            g.GameDescription, g.GameImage
                            FROM Games g
                            JOIN PlatformGame pg ON g.GameID = pg.GameID
                            JOIN Platforms p ON pg.PlatID = p.PlatID";
            dgvGames.DataSource = DatabaseConnection.ExecuteQuery(query);
        }

        private void ClearFields()
        {
            txtGameID.Clear();
            txtGameTitle.Clear();
            txtPrice.Clear();
            txtDescription.Clear();
            pbGame.Image = null;
            imagePath = "";
        }

        private void button3_Click(object sender, EventArgs e)
        {
            ClearFields();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtGameTitle.Text) || string.IsNullOrEmpty(txtPrice.Text))
            {
                MessageBox.Show("Please enter Game Title and Unit Price!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (SqlConnection conn = DatabaseConnection.GetConnection())
            {
                conn.Open();
                SqlTransaction transaction = conn.BeginTransaction();

                try
                {
                    string query = @"INSERT INTO Games (GameName, GameDescription, BasePrice, DiscountPercent, GameImage, ReleaseDate, Publisher)
                            values (@Name, @Desc, @Price, 0, @Image, GETDATE(), 'Standard Publisher');
                            SELECT SCOPE_IDENTITY();";
                    SqlCommand cmdGame = new SqlCommand(query, conn, transaction);
                    cmdGame.Parameters.AddWithValue("@Name", txtGameTitle.Text.Trim());
                    cmdGame.Parameters.AddWithValue("@Desc", txtDescription.Text.Trim());
                    cmdGame.Parameters.AddWithValue("@Price", Convert.ToDecimal(txtPrice.Text));
                    cmdGame.Parameters.AddWithValue("@Image", string.IsNullOrEmpty(imagePath) ? "null" : imagePath);

                    int newGameID = Convert.ToInt32(cmdGame.ExecuteScalar());

                    if (cboPlatInput.SelectedValue != null)
                    {
                        string insertPlat = "INSERT INTO PlatformGame (PlatID, GameID) VALUES @PlatID, @GameID";
                        SqlCommand cmdPlat = new SqlCommand(insertPlat, conn, transaction);
                        cmdPlat.Parameters.AddWithValue("@PlatID", cboPlatInput.SelectedValue);
                        cmdPlat.Parameters.AddWithValue("@GameID", newGameID);
                        cmdPlat.ExecuteNonQuery();
                    }

                    if (cboGener.SelectedValue != null)
                    {
                        string insertCate = "INSERT INTO CategoryGame (GameID, CateID) VALUES @GameID, @CateID";
                        SqlCommand cmdCate = new SqlCommand(insertCate, conn, transaction);
                        cmdCate.Parameters.AddWithValue("@GameID", newGameID);
                        cmdCate.Parameters.AddWithValue("@CateID", cboGener.SelectedValue);
                        cmdCate.ExecuteNonQuery();
                    }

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

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtGameTitle.Text) || string.IsNullOrEmpty(txtPrice.Text))
            {
                MessageBox.Show("Please select a game from the table to edit!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            string query = @"UPDATE Games
                            SET GameName = @Name, BasePrice = @Price, GameDescription = @Desc
                            WHERE GameID = @ID";
            SqlParameter[] p =
            {
                new SqlParameter("@Name", txtGameTitle.Text.Trim()),
                new SqlParameter("@Price", Convert.ToDecimal(txtPrice.Text.Trim())),
                new SqlParameter("@Desc", txtDescription.Text.Trim()),
                new SqlParameter("@ID", Convert.ToInt32(txtGameID.Text))
            };

            DatabaseConnection.ExecuteNonQuery(query, p);
            MessageBox.Show("Game updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            LoadGame();
            ClearFields();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtGameTitle.Text) || string.IsNullOrEmpty(txtPrice.Text))
            {
                MessageBox.Show("Please select a game from the table to delete!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            string query = @"DELETE FROM Games WHERE GameID = @ID";
            SqlParameter[] p = { new SqlParameter("@ID", Convert.ToInt32(txtGameID.Text))};

            DatabaseConnection.ExecuteNonQuery(query, p);
            MessageBox.Show("Game deleted successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            LoadGame();
            ClearFields();
        }

        private void dgvGames_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvGames.Rows[e.RowIndex];
                txtGameID.Text = row.Cells["GameID"].Value.ToString();
                txtGameTitle.Text = row.Cells["GameName"].Value.ToString();
                txtPrice.Text = row.Cells["BasePrice"].Value.ToString();
                txtDescription.Text = row.Cells["GameDescription"]?.Value?.ToString() ?? "";
            }
        }

        private void btnUpImage_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp";
            if (ofd.ShowDialog() == DialogResult.OK)
            {
                imagePath = ofd.FileName;
                pbGame.Image = Image.FromFile(imagePath);
            }
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            string keyword = txtSearch.Text.Trim();

            string query = @"SELECT g.GameID, g.GameName, p.PlatName, g.BasePrice,
                            (SELECT COUNT(*) FROM KeyGame k WHERE k.GameID = g.GameID AND k.KeyStatus = 'Available') AS Instock,
                            g.GameDescription
                            FROM Games g
                            JOIN PlatformGame pg ON g.GameID = pg.GameID
                            JOIN Platforms p ON pg.PlatID = p.PlatID
                            WHERE g.GameName LIKE @Keyword";

            var sqlParams = new System.Collections.Generic.List<SqlParameter>();
            sqlParams.Add(new SqlParameter("@Keyword", "%" + keyword + "%"));

            if (cboPlatSearch.SelectedValue != null && int.TryParse(cboPlatSearch.SelectedValue.ToString(), out int platID))
            {
                if (platID > 0)
                {
                    query += " And pg.PlatID = @PlatID";
                    sqlParams.Add(new SqlParameter("@PlatID", platID));
                }
            }
            dgvGames.DataSource = DatabaseConnection.ExecuteQuery(query, sqlParams.ToArray());
        }
    }
}
