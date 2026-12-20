using OOP_Project.EMPLOYEE;
using OOP_Project.MANAGER;
using OOP_Project.PROJECTS;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace FirstDesktopAPPFinal.Common
{
    public partial class EmployeeScreen : Form
    {
        string EmployeeName;
        EMPLOYEE_LOGIC _employeelogic = new EMPLOYEE_LOGIC();
        MANAGER_LOGIC _managerlogic = new MANAGER_LOGIC();
        public EmployeeScreen()
        {
            InitializeComponent();
            loaddata();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
        public void loaddata()
        {
            List<EMPLOYEE_MODEL> list = _employeelogic.readalldata();
            emplouyeeCombobox.Items.Clear();
            foreach (EMPLOYEE_MODEL each in list)
            {
                emplouyeeCombobox.Items.Add(each.Name);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            EmployeeName = emplouyeeCombobox.Text;
            SelectEmployee screen = new SelectEmployee(EmployeeName);
            screen.Show();
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
