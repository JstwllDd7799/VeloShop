using System;
using System.Collections.Generic;
using System.Data.Common;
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
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace VeloShop
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        string dbrole;
        public MainWindow(string fullname,string role)
        {
            InitializeComponent();
            dbrole = role;
            txtrole.Text = fullname+"(" +dbrole +")";
            if(dbrole != "Администратор"&& dbrole != "Менеджер")
            {
                btnOrders.Visibility = Visibility.Collapsed;
            }
            if(dbrole != "Администратор")
            {
                addproduct.Visibility = Visibility.Collapsed;
            }
            ProductLoad();
        }

        private void ProductLoad()
        {
            ProductPanel.Children.Clear();
            using (var db = new VeloShopEntities())
            {
                var products = db.Product.ToList();
                foreach (var product in products)
                {
                    CardProduct card = new CardProduct(product);
                    if(dbrole=="Администратор" || dbrole == "Менеджер")
                    {
                        card.MouseDoubleClick += Card_Click;
                    }
                    ProductPanel.Children.Add(card);
                }
            }
        }

        private void Card_Click(object sender, MouseButtonEventArgs e)
        {
            CardProduct product = (CardProduct)sender;
            DetailEditDeleteProductWindow det = new DetailEditDeleteProductWindow(dbrole,product.Articul);
            det.ShowDialog();
            ProductLoad();
        }

        private void btnExit_Click(object sender, RoutedEventArgs e)
        {
            LoginWindow log = new LoginWindow();
            log.Show();
            this.Close();
        }

        private void addproduct_Click(object sender, RoutedEventArgs e)
        {
            AddProductWindow add = new AddProductWindow();
            add.ShowDialog();
            ProductLoad();
        }

        private void btnOrders_Click(object sender, RoutedEventArgs e)
        {
            OrdersWindow orders = new OrdersWindow(dbrole);
            orders.ShowDialog();
        }
    }
}
