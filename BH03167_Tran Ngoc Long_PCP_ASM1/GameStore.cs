using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BH03167_Tran_Ngoc_Long_PCP_ASM1
{
    public partial class GameStore : Form
    {
        public GameStore()
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterScreen;
        }

        private void ShowUserControl(UserControl uc)
        {
            // Xóa tất cả các giao diện cũ đang có trong panel
            panelMain.Controls.Clear();

            // Cấu hình UserControl mới để tràn hết kích thước Panel
            uc.Dock = DockStyle.Fill;

            // Thêm UserControl mới vào Panel và đưa lên trên cùng
            panelMain.Controls.Add(uc);
            uc.BringToFront();
        }

        private void gamesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            panelMain.Controls.Clear();
        }

        private void keyToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void categoriesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // Tạo mới đối tượng UserControl Payment của bạn
            Payment ucPayment = new Payment();

            // Nạp vào panelMain
            ShowUserControl(ucPayment);
        }

        private void GameStore_Load(object sender, EventArgs e)
        {
            //this.WindowState = FormWindowState.Maximized;
        }

        private void genreToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Orders ucOrders = new Orders();
            ShowUserControl(ucOrders);
        }

        private void gamesToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            Games ucGames = new Games();
            ShowUserControl(ucGames);
        }

        private void keysToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Keys ucKeys = new Keys();
            ShowUserControl(ucKeys);
        }

        private void customersToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Customers ucCustomers = new Customers();
            ShowUserControl(ucCustomers);
        }

        private void employeesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (UserSession.Role != "Admin")
            {
                MessageBox.Show("Access Denied! Only Administrator can access Employee Management", "Permission Denied", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            Employees ucEmployees = new Employees();
            ShowUserControl(ucEmployees);
        }

        private void mnExit_Click(object sender, EventArgs e)
        {
            this.Hide();
            Login login = new Login();
            login.ShowDialog();
            this.Close();
        }
    }
}
