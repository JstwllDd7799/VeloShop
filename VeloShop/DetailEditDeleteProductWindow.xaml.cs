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
    /// Логика взаимодействия для DetailEditDeleteProductWindow.xaml
    /// </summary>
    public partial class DetailEditDeleteProductWindow : Window
    {
        VeloShopEntities db = new VeloShopEntities();
        Product p;
        public DetailEditDeleteProductWindow(string role,string art)
        {
            InitializeComponent();
            p = db.Product.FirstOrDefault(x => x.Articul == art);
            if(role != "Администратор")
            {
                btnedit.Visibility = Visibility.Collapsed;
                txtname.IsReadOnly = true;
                txtdescr.IsReadOnly = true;
                txtprice.IsReadOnly = true;
                txtsale.IsReadOnly = true;
                txtcount.IsReadOnly = true;
                cbcat.IsHitTestVisible = false;          
                cbcomp.IsHitTestVisible = false;
                cbsup.IsHitTestVisible = false;
            }

                cbcat.ItemsSource = db.Category.ToList();
                cbcat.DisplayMemberPath = "Tittle";
                cbsup.ItemsSource = db.Supplier.ToList();
                cbsup.DisplayMemberPath = "Tittle";
                cbcomp.ItemsSource = db.Company.ToList();
                cbcomp.DisplayMemberPath = "Tittle";

                txtname.Text = p.Name;
                txtdescr.Text = p.Description;
                txtprice.Text = p.Price.ToString();
                txtcount.Text = p.CountStock.ToString();
                txtsale.Text = p.Sale.ToString();

                int catid =p.Category.First().Id;
                int compid =p.Company.First().Id;
                int supid =p.Supplier.First().Id;

                cbcat.SelectedItem=((List<Category>)cbcat.ItemsSource).FirstOrDefault(x=>x.Id==catid);
                cbcomp.SelectedItem = ((List<Company>)cbcomp.ItemsSource).FirstOrDefault(x => x.Id == compid);
                cbsup.SelectedItem = ((List<Supplier>)cbsup.ItemsSource).FirstOrDefault(x => x.Id == supid);
        }

        private void btnedit_Click(object sender, RoutedEventArgs e)
        {
            if (!int.TryParse(txtprice.Text, out int price) || !int.TryParse(txtcount.Text, out int count) || !int.TryParse(txtsale.Text, out int sale)
                || string.IsNullOrWhiteSpace(txtname.Text) || string.IsNullOrEmpty(txtdescr.Text) || cbcat.SelectedItem == null || cbcomp.SelectedItem == null || cbsup.SelectedItem == null)
            {
                MessageBox.Show("проверьте корректность заполнености полей");
                return;
            }
            if (price < 0 || sale > 100 || count < 0 || sale < 0)
            {
                MessageBox.Show("Неккоректное оформление поле цены,кол-ва или скидки");
                return;
            }
            int catid = ((Category)cbcat.SelectedItem).Id;
            int compid = ((Company)cbcomp.SelectedItem).Id;
            int supid = ((Supplier)cbsup.SelectedItem).Id;

                p.Price = price;
                p.CountStock = count;
                p.Sale = sale;
                p.Name = txtname.Text;
                p.Description = txtdescr.Text;

                p.Category.Clear();
                p.Company.Clear();
                p.Supplier.Clear();

                p.Category.Add(db.Category.FirstOrDefault(c => c.Id == catid));
                p.Supplier.Add(db.Supplier.FirstOrDefault(c => c.Id == supid));
                p.Company.Add(db.Company.FirstOrDefault(c => c.Id == compid));

                db.SaveChanges();

            MessageBox.Show("Товар изменен");
            this.Close();
        }

        private void btndelete_Click(object sender, RoutedEventArgs e)
        {
                if (db.OrderProduct.Any(o => o.IdProduct == p.Articul))
                {
                    MessageBox.Show("Нельзя удалить товар который есть в заказе");
                }
                p.Category.Clear();
                p.Supplier.Clear();
                p.Company.Clear();

                db.Product.Remove(p);
                db.SaveChanges();
            MessageBox.Show("Товар удалён");
            this.Close();
        }

        private void btncancel_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}
