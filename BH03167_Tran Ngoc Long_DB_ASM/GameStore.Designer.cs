namespace BH03167_Tran_Ngoc_Long_PCP_ASM1
{
    partial class GameStore
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(GameStore));
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.mnHome = new System.Windows.Forms.ToolStripMenuItem();
            this.mnPayment = new System.Windows.Forms.ToolStripMenuItem();
            this.mnOrders = new System.Windows.Forms.ToolStripMenuItem();
            this.mnGames = new System.Windows.Forms.ToolStripMenuItem();
            this.mnKeys = new System.Windows.Forms.ToolStripMenuItem();
            this.mnCustomers = new System.Windows.Forms.ToolStripMenuItem();
            this.mnEmployees = new System.Windows.Forms.ToolStripMenuItem();
            this.mnExit = new System.Windows.Forms.ToolStripMenuItem();
            this.panelMain = new System.Windows.Forms.Panel();
            this.payment1 = new BH03167_Tran_Ngoc_Long_PCP_ASM1.Payment();
            this.menuStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // menuStrip1
            // 
            this.menuStrip1.Font = new System.Drawing.Font("Cooper Black", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.menuStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnHome,
            this.mnPayment,
            this.mnOrders,
            this.mnGames,
            this.mnKeys,
            this.mnCustomers,
            this.mnEmployees,
            this.mnExit});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Padding = new System.Windows.Forms.Padding(4, 2, 0, 2);
            this.menuStrip1.Size = new System.Drawing.Size(1012, 28);
            this.menuStrip1.TabIndex = 0;
            this.menuStrip1.Text = "MNGame";
            // 
            // mnHome
            // 
            this.mnHome.Image = global::BH03167_Tran_Ngoc_Long_PCP_ASM1.Properties.Resources.homeicon;
            this.mnHome.Name = "mnHome";
            this.mnHome.Size = new System.Drawing.Size(32, 24);
            this.mnHome.Click += new System.EventHandler(this.gamesToolStripMenuItem_Click);
            // 
            // mnPayment
            // 
            this.mnPayment.Font = new System.Drawing.Font("Cooper Black", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.mnPayment.Name = "mnPayment";
            this.mnPayment.Size = new System.Drawing.Size(92, 24);
            this.mnPayment.Text = "Payment";
            this.mnPayment.Click += new System.EventHandler(this.categoriesToolStripMenuItem_Click);
            // 
            // mnOrders
            // 
            this.mnOrders.Font = new System.Drawing.Font("Cooper Black", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.mnOrders.Name = "mnOrders";
            this.mnOrders.Size = new System.Drawing.Size(77, 24);
            this.mnOrders.Text = "Orders";
            this.mnOrders.Click += new System.EventHandler(this.genreToolStripMenuItem_Click);
            // 
            // mnGames
            // 
            this.mnGames.Name = "mnGames";
            this.mnGames.Size = new System.Drawing.Size(74, 24);
            this.mnGames.Text = "Games";
            this.mnGames.Click += new System.EventHandler(this.gamesToolStripMenuItem1_Click);
            // 
            // mnKeys
            // 
            this.mnKeys.Name = "mnKeys";
            this.mnKeys.Size = new System.Drawing.Size(60, 24);
            this.mnKeys.Text = "Keys";
            this.mnKeys.Click += new System.EventHandler(this.keysToolStripMenuItem_Click);
            // 
            // mnCustomers
            // 
            this.mnCustomers.Name = "mnCustomers";
            this.mnCustomers.Size = new System.Drawing.Size(109, 24);
            this.mnCustomers.Text = "Customers";
            this.mnCustomers.Click += new System.EventHandler(this.customersToolStripMenuItem_Click);
            // 
            // mnEmployees
            // 
            this.mnEmployees.Name = "mnEmployees";
            this.mnEmployees.Size = new System.Drawing.Size(108, 24);
            this.mnEmployees.Text = "Employees";
            this.mnEmployees.Click += new System.EventHandler(this.employeesToolStripMenuItem_Click);
            // 
            // mnExit
            // 
            this.mnExit.Image = ((System.Drawing.Image)(resources.GetObject("mnExit.Image")));
            this.mnExit.Name = "mnExit";
            this.mnExit.Size = new System.Drawing.Size(32, 24);
            this.mnExit.Click += new System.EventHandler(this.mnExit_Click);
            // 
            // panelMain
            // 
            this.panelMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelMain.Location = new System.Drawing.Point(0, 28);
            this.panelMain.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.panelMain.Name = "panelMain";
            this.panelMain.Size = new System.Drawing.Size(1012, 571);
            this.panelMain.TabIndex = 1;
            // 
            // payment1
            // 
            this.payment1.BackColor = System.Drawing.Color.Black;
            this.payment1.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("payment1.BackgroundImage")));
            this.payment1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.payment1.Location = new System.Drawing.Point(0, 0);
            this.payment1.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.payment1.Name = "payment1";
            this.payment1.Size = new System.Drawing.Size(1075, 589);
            this.payment1.TabIndex = 0;
            // 
            // GameStore
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Gray;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(1012, 599);
            this.Controls.Add(this.panelMain);
            this.Controls.Add(this.menuStrip1);
            this.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.Name = "GameStore";
            this.Text = "GameStore";
            this.Load += new System.EventHandler(this.GameStore_Load);
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem mnHome;
        private System.Windows.Forms.ToolStripMenuItem mnPayment;
        private System.Windows.Forms.ToolStripMenuItem mnOrders;
        private System.Windows.Forms.ToolStripMenuItem mnGames;
        private System.Windows.Forms.ToolStripMenuItem mnKeys;
        private System.Windows.Forms.ToolStripMenuItem mnCustomers;
        private System.Windows.Forms.ToolStripMenuItem mnEmployees;
        private Payment payment1;
        private System.Windows.Forms.Panel panelMain;
        private System.Windows.Forms.ToolStripMenuItem mnExit;
    }
}