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
    public partial class CardOrder : UserControl
    {
        public int OrderId;

        public CardOrder(Orders o)
        {
            InitializeComponent();
            OrderId = o.Id;

            ordcode.Text = o.Code.ToString();
            ordadress.Text = o.DeliveryPoint.Select(x => x.Adress).FirstOrDefault() ?? "";
            orddate.Text = o.OrderDate.ToString("dd.MM.yyyy");
            ordstatus.Text = o.Status;
            orddelivery.Text = o.DeliveryDate.ToString("dd.MM.yyyy");
        }

        public void SetSelected(bool selected)
        {
            cardboard.BorderBrush = selected
                ? Brushes.Orange
                : (Brush)new BrushConverter().ConvertFromString("#6A5ACD");
        }
    }
}