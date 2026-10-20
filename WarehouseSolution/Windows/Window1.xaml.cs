using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;


using System;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;



namespace WarehouseApp.Windows
{
    /// <summary>
    /// Логика взаимодействия для Window1.xaml
    /// </summary>
    public partial class Window1 : Window
    {
        public Window1()
        {
            InitializeComponent();

            //this.ShowInTaskbar = false;

            //теже картинки

            var dg = new DrawingGroup();
            try
            {
                var img = new BitmapImage(new Uri("Images/rose.png", UriKind.Relative));
                dg.Children.Add(new ImageDrawing(img, new Rect(0, 0, 250, 180)));
                dg.Children.Add(new ImageDrawing(img, new Rect(260, 0, 120, 90)));
                dg.Children.Add(new ImageDrawing(img, new Rect(260, 100, 120, 90)));
            }
            catch { }

            var di = new DrawingImage(dg);
            di.Freeze();
            imgHost.Source = di;
            imgHost.Stretch = Stretch.Fill;
        }
    }
}
