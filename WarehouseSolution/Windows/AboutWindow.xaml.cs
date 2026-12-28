using System;
using System.Collections.Generic;
using System.Reflection;
using System.Resources;
using System.Security.Policy;
using System.Text;
using System.Windows;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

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
                string Title = rm.GetString("AboutTitle") ?? "Управление складом";
                string Purpose = rm.GetString("AboutPurpose") ?? "Проект";
                string Name = rm.GetString("AboutAuthor") ?? "Кулинич А.В.";

                AboutAuthor.Text = Name;
                AboutPurpose.Text = Purpose;
                AboutTitle.Text = Title;

            }
            catch { }
        }

        private void Ok_Click(object sender, RoutedEventArgs e) => Close();
    }
}
