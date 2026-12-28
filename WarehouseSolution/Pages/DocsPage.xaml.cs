using System;
using System.Collections.Generic;
using System.IO;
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

        // Загрузка XAML
        private void XamlReader_Initialized(object sender, EventArgs e)
        {
            var reader = (FlowDocumentScrollViewer)sender;
            try
            {
                string path = _initialFile != null && _initialFile.EndsWith(".xaml")
                    ? _initialFile : "Data/FlowDocSample.xaml";
                using (var fs = File.OpenRead(path))
                    reader.Document = (FlowDocument)XamlReader.Load(fs);
            }
            catch (Exception ex)
            {
                reader.Document = new FlowDocument(new Paragraph(new Run("Ошибка: " + ex.Message)));
            }
        }

        // Загрузка HTML
        private void HtmlBrowser_Initialized(object sender, EventArgs e)
        {
            try
            {
                string path = _initialFile != null && _initialFile.EndsWith(".html")
                    ? _initialFile : Path.Combine(Directory.GetCurrentDirectory(), "Data/SamplePage.html");
                htmlBrowser.Navigate(new Uri(path, UriKind.Absolute));
            }
            catch { }
        }

        // Загрузка TXT из файла
        private void LoadTxt_Click(object sender, RoutedEventArgs e)
        {
            var dlg = new Microsoft.Win32.OpenFileDialog { Filter = "TXT|*.txt|Все|*.*" };
            if (dlg.ShowDialog() != true) return;
            _rawText = File.ReadAllText(dlg.FileName);
            BuildFlow(_rawText);
        }

        // Загрузка TXT из потока
        private void LoadStream_Click(object sender, RoutedEventArgs e)
        {
            var path = "Data/SampleDocument.txt";
            if (!File.Exists(path)) { MessageBox.Show("Файл не найден: " + path); return; }
            using var sr = new StreamReader(path);
            _rawText = sr.ReadToEnd();
            BuildFlow(_rawText);
        }

        // Главный метод сборки документа
        private void BuildFlow(string text)
        {
            var doc = new FlowDocument { FontFamily = new FontFamily("Segoe UI"), FontSize = 14 };
            var toc = new List<TocEntry>();
            var list = new List { MarkerStyle = TextMarkerStyle.Decimal };
            bool inList = false;

            foreach (var raw in text.Split('\n'))
            {
                string line = raw.Trim();
                if (string.IsNullOrEmpty(line)) continue;

                // 1. Заголовок (начинается с #)
                if (line.StartsWith("#"))
                {
                    if (inList) { doc.Blocks.Add(list); list = new List { MarkerStyle = TextMarkerStyle.Decimal }; inList = false; }

                    string head = line.TrimStart('#').Trim();
                    var p = new Paragraph(new Run(head))
                    {
                        FontSize = 22,
                        FontWeight = FontWeights.Bold,
                        Foreground = Brushes.DarkBlue,
                        Margin = new Thickness(0, 15, 0, 8)
                    };
                    doc.Blocks.Add(p);
                    toc.Add(new TocEntry { Text = "▸ " + head, Target = p });
                }
                // 2. Список (ищем точку, проверяем что перед ней число)
                else if (line.Contains('.'))
                {
                    int dotIndex = line.IndexOf('.');
                    string numPart = line.Substring(0, dotIndex);

                    // Если часть до точки — это число, значит это элемент списка
                    if (int.TryParse(numPart, out _))
                    {
                        inList = true;
                        string itemText = line.Substring(dotIndex + 1).Trim();
                        var li = new ListItem(new Paragraph(new Run(itemText)));
                        list.ListItems.Add(li);
                        toc.Add(new TocEntry { Text = "       " + line, Target = li });
                    }
                    else
                    {
                        // Это не список, а просто абзац с точкой
                        if (inList) { doc.Blocks.Add(list); list = new List { MarkerStyle = TextMarkerStyle.Decimal }; inList = false; }
                        doc.Blocks.Add(new Paragraph(new Run(line)));
                    }
                }
                // 3. Обычный текст
                else
                {
                    if (inList) { doc.Blocks.Add(list); list = new List { MarkerStyle = TextMarkerStyle.Decimal }; inList = false; }
                    doc.Blocks.Add(new Paragraph(new Run(line)));
                }
            }

            if (inList) doc.Blocks.Add(list);

            txtHost.Document = doc;
            lstToc.ItemsSource = null;
            lstToc.ItemsSource = toc;
        }

        // Клик по оглавлению
        private void lstToc_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (lstToc.SelectedItem is TocEntry entry && entry.Target != null)
                entry.Target.BringIntoView();
        }

        // Поиск
        private void Find_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrEmpty(txtFind.Text)) return;

            int count = 0, idx = 0;
            while ((idx = _rawText.IndexOf(txtFind.Text, idx, StringComparison.OrdinalIgnoreCase)) != -1)
            {
                count++;
                idx += txtFind.Text.Length;
            }
            MessageBox.Show($"Найдено вхождений: {count}", "Поиск");
        }

        // Замена
        private void ReplaceAll_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrEmpty(txtFind.Text)) return;

            string newText = _rawText.Replace(txtFind.Text, txtReplace.Text);
            if (newText == _rawText) { MessageBox.Show("Ничего не найдено."); return; }

            _rawText = newText;
            BuildFlow(_rawText); // Перестраиваем документ
            MessageBox.Show("Замена выполнена.");
        }


        public void FindInDocument(string query)
        {
            if (string.IsNullOrEmpty(query)) return;
            MessageBox.Show($"Поиск «{query}» выполнен (демо).");
        }

        // Вспомогательный класс для оглавления
        public class TocEntry
        {
            public string Text { get; set; } = "";
            public FrameworkContentElement Target { get; set; }
            public override string ToString() => Text;
        }
    }
}