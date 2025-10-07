using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.SqlClient;
using System.Linq.Expressions;

namespace CafeShopManagementSystem
{
    class AdminUsersData
    {
        SqlConnection connect = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\John Kenneth Lacorte\OneDrive\Documents\cafe.mdf;Integrated Security=True;Connect Timeout=30");
        public int ID { set; get; }
        public string Username { set; get; }
        public string Password { set; get; }
        public string Role { set; get; }
        public string Status { set; get; }

        public string Image { set; get; }
        public string DateRegistered { set; get; }

        public List<AdminUsersData> usersListData()
        {
            List<AdminUsersData> listData = new List<AdminUsersData>();

            if (connect.State != ConnectionState.Open)
            {
                try
                {
                    connect.Open();

                    string selectData = "SELECT * FROM users";

                    using (SqlCommand cmd = new SqlCommand(selectData, connect))
                    {
                        SqlDataReader reader = cmd.ExecuteReader();
                        while (reader.Read())
                        {
                            AdminUsersData usersData = new AdminUsersData();
                            usersData.ID = (int)reader["id"];
                            usersData.Username = reader["username"].ToString();
                            usersData.Password = reader["password"].ToString();
                            usersData.Role = reader["role"].ToString();
                            usersData.Status = reader["status"].ToString();
                            usersData.Image = reader["profile_image"].ToString();
                            usersData.DateRegistered = reader["date_reg"].ToString();

                            listData.Add(usersData);

                        }
                    }
                    }catch(Exception ex)
                {
                    Console.WriteLine("Connection Failed: " + ex);
                }
                finally
                {
                     connect.Close();
                }                  
            }
            return listData;

        }
    }
}
