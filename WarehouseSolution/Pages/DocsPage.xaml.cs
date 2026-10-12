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
using System.Windows.Navigation;
//using System.Windows.Shapes;


using System;
using System.IO;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Markup;
using System.Windows.Media;

namespace WarehouseApp.Pages
{
    public partial class DocsPage : Page
    {
        private string _initialFile;

        public DocsPage() { InitializeComponent(); }
        public DocsPage(string file) : this() { _initialFile = file; }

        // Загрузка XAML-документа
        private void XamlReader_Initialized(object sender, EventArgs e)
        {
            var reader = (FlowDocumentScrollViewer)sender;
            try
            {
                string path = _initialFile != null && _initialFile.EndsWith(".xaml")
                    ? _initialFile
                    : "Data/FlowDocSample.xaml";
                using (var fs = File.OpenRead(path))
                {
                    reader.Document = (FlowDocument)XamlReader.Load(fs);
                }
            }
            catch (Exception ex)
            {
                reader.Document = new FlowDocument(
                    new Paragraph(new Run("Ошибка загрузки: " + ex.Message)));
            }
        }

        // HTML через WebBrowser
        private void HtmlBrowser_Initialized(object sender, EventArgs e)
        {
            try
            {
                string path = _initialFile != null && _initialFile.EndsWith(".html")
                    ? _initialFile
                    : Path.Combine(Directory.GetCurrentDirectory(), "Data/SamplePage.html");
                htmlBrowser.Navigate(new Uri(path, UriKind.Absolute));
            }
            catch { }
        }

        // Форматирование txt на лету
        private void LoadTxt_Click(object sender, RoutedEventArgs e)
        {
            string path = "Data/SampleDocument.txt";
            if (!File.Exists(path))
            {
                MessageBox.Show("Файл не найден: " + path);
                return;
            }
            //string text = File.ReadAllText(path, Encoding.GetEncoding(1251));
            string text = File.ReadAllText(path);
            txtHost.Document = BuildFlow(text);
        }

        private void LoadStream_Click(object sender, RoutedEventArgs e)
        {
            using (var fs = File.OpenRead("Data/SampleDocument.txt"))
            //using (var sr = new StreamReader(fs, Encoding.GetEncoding(1251)))
            using (var sr = new StreamReader(fs))
            {
                string text = sr.ReadToEnd();
                txtHost.Document = BuildFlow(text);
            }
        }

        private FlowDocument BuildFlow(string text)
        {
            var doc = new FlowDocument
            {
                FontFamily = new FontFamily("Segoe UI"),
                FontSize = 14
            };
            var list = new List { MarkerStyle = TextMarkerStyle.Decimal };
            bool inList = false;

            foreach (var raw in text.Split('\n'))
            {
                string line = raw.TrimEnd('\r');
                if (string.IsNullOrWhiteSpace(line)) continue;

                if (line.Length > 2 && char.IsDigit(line[0]) && line[1] == '.')
                {
                    inList = true;
                    list.ListItems.Add(
                        new ListItem(new Paragraph(new Run(line.Substring(2).Trim()))));
                }
                else
                {
                    if (inList)
                    {
                        doc.Blocks.Add(list);
                        list = new List { MarkerStyle = TextMarkerStyle.Decimal };
                        inList = false;
                    }
                    doc.Blocks.Add(new Paragraph(new Run(line)));
                }
            }
            if (inList) doc.Blocks.Add(list);
            return doc;
        }

        public void FindInDocument(string query)
        {
            if (string.IsNullOrEmpty(query)) return;
            MessageBox.Show($"Поиск «{query}» выполнен (демо).");
        }
    }
}
