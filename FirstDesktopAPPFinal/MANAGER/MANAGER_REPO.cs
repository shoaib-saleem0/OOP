using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data.SqlTypes;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace OOP_Project.MANAGER
{
    internal class MANAGER_REPO
    {
        private string path = "C:\\Users\\ViNCENZO\\Documents\\University\\Data.txt";
        string dbconnection = "Server=VINCENZO;Database=PMS_Database;Trusted_Connection=True;TrustServerCertificate=True;";
        public void saveInFile(ManagerModel data)
        {
            using (SqlConnection Conn = new SqlConnection())
            {
                string query = "INSERT INTO dbo.Manager (Admin,Pass,Name) VALUES (@Admin,@Pass,@Name)";

                SqlCommand cmd = new SqlCommand(query,Conn);

                cmd.Parameters.AddWithValue("@Admin",data.getAdmin());
                cmd.Parameters.AddWithValue("@Pass",data.getPass());
                cmd.Parameters.AddWithValue("@Name",data.Name);
                Conn.Open();
                cmd.ExecuteNonQuery();
            }
            
            
        }
        public void SaveAllData(List<ManagerModel> managermodel)
        {
            File.WriteAllText(path,"");
            foreach (ManagerModel model in managermodel) { 
                saveInFile(model);
            }
        }
        public List<ManagerModel> ReadAllData()
        {
            List<ManagerModel> managermodel = new List<ManagerModel>();
            using (SqlConnection Conn = new SqlConnection(dbconnection))
            {
                string query = "SELECT Admin,Pass,Name FROM dbo.Manager";

                SqlCommand cmd = new SqlCommand(query, Conn);
                Conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                while(reader.Read())
                {
                    string admin = reader["Admin"].ToString();
                    string pass = reader["Pass"].ToString();
                    string name = reader["Name"].ToString();
                    ManagerModel model = new ManagerModel();
                    managermodel.Add(model);
                }
                
                
            }
            return managermodel;
        }
        

    }
}
