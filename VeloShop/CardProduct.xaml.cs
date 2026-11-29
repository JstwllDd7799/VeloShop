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
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace VeloShop
{
    /// <summary>
    /// Логика взаимодействия для CardProduct.xaml
    /// </summary>
    public partial class CardProduct : UserControl
    {
        public string Articul;
        public CardProduct(Product p)
        {
            InitializeComponent();
            Articul =p.Articul;

            prname.Text = p.Name;
            prdescript.Text = "Описание:" + p.Description;
            prcat.Text = p.Category.Select(u=>u.Tittle).FirstOrDefault();
            prcomp.Text = "Производитель:" + p.Company.Select(u=>u.Tittle).FirstOrDefault();
            prsup.Text = "Поставщик:" + p.Supplier.Select(u => u.Tittle).FirstOrDefault();
            prcount.Text = "Кол-во:" + p.CountStock.ToString();
            prsale.Text = "Скидка:"+"\n"+p.Sale.ToString()+"%";
            if (p.Sale > 0)
            {
                prprice.Foreground = Brushes.Red;
                prprice.Text = p.Price.ToString();
                prsaleprice.Text = (p.Price -(p.Price*p.Sale/100))+"руб";
            }
            else
            {
                prprice.TextDecorations = null;
                prprice.Text = p.Price + "руб";
                prsaleprice.Text = "";
            }

            if (p.Sale > 15)
            {
                cardboard.BorderBrush = (Brush)new BrushConverter().ConvertFromString("#483D8B");
            }
            if (p.CountStock <= 3)
            {
                cardgrid.Background = (Brush)new BrushConverter().ConvertFromString("#00BFFF");
            }

            var image = "/Images/" + p.Image;
            if (image == "/Images/")
            {
                image = "/Images/picture.png";
            }
            primage.Source = new BitmapImage(new Uri(image, UriKind.Relative));
        }
    }
}
