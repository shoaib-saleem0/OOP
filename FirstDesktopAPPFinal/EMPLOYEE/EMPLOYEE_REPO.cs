using OOP_Project.MANAGER;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;

namespace OOP_Project.EMPLOYEE
{
    internal class EMPLOYEE_REPO
    {
        private string path = "C:\\Users\\ViNCENZO\\Documents\\University\\EmployeeData.txt";
        public readonly string dbconnection =
    "Server=VINCENZO;Database=PMS_Database;Trusted_Connection=True;TrustServerCertificate=True;";
        public void saveInFile(EMPLOYEE_MODEL data)
        {
            string query = "INSERT INTO dbo.Employees (EmployeeID,Name,Email,Designation) VALUES (@EmployeeID,@Name,@Email,@Designation);";
            using (SqlConnection Conn = new SqlConnection(dbconnection))
            {
                SqlCommand cmd = new SqlCommand(query,Conn);
                cmd.Parameters.AddWithValue("@EmployeeID",data.EmployeeID);
                cmd.Parameters.AddWithValue("@Name",data.Name);
                cmd.Parameters.AddWithValue("@Email", data.Email);
                cmd.Parameters.AddWithValue("@Designation", data.Designation);
                Conn.Open();
                cmd.ExecuteNonQuery();
            }


        }
        public void SaveAllData(List<EMPLOYEE_MODEL> employeemodel)
        {
            File.WriteAllText(path, "");
            foreach (EMPLOYEE_MODEL model in employeemodel)
            {
                saveInFile(model);
            }
        }
        public List<EMPLOYEE_MODEL> ReadAllData()
        {
            List<EMPLOYEE_MODEL> employeemodel = new List<EMPLOYEE_MODEL>();
            using (SqlConnection Conn = new SqlConnection(dbconnection))
            {
                string query = "Select EmployeeID,Name,Email,Designation FROM dbo.Employees";
                SqlCommand cmd = new SqlCommand(query,Conn);
                Conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    string employeeid = reader["EmployeeID"].ToString();
                    string name = reader["Name"].ToString();
                    string email = reader["Email"].ToString();
                    string designation = reader["Designation"].ToString();
                    EMPLOYEE_MODEL data = new EMPLOYEE_MODEL(employeeid, name, email, designation);
                    employeemodel.Add(data);
                }
                reader.Close();
                   
                }
            return employeemodel;
        }
            
        }
        
    }