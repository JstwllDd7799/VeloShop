using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.Remoting.Metadata.W3cXsd2001;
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
using System.Xml.Linq;

namespace VeloShop
{
    public partial class EditDetailOrderWindow : Window
    {
        VeloShopEntities db = new VeloShopEntities();
        Orders or;

        public EditDetailOrderWindow(string role, int id)
        {
            InitializeComponent();
            or = db.Orders.FirstOrDefault(x => x.Id == id);

            cbAdress.ItemsSource = db.DeliveryPoint.ToList();
            cbAdress.DisplayMemberPath = "Adress";

            dpOrder.SelectedDate = or.OrderDate;
            dpDelivery.SelectedDate = or.DeliveryDate;

            var point = or.DeliveryPoint.FirstOrDefault();
            if (point != null)
            {
                cbAdress.SelectedItem = ((System.Collections.Generic.List<DeliveryPoint>)cbAdress.ItemsSource)
                    .FirstOrDefault(x => x.Id == point.Id);
            }

            string status = (or.Status ?? "").Trim();
            cbStatus.SelectedItem = cbStatus.Items.Cast<ComboBoxItem>()
                .FirstOrDefault(x => x.Content.ToString() == status);

            if (role != "Администратор")
            {
                cbAdress.IsEnabled = false;
                cbStatus.IsEnabled = false;
                dpOrder.IsEnabled = false;
                dpDelivery.IsEnabled = false;
                btnSave.Visibility = Visibility.Collapsed;
            }
        }

        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            if (cbAdress.SelectedItem == null || cbStatus.SelectedItem == null
                || dpOrder.SelectedDate == null || dpDelivery.SelectedDate == null)
            {
                MessageBox.Show("Заполните все поля");
                return;
            }
            if (dpOrder.SelectedDate > dpDelivery.SelectedDate)
            {
                MessageBox.Show("Дата заказа не может быть больше даты доставки");
                return;
            }
            if (dpDelivery.SelectedDate > DateTime.Now.AddYears(2) || dpOrder.SelectedDate > DateTime.Now.AddYears(2))
            {
                MessageBox.Show("Дата заказа или доставки не может превышать 2 года");
                return;
            }

            try
            {
                var point = (DeliveryPoint)cbAdress.SelectedItem;

                or.OrderDate = dpOrder.SelectedDate.Value;
                or.DeliveryDate = dpDelivery.SelectedDate.Value;
                or.Status = ((ComboBoxItem)cbStatus.SelectedItem).Content.ToString();

                or.DeliveryPoint.Clear();
                or.DeliveryPoint.Add(point);

                db.SaveChanges();
                MessageBox.Show("Заказ сохранен");
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.InnerException?.Message ?? ex.Message);
            }
        }

        private void btncancel_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}