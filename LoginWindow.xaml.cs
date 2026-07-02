using System;
using Microsoft.Data.SqlClient;
using System.Windows;

namespace BanquetRoomsApp
{
    public partial class LoginWindow : Window
    {
        string connectionString = @"Server=(localdb)\MSSQLLocalDB;Database=BanquetRoomsDB;Trusted_Connection=True;TrustServerCertificate=True;";

        public LoginWindow()
        {
            InitializeComponent();
        }

        private void BtnLogin_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    string query = "SELECT Id, FullName, Role FROM Users WHERE Login=@login AND Password=@password";

                    SqlCommand command = new SqlCommand(query, connection);
                    command.Parameters.AddWithValue("@login", txtLogin.Text);
                    command.Parameters.AddWithValue("@password", txtPassword.Password);

                    SqlDataReader reader = command.ExecuteReader();

                    if (reader.Read())
                    {
                        int userId = Convert.ToInt32(reader["Id"]);
                        string fullName = reader["FullName"].ToString();
                        string role = reader["Role"].ToString();

                        MainWindow mainWindow = new MainWindow(userId, fullName, role);
                        mainWindow.Show();

                        this.Close();
                    }
                    else
                    {
                        MessageBox.Show("Неверный логин или пароль");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка входа: " + ex.Message);
            }
        }
    }
}