using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace FirstDesktopAPPFinal.Common
{
    public partial class AdminMenu : Form
    {
        public AdminMenu()
        {
            InitializeComponent();
        }

        private void projectsButton_Click(object sender, EventArgs e)
        {
            LoadManagerProjects();
        }
        public void LoadManagerProjects()
        {
            ManagerProjects _managerprojects = new ManagerProjects();
            _managerprojects.Dock = DockStyle.Fill;
            _managerprojects.TopLevel = false;
            this.Controls.Clear();
            this.Controls.Add(_managerprojects);
            _managerprojects.Show();
        }

        private void employeeButton_Click(object sender, EventArgs e)
        {
            AdminEmployees employeemenu = new AdminEmployees();
            employeemenu.Show();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Form1 mainpage = new Form1();

            mainpage.TopLevel = false;
            mainpage.Dock = DockStyle.Fill;
            mainpage.FormBorderStyle = FormBorderStyle.None;
            this.Controls.Clear();
            this.Controls.Add(mainpage);

            mainpage.Show();
        }
    }
}
