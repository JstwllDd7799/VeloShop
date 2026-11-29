using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace VeloShop
{
    /// <summary>
    /// Логика взаимодействия для LoginWindow.xaml
    /// </summary>
    public partial class LoginWindow : Window
    {
        public LoginWindow()
        {
            InitializeComponent();
        }

        private void btnGuest_Click(object sender, RoutedEventArgs e)
        {
            VeloShopEntities db = new VeloShopEntities();
            if (db != null)
            {
                MainWindow main = new MainWindow("", "Гость");
                main.Show();
                this.Close();
            }
            else
            {
                MessageBox.Show("Ошибка подключение к бд,войти не получится!","ошибка");
            }
        }

        private void btnExit_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        private void btnLogin_Click(object sender, RoutedEventArgs e)
        {
            string login = txtLogin.Text;
            string pass = txtPass.Text;
            try
            {
                using (var db = new VeloShopEntities())
                {
                    var user = db.Users.FirstOrDefault(u => u.Login == login && u.Password == pass);

                    string fullname = user.Fullname;
                    string role = user.Role.Select(u => u.Tittle).FirstOrDefault();
                    MainWindow main = new MainWindow(fullname, role);
                    main.Show();
                    this.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}
