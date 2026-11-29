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
using System.Xml.Serialization;
using static System.Runtime.CompilerServices.RuntimeHelpers;

namespace VeloShop
{
    public partial class AddOrderWindow : Window
    {
        VeloShopEntities db = new VeloShopEntities();
        int code;

        public AddOrderWindow()
        {
            InitializeComponent();

            cbAdress.ItemsSource = db.DeliveryPoint.ToList();
            cbAdress.DisplayMemberPath = "Adress";
            cbStatus.SelectedIndex = 0;
            dpOrder.SelectedDate = DateTime.Now;
            dpDelivery.SelectedDate = DateTime.Now.AddDays(2);

            code = GenerateCode();
        }

        private int GenerateCode()
        {
            var rnd = new Random();
            int c;
            do
            {
                c = rnd.Next(100, 1000);
            }
            while (db.Orders.Any(x => x.Code == c));
            return c;
        }

        private void btnadd_Click(object sender, RoutedEventArgs e)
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
                DeliveryPoint point = (DeliveryPoint)cbAdress.SelectedItem;

                Orders order = new Orders();
                order.Id = db.Orders.Any() ? db.Orders.Max(x => x.Id) + 1 : 1;
                order.OrderDate = dpOrder.SelectedDate.Value;
                order.DeliveryDate = dpDelivery.SelectedDate.Value;
                order.Code = code;
                order.Status = ((ComboBoxItem)cbStatus.SelectedItem).Content.ToString();
                order.DeliveryPoint.Add(point);

                db.Orders.Add(order);
                db.SaveChanges();
                MessageBox.Show("Заказ добавлен");
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка добавления: " + ex.Message);
            }
        }

        private void btncancel_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}