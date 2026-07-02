using System;
using System.Data;
using Microsoft.Data.SqlClient;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Imaging;

namespace BanquetRoomsApp
{
    public partial class MainWindow : Window
    {
        string connectionString = @"Server=(localdb)\MSSQLLocalDB;Database=BanquetRoomsDB;Trusted_Connection=True;TrustServerCertificate=True;";

        int currentUserId;
        string currentFullName;
        string currentRole;

        public MainWindow(int userId, string fullName, string role)
        {
            InitializeComponent();

            currentUserId = userId;
            currentFullName = fullName;
            currentRole = role;
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            try
            {
                txtUserInfo.Text = "Пользователь: " + currentFullName + " | Роль: " + currentRole;

                cmbStyle.Items.Add("Все");
                cmbStyle.Items.Add("Японский стиль");
                cmbStyle.Items.Add("Европейский стиль");
                cmbStyle.Items.Add("Мексиканский стиль");
                cmbStyle.SelectedIndex = 0;

                cmbSort.Items.Add("Без сортировки");
                cmbSort.Items.Add("Цена по возрастанию");
                cmbSort.Items.Add("Цена по убыванию");
                cmbSort.SelectedIndex = 0;

                if (currentRole == "Клиент")
                {
                    btnAdd.Visibility = Visibility.Collapsed;
                    btnEdit.Visibility = Visibility.Collapsed;
                    btnDelete.Visibility = Visibility.Collapsed;
                }

                LoadRooms();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки окна: " + ex.Message);
            }
        }

        private void LoadRooms()
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    string query = @"
                    SELECT 
                        Id,
                        Name AS 'Название',
                        Style AS 'Стиль',
                        Area AS 'Площадь',
                        TablesCount AS 'Столов',
                        PricePerHour AS 'Цена',
                        ImagePath AS 'Изображение',
                        Description AS 'Описание'
                    FROM Rooms
                    WHERE 1=1";

                    if (!string.IsNullOrWhiteSpace(txtSearch.Text))
                    {
                        query += " AND (Name LIKE @search OR Description LIKE @search)";
                    }

                    if (cmbStyle.SelectedItem != null && cmbStyle.SelectedItem.ToString() != "Все")
                    {
                        query += " AND Style = @style";
                    }

                    if (cmbSort.SelectedItem != null)
                    {
                        if (cmbSort.SelectedItem.ToString() == "Цена по возрастанию")
                            query += " ORDER BY PricePerHour ASC";

                        if (cmbSort.SelectedItem.ToString() == "Цена по убыванию")
                            query += " ORDER BY PricePerHour DESC";
                    }

                    SqlCommand command = new SqlCommand(query, connection);

                    if (!string.IsNullOrWhiteSpace(txtSearch.Text))
                    {
                        command.Parameters.AddWithValue("@search", "%" + txtSearch.Text + "%");
                    }

                    if (cmbStyle.SelectedItem != null && cmbStyle.SelectedItem.ToString() != "Все")
                    {
                        command.Parameters.AddWithValue("@style", cmbStyle.SelectedItem.ToString());
                    }

                    SqlDataAdapter adapter = new SqlDataAdapter(command);
                    DataTable table = new DataTable();
                    adapter.Fill(table);

                    dgRooms.ItemsSource = table.DefaultView;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки залов: " + ex.Message);
            }
        }

        private void TxtSearch_TextChanged(object sender, TextChangedEventArgs e)
        {
            LoadRooms();
        }

        private void CmbStyle_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            LoadRooms();
        }

        private void CmbSort_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            LoadRooms();
        }

        private void DgRooms_MouseDoubleClick(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            try
            {
                if (dgRooms.SelectedItem == null)
                {
                    MessageBox.Show("Выберите зал");
                    return;
                }

                DataRowView row = dgRooms.SelectedItem as DataRowView;

                MessageBox.Show(
                    "Название: " + row["Название"] +
                    "\nСтиль: " + row["Стиль"] +
                    "\nПлощадь: " + row["Площадь"] +
                    "\nСтолов: " + row["Столов"] +
                    "\nЦена: " + row["Цена"] +
                    "\nИзображение: " + row["Изображение"] +
                    "\n\nОписание:\n" + row["Описание"],
                    "Информация о зале"
                );
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка открытия подробностей: " + ex.Message);
            }
        }

        private void dgRooms_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            try
            {
                if (dgRooms.SelectedItem == null)
                    return;

                DataRowView row = dgRooms.SelectedItem as DataRowView;

                string image = row["Изображение"].ToString();

                imgRoom.Source = new BitmapImage(new Uri(image, UriKind.Relative));
            }
            catch (Exception)
            {
            }
        }

        private void BtnAdd_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    string query = @"
            INSERT INTO Rooms
            (Name, Style, Area, TablesCount, PricePerHour, ImagePath, Description)
            VALUES
            (@name, @style, @area, @tables, @price, @image, @description)";

                    SqlCommand command = new SqlCommand(query, connection);

                    command.Parameters.AddWithValue("@name", txtName.Text);
                    command.Parameters.AddWithValue("@style", txtStyle.Text);
                    command.Parameters.AddWithValue("@area", Convert.ToInt32(txtArea.Text));
                    command.Parameters.AddWithValue("@tables", Convert.ToInt32(txtTables.Text));
                    command.Parameters.AddWithValue("@price", Convert.ToDecimal(txtPrice.Text));
                    command.Parameters.AddWithValue("@image", txtImage.Text);
                    command.Parameters.AddWithValue("@description", txtDescription.Text);

                    command.ExecuteNonQuery();

                    MessageBox.Show("Зал успешно добавлен!");

                    ClearFields();

                    LoadRooms();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка добавления: " + ex.Message);
            }
        }

        private void BtnEdit_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Редактирование сделаем следующим шагом");
        }

        private void BtnDelete_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Удаление сделаем следующим шагом");
        }

        private void BtnChangeUser_Click(object sender, RoutedEventArgs e)
        {
            LoginWindow loginWindow = new LoginWindow();
            loginWindow.Show();
            this.Close();
        }

        private void ClearFields()
        {
            txtName.Clear();
            txtStyle.Clear();
            txtArea.Clear();
            txtTables.Clear();
            txtPrice.Clear();
            txtImage.Clear();
            txtDescription.Clear();
        }

    }
}