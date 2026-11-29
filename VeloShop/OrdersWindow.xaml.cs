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
using VeloShop;

namespace VeloShop
{
    public partial class OrdersWindow : Window
    {
        string dbrole;
        VeloShopEntities db = new VeloShopEntities();
        CardOrder selectedCard;

        public OrdersWindow(string role)
        {
            InitializeComponent();
            dbrole = role;
            loadproduct();
        }

        private void loadproduct()
        {
            db.Dispose();
            db = new VeloShopEntities();
            selectedCard = null;
            OrdersPanel.Children.Clear();

            var orders = db.Orders.ToList();
            foreach (var o in orders)
            {
                CardOrder card = new CardOrder(o);
                card.MouseLeftButtonDown += Card_Select;
                OrdersPanel.Children.Add(card);
            }
        }

        private void Card_Select(object sender, MouseButtonEventArgs e)
        {
            if (selectedCard != null)
                selectedCard.SetSelected(false);

            selectedCard = (CardOrder)sender;
            selectedCard.SetSelected(true);
        }

        private void btnAdd_Click(object sender, RoutedEventArgs e)
        {
            AddOrderWindow add = new AddOrderWindow();
            add.ShowDialog();
            loadproduct();
        }

        private void btnDetail_Click(object sender, RoutedEventArgs e)
        {
            if (selectedCard == null)
            {
                MessageBox.Show("Выберите заказ");
                return;
            }
            EditDetailOrderWindow edit = new EditDetailOrderWindow(dbrole, selectedCard.OrderId);
            edit.ShowDialog();
            loadproduct();
        }

        private void btnDelete_Click(object sender, RoutedEventArgs e)
        {
            if (selectedCard == null)
            {
                MessageBox.Show("Выберите заказ");
                return;
            }
            try
            {
                int id = selectedCard.OrderId;
                var order = db.Orders.FirstOrDefault(o => o.Id == id);
                if (order == null)
                {
                    MessageBox.Show("Заказ не найден");
                    return;
                }
                var ordprod = db.OrderProduct.Where(x => x.IdOrder == id).ToList();
                db.OrderProduct.RemoveRange(ordprod);
                order.Users.Clear();
                order.DeliveryPoint.Clear();
                db.Orders.Remove(order);
                db.SaveChanges();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка удаления: " + ex.Message);
            }
            loadproduct();
        }

        private void btnExit_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}