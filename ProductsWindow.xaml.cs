using System.Data;
using System.Data.SqlClient;
using System.Windows;

namespace ShoeStoreApp
{
    public partial class ProductsWindow : Window
    {
        string connStr = @"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=ShoeStore;Integrated Security=True";
        string userFullName = "";
        string userRole = "";

        // КОНСТРУКТОР С ПАРАМЕТРАМИ
        public ProductsWindow(string fullName, string role)
        {
            InitializeComponent();
            userFullName = fullName;
            userRole = role;

            // Устанавливаем текст в правом верхнем углу
            lblUserInfo.Text = $"{userFullName} ({userRole})";

            LoadProducts();
        }

        private void LoadProducts()
        {
            string sql = "SELECT Name, Price, Quanity FROM Products";
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();
                SqlDataAdapter da = new SqlDataAdapter(sql, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgProducts.ItemsSource = dt.DefaultView;
            }
        }

        private void btnBack_Click(object sender, RoutedEventArgs e)
        {
            MainWindow loginWindow = new MainWindow();
            loginWindow.Show();
            this.Close();
        }
    } 
}