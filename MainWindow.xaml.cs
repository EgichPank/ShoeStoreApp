using System;
using System.Data.SqlClient;
using System.Windows;

namespace ShoeStoreApp
{
    public partial class MainWindow : Window
    {
        string connStr = @"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=ShoeStore;Integrated Security=True";

        public MainWindow()
        {
            InitializeComponent();
        }

        private void Login_Click(object sender, RoutedEventArgs e)
        {
            string login = txtLogin.Text;
            string pass = txtPassword.Password;

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand($"SELECT Role, FullName FROM Users WHERE Login='{login}' AND Password='{pass}'", conn);
                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    string role = reader["Role"].ToString();
                    string fullName = reader["FullName"].ToString();

                    MessageBox.Show("Добро пожаловать! Роль: " + role);

                    // ПЕРЕДАЁМ ДАННЫЕ В ОКНО ТОВАРОВ
                    ProductsWindow productsWindow = new ProductsWindow(fullName, role);
                    productsWindow.Show();
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Неверный логин или пароль");
                }
            }
        }

        private void Guest_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Вы вошли как гость");

            // ГОСТЬ: ФИО = "Гость", Роль = "Guest"
            ProductsWindow productsWindow = new ProductsWindow("Гость", "Guest");
            productsWindow.Show();
            this.Close();
        }
    }
}