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
    public partial class Orders : UserControl
    {
        public Orders()
        {
            InitializeComponent();
            LoadOrder();
        }

        private void LoadOrder()
        {
            string query = @"SELECT o.OrderID, o.OrderDate, c.CusName, c.Phone AS CustomerPhone,
                            e.EmName AS Cashier, o. TotalAmount, o.PaymentMethod, o.PaymentStatus
                            FROM Orders o
                            JOIN Customers c on o.CusID = c.CusID
                            JOIN Employees e on o.EmID = e.EmID
                            ORDER BY o.OrderID DESC";
            dgvOrders.DataSource = DatabaseConnection.ExecuteQuery(query);
        }

        private void LoadOrderDetails(int orderID)
        {
            try
            {
                string query = @"SELECT od.OrderDetailID, g.GameName, p.PlatName AS Platform, od.UnitPrice, k.KeyCode
                            FROM OrderDetails od
                            JOIN Games g on od.GameID = g.GameID
                            JOIN KeyGame k on od.KeyID = k.KeyID
                            LEFT JOIN Platforms p on k.PlatID = p.PlatID
                            WHERE od.OrderID = @OrderID";
                SqlParameter[] p = { new SqlParameter("@OrderID", orderID) };
                dgvODetails.DataSource = DatabaseConnection.ExecuteQuery(query, p);
            }
            catch (Exception e)
            {
                MessageBox.Show("Error loading order details: " + e.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadOrder();
            if (dgvODetails.DataSource is DataTable dt)
            {
                dt.Clear();
            }
            else
            {
                dgvODetails.DataSource = null;
            }
            txtSearch.Clear();
            dtpFrom.Value = DateTime.Today;
            dtpTo.Value = DateTime.Today;

            dtpFrom.Checked = false;
            dtpTo.Checked = false;
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            if (dgvOrders.SelectedRows.Count > 0)
            {
                int orderID = Convert.ToInt32(dgvOrders.SelectedRows[0].Cells["OrderID"].Value);
                string orderDate = dgvOrders.SelectedRows[0].Cells["OrderDate"].Value.ToString();
                string cusName = dgvOrders.SelectedRows[0].Cells["CusName"].Value.ToString();
                string cashier = dgvOrders.SelectedRows[0].Cells["Cashier"].Value.ToString();
                string totalAmount = dgvOrders.SelectedRows[0].Cells["TotalAmount"].Value.ToString();

                MessageBox.Show($"Printing invoice for Order ID: {orderID}\nDate: {orderDate}\nCustomer: {cusName}\nCashier: {cashier}\nTotal Amount: {totalAmount} VND", 
                    "Print Invoice", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("Please select an order from the list to print!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void Orders_Load(object sender, EventArgs e)
        {

        }

        private void dgvODetails_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            //if (e.RowIndex >= 0)
            //{
            //    int orderID = Convert.ToInt32(dgvODetails.Rows[e.RowIndex].Cells["OrderID"].Value);
            //    LoadOrderDetails(orderID);
            //}
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            string search = txtSearch.Text.Trim();
            string query = @"SELECT o.OrderID, o.OrderDate, c.CusName, c.Phone AS CustomerPhone,
                            e.EmName AS Cashier, o. TotalAmount, o.PaymentMethod, o.PaymentStatus
                            FROM Orders o
                            LEFT JOIN Customers c on o.CusID = c.CusID
                            LEFT JOIN Employees e on o.EmID = e.EmID
                            WHERE (c.Phone LIKE @Search OR o.OrderID LIKE @Search)";
            var sqlParams = new System.Collections.Generic.List<SqlParameter> { new SqlParameter("@Search", "%" + search + "%") };

            if (dtpFrom.Checked && dtpTo.Checked)
            {
                query += " AND o.OrderDate BETWEEN @From AND @To";
                sqlParams.Add(new SqlParameter("@From", dtpFrom.Value.Date));
                sqlParams.Add(new SqlParameter("@To", dtpTo.Value.Date.AddDays(1).AddSeconds(-1)));
            }
            dgvOrders.DataSource = DatabaseConnection.ExecuteQuery(query, sqlParams.ToArray());
        }

        private void dgvOrders_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvOrders.Rows[e.RowIndex];
                if (int.TryParse(row.Cells["OrderID"].Value.ToString(), out int orderID))
                {
                    LoadOrderDetails(orderID);
                }
            }
        }
    }
}
