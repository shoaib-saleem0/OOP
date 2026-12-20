using FirstDesktopAPPFinal.Common;
using OOP_Project.MANAGER;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;


namespace FirstDesktopAPPFinal
{
    public partial class Admin_Login : Form
    {
        MANAGER_LOGIC _managerlogic = new MANAGER_LOGIC();
        public Admin_Login()
        {

            InitializeComponent();
        }

        

        private void loginButton_Click(object sender, EventArgs e)
        {
            pass();
        }
        public void pass()
        {
            string user = textBox1.Text;
            string pass = textBox2.Text;
            bool check = _managerlogic.pass(user, pass);
            if (check)
            {
                LoadAdminMenu();
            }
        }
        public void LoadAdminMenu()
        {
            AdminMenu adminmenu = new AdminMenu();
            adminmenu.Dock = DockStyle.Fill;
            adminmenu.TopLevel = false;
            this.Controls.Clear();
            this.Controls.Add(adminmenu);
            adminmenu.Show();
        }
    }
}
