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
    /// Логика взаимодействия для AddProductWindow.xaml
    /// </summary>
    public partial class AddProductWindow : Window
    {
        VeloShopEntities db = new VeloShopEntities();

        public AddProductWindow()
        {
            InitializeComponent();

                cbcat.ItemsSource = db.Category.ToList();
                cbcat.DisplayMemberPath = "Tittle";
                cbsup.ItemsSource = db.Supplier.ToList();
                cbsup.DisplayMemberPath = "Tittle";
                cbcomp.ItemsSource = db.Company.ToList();
                cbcomp.DisplayMemberPath = "Tittle";
        }

        private void btnadd_Click(object sender, RoutedEventArgs e)
        {
            if (!int.TryParse(txtprice.Text, out int price) || !int.TryParse(txtcount.Text, out int count) ||!int.TryParse(txtsale.Text,out int sale)
                || string.IsNullOrWhiteSpace(txtname.Text) || string.IsNullOrEmpty(txtdescr.Text)||cbcat.SelectedItem==null||cbcomp.SelectedItem==null||cbsup.SelectedItem==null)
            {
                MessageBox.Show("проверьте корректность заполнености полей");
                return; 
            }
            if (price < 0 || sale > 100 || count < 0 || sale<0)
            {
                MessageBox.Show("Неккоректное оформление поле цены,кол-ва или скидки");
                return;
            }

                int catid = ((Category)cbcat.SelectedItem).Id;
                int compid = ((Company)cbcomp.SelectedItem).Id;
                int supid = ((Supplier)cbsup.SelectedItem).Id;

                Product product = new Product();
                product.Articul = Guid.NewGuid().ToString("N").Substring(0, 5).ToUpper(); ;
                product.Price = price;
                product.CountStock = count;
                product.Sale = sale;
                product.Name = txtname.Text;
                product.Description = txtdescr.Text;

                Category category = db.Category.FirstOrDefault(c => c.Id == catid);
                product.Category.Add(category);

                Supplier supplier = db.Supplier.FirstOrDefault(c => c.Id == supid);
                product.Supplier.Add(supplier);

                Company company = db.Company.FirstOrDefault(c => c.Id==compid);
                product.Company.Add(company);
    
                db.Product.Add(product);
                db.SaveChanges();
            MessageBox.Show("Товар добавлен");
            this.Close();
        }

        private void btncancel_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}
