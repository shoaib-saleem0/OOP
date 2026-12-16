using OOP_Project.MANAGER;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;
using System.Reflection;

namespace OOP_Project.PROJECTS
{
    internal class Projects_Repository
    {
        private string path = "C:\\Users\\ViNCENZO\\Documents\\University\\ProjectsData.txt";
        string dbconnection = "Server=VINCENZO;Database=PMS_Database;Trusted_Connection=True;TrustServerCertificate=True;";

        public void saveInFile(Projects_Model data)
        {
            using (SqlConnection Conn = new SqlConnection(dbconnection))
            {
                string query = "INSERT INTO dbo.Projects (Title,Tasks,Deadline,Priority,Status,Note,EmployeeName)" +
                     "VALUES (@Title,@Tasks,@Deadline,@Priority,@Status,@Note,@EmployeeName)";
                SqlCommand cmd = new SqlCommand(query,Conn);
                cmd.Parameters.AddWithValue("@Title",data.Title);
                cmd.Parameters.AddWithValue("@Tasks", data.Tasks);
                cmd.Parameters.AddWithValue("@Deadline", data.Deadline);
                cmd.Parameters.AddWithValue("@Priority", data.Priority);
                cmd.Parameters.AddWithValue("@Status", data.Status);
                cmd.Parameters.AddWithValue("@Note", data.Note);
                cmd.Parameters.AddWithValue("@EmployeeName", data.EmployeeName);
                Conn.Open();
                cmd.ExecuteNonQuery();
            }

        }
        public void SaveAllData(List<Projects_Model> projectsmodel)
        {
            File.WriteAllText(path, "");
            foreach (Projects_Model model in projectsmodel)
            {
                saveInFile(model);
            }
        }
        public List<Projects_Model> ReadAllData()
        {
            List<Projects_Model> models = new List<Projects_Model>();
            using (SqlConnection Conn = new SqlConnection(dbconnection))
            {
                string query = "SELECT Title,Tasks,Deadline,Priority,Status,Note,EmployeeName FROM dbo.Projects";
                SqlCommand cmd = new SqlCommand(query,Conn);
                Conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    string title = reader["Title"].ToString();
                    string tasks = reader["Tasks"].ToString();
                    int deadline =int.Parse(reader["Deadline"].ToString());
                    string priority = reader["Priority"].ToString();
                    string status = reader["Status"].ToString();
                    string Notes = reader["Note"].ToString();
                    string employeename= reader["EmployeeName"].ToString();
                    

                    Projects_Model data = new Projects_Model(title, tasks, deadline, priority, status,employeename,Notes);
                    models.Add(data);
                }

            }
            return models;
        }
    }
}
