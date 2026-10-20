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

        private string _rawText = "";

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
            var dlg = new Microsoft.Win32.OpenFileDialog
            {
                Title = "Выберите текстовый файл",
                Filter = "Текстовые файлы (*.txt)|*.txt|Все файлы (*.*)|*.*"
            };
            if (dlg.ShowDialog() != true) return;

            _rawText = File.ReadAllText(dlg.FileName);
            txtHost.Document = BuildFlow(_rawText);
        }

        private void LoadStream_Click(object sender, RoutedEventArgs e)
        {
            using (var fs = File.OpenRead("Data/SampleDocument.txt"))
            using (var sr = new StreamReader(fs))
            {
                _rawText = sr.ReadToEnd(); // ← запоминаем
            }
            txtHost.Document = BuildFlow(_rawText);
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

                if (line.Length > 2 && char.IsDigit(line[0]) && (line[1] == '.' || line[2] == '.'))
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

        // ============== Find / Replace ==============

        private void Find_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrEmpty(txtFind.Text))
            {
                MessageBox.Show("Введите текст для поиска.");
                return;
            }

            int count = 0, idx = 0;
            while ((idx = _rawText.IndexOf(txtFind.Text, idx,
                       System.StringComparison.OrdinalIgnoreCase)) != -1)
            {
                count++;
                idx += txtFind.Text.Length;
            }

            MessageBox.Show($"Найдено вхождений: {count}", "Поиск",
                MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void ReplaceAll_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrEmpty(txtFind.Text))
            {
                MessageBox.Show("Введите текст для поиска.");
                return;
            }

            // Простейшая замена в строке — форматирование документа пересобирается с нуля
            string newText = _rawText.Replace(txtFind.Text, txtReplace.Text);

            if (newText == _rawText)
            {
                MessageBox.Show("Ничего не найдено.", "Замена");
                return;
            }

            _rawText = newText;
            txtHost.Document = BuildFlow(_rawText); // перерисовываем документ

            MessageBox.Show("Замена выполнена.", "Замена",
                MessageBoxButton.OK, MessageBoxImage.Information);
        }
    }
}
