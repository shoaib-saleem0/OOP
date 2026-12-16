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
    public partial class AddEmployee : Form
    {
        EMPLOYEE_LOGIC _employeelogic = new EMPLOYEE_LOGIC();
        MANAGER_LOGIC _maangerlogic = new MANAGER_LOGIC();
        public AddEmployee()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            EMPLOYEE_MODEL E = new EMPLOYEE_MODEL(employeeidTextbox.Text, nameTextBox.Text, emailTextBox.Text, designationTextBox.Text);
            _maangerlogic.addemployee(E);
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Hide();
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            string EmployeeID = employeeidTextbox.Text;
            string Name = nameTextBox.Text;
            string Email = emailTextBox.Text;
            string Designation = designationTextBox.Text;

            EMPLOYEE_MODEL employee = new EMPLOYEE_MODEL(EmployeeID,Name,Email,Designation);

            _employeelogic.saveemployee(employee);
        }
    }
}
