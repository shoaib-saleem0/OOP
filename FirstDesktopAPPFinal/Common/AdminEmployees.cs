using OOP_Project.EMPLOYEE;
using OOP_Project.MANAGER;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace FirstDesktopAPPFinal.Common
{
    public partial class AdminEmployees : Form
    {
        EMPLOYEE_LOGIC _employeelogic = new EMPLOYEE_LOGIC();
        MANAGER_LOGIC _managerlogic = new MANAGER_LOGIC();
        public AdminEmployees()
        {
            InitializeComponent();
            loaddata();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {


        }
        public void loaddata()
        {

            List<EMPLOYEE_MODEL> employeelist = _employeelogic.readalldata();
            EmployeeGridview.DataSource = null;
            EmployeeGridview.DataSource = employeelist;

        }

        private void button1_Click(object sender, EventArgs e)
        {
            AddEmployee addemployee = new AddEmployee();
            addemployee.Show();
        }

        private void deleteButton_Click(object sender, EventArgs e)
        {
            int index = EmployeeGridview.CurrentCell.RowIndex;
            _managerlogic.deleteemployee(index);
        }

        private void refreshButton_Click(object sender, EventArgs e)
        {
            loaddata();
        }

        private void button2_Click(object sender, EventArgs e)
        {
        }

        private void AssignProjectGrid_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
        private void button4_Click(object sender, EventArgs e)
        {
            string name = employeeSearchBox.Text;
            List<EMPLOYEE_MODEL> employee = _managerlogic.searchEmployee(name);
            EmployeeGridview.DataSource = null;
            EmployeeGridview.DataSource = employee;
        }

        private void button2_Click_1(object sender, EventArgs e)
        {
            this.Hide();
        }
    }
}
