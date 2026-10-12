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

using System.Reflection;
using System.Resources;
using System.Windows;

namespace WarehouseApp.Windows
{
    public partial class AboutWindow : Window
    {
        public AboutWindow()
        {
            InitializeComponent();
            try
            {
                var rm = new ResourceManager(
                    "WarehouseApp.Resources.StringTable",
                    Assembly.GetExecutingAssembly());
                Title = rm.GetString("AboutTitle") ?? "О программе";
            }
            catch { Title = "О программе"; }
        }

        private void Ok_Click(object sender, RoutedEventArgs e) => Close();
    }
}
