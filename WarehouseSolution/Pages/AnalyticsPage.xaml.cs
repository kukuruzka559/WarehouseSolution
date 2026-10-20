using System;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace WarehouseApp.Pages
{
    public partial class AnalyticsPage : Page
    {
        public AnalyticsPage()
        {
            InitializeComponent();
            DrawChart();
            DrawImages();
        }

        bool isOpenDoterWindow = false;

        // GeometryDrawing — график sin/cos
        //private void DrawChart()
        //{
        //    const int N = 60;
        //    var group = new DrawingGroup();

        //    // Фон
        //    group.Children.Add(new GeometryDrawing
        //    {
        //        Geometry = new RectangleGeometry(new Rect(0, 0, 1, 1)),
        //        Brush = Brushes.WhiteSmoke,
        //        Pen = new Pen(Brushes.Black, 0.003)
        //    });

        //    // Сетка
        //    var grid = new GeometryGroup();
        //    for (int i = 1; i < 10; i++)
        //    {
        //        grid.Children.Add(new LineGeometry(
        //            new Point(0, i * 0.1), new Point(1, i * 0.1)));
        //        grid.Children.Add(new LineGeometry(
        //            new Point(i * 0.1, 0), new Point(i * 0.1, 1)));
        //    }
        //    group.Children.Add(new GeometryDrawing
        //    {
        //        Geometry = grid,
        //        Pen = new Pen(Brushes.LightGray, 0.002)
        //    });

        //    // Синус — линиями
        //    var sinGroup = new GeometryGroup();
        //    for (int i = 0; i < N; i++)
        //    {
        //        double a1 = Math.PI * 2 * i / N;
        //        double a2 = Math.PI * 2 * (i + 1) / N;
        //        sinGroup.Children.Add(new LineGeometry(
        //            new Point((double)i / N, 0.5 - Math.Sin(a1) / 2),
        //            new Point((double)(i + 1) / N, 0.5 - Math.Sin(a2) / 2)));
        //    }
        //    group.Children.Add(new GeometryDrawing
        //    {
        //        Geometry = sinGroup,
        //        Pen = new Pen(Brushes.Blue, 0.004)
        //    });

        //    // Косинус — точками
        //    var cosGroup = new GeometryGroup();
        //    for (int i = 0; i <= N; i++)
        //    {
        //        double a = Math.PI * 2 * i / N;
        //        cosGroup.Children.Add(new EllipseGeometry(
        //            new Point((double)i / N, 0.5 - Math.Cos(a) / 2), 0.008, 0.008));
        //    }
        //    group.Children.Add(new GeometryDrawing
        //    {
        //        Geometry = cosGroup,
        //        Brush = Brushes.Green,
        //        Pen = new Pen(Brushes.Green, 0.004)
        //    });

        //    chartImage.Source = new DrawingImage(group);
        //}

        //private void DrawChart()
        //{
        //    // Точки: месяц + количество заказов
        //    var data = new (string month, int count)[]
        //    {
        //        ("Август",    550),
        //        ("Сентябрь",  780),
        //        ("Октябрь",   736)
        //    };

        //    var dg = new DrawingGroup();

        //    // 1. Фон
        //    dg.Children.Add(new GeometryDrawing
        //    {
        //        Geometry = new RectangleGeometry(new Rect(0, 0, 1, 1)),
        //        Brush = Brushes.WhiteSmoke,
        //        Pen = new Pen(Brushes.Black, 0.004)
        //    });

        //    // 2. Сетка (горизонтальные линии)
        //    var grid = new GeometryGroup();
        //    for (int i = 1; i <= 9; i++)
        //        grid.Children.Add(new LineGeometry(
        //            new Point(0, i * 0.1), new Point(1, i * 0.1)));
        //    dg.Children.Add(new GeometryDrawing
        //    {
        //        Geometry = grid,
        //        Pen = new Pen(Brushes.LightGray, 0.002)
        //    });

        //    // 3. Линия графика + точки
        //    int max = 780;
        //    var line = new GeometryGroup();
        //    Point[] pts = new Point[data.Length];

        //    for (int i = 0; i < data.Length; i++)
        //    {
        //        double x = 0.15 + i * 0.35;
        //        double y = 0.9 - (double)data[i].count / max * 0.8;
        //        pts[i] = new Point(x, y);
        //    }

        //    // Соединяем точки линиями
        //    for (int i = 0; i < pts.Length - 1; i++)
        //        line.Children.Add(new LineGeometry(pts[i], pts[i + 1]));

        //    // Рисуем сами точки
        //    foreach (var p in pts)
        //        line.Children.Add(new EllipseGeometry(p, 0.02, 0.02));

        //    dg.Children.Add(new GeometryDrawing
        //    {
        //        Geometry = line,
        //        Brush = Brushes.Red,
        //        Pen = new Pen(Brushes.Blue, 0.006)
        //    });

        //    // 4. Подписи месяцев (через FormattedText)
        //    var labels = new GeometryGroup();
        //    for (int i = 0; i < data.Length; i++)
        //    {
        //        var ft = new FormattedText(
        //            data[i].month,
        //            System.Globalization.CultureInfo.CurrentCulture,
        //            FlowDirection.LeftToRight,
        //            new Typeface("Segoe UI"),
        //            0.06,
        //            Brushes.Black);

        //        // Центрируем над точкой
        //        var origin = new Point(pts[i].X - 0.05, 0.93);
        //        labels.Children.Add(ft.BuildGeometry(origin));
        //    }
        //    dg.Children.Add(new GeometryDrawing
        //    {
        //        Geometry = labels,
        //        Brush = Brushes.Black
        //    });

        //    var di = new DrawingImage(dg);
        //    di.Freeze();
        //    chartImage.Source = di;
        //    chartImage.Width = 500;
        //    chartImage.Height = 250;
        //}
        // Вспомогательный метод для создания текста
        private Geometry CreateText(string text, double x, double y)
        {
            var ft = new FormattedText(
                text,
                CultureInfo.CurrentCulture,
                System.Windows.FlowDirection.LeftToRight,
                new Typeface("Segoe UI"),
                16,
                Brushes.Black,
                1.25);

            // Строим геометрию текста по координатам X, Y
            return ft.BuildGeometry(new System.Windows.Point(x, y));
        }
    
        private void DrawChart()
        {
            var dg = new DrawingGroup();

            // Размеры нашего графика
            double leftMargin = 120;  // Отступ слева для цифр
            double bottomMargin = 350; // Линия X (ось абсцисс)
            double topMargin = 50;     // Верхняя граница

            // 1. РИСУЕМ СЕТКУ И ОСИ (Линии)
            var lines = new GeometryGroup();

            // Вертикальная ось Y
            lines.Children.Add(new LineGeometry(new System.Windows.Point(leftMargin, topMargin),
                                                new System.Windows.Point(leftMargin, bottomMargin)));
            // Горизонтальная ось X
            lines.Children.Add(new LineGeometry(new System.Windows.Point(leftMargin, bottomMargin),
                                                new System.Windows.Point(650, bottomMargin)));

            // Горизонтальные линии сетки (200, 300, 400)
            lines.Children.Add(new LineGeometry(new System.Windows.Point(leftMargin, 275), new System.Windows.Point(650, 275)));
            lines.Children.Add(new LineGeometry(new System.Windows.Point(leftMargin, 200), new System.Windows.Point(650, 200)));
            lines.Children.Add(new LineGeometry(new System.Windows.Point(leftMargin, 125), new System.Windows.Point(650, 125)));
            lines.Children.Add(new LineGeometry(new System.Windows.Point(leftMargin, 50), new System.Windows.Point(650, 50)));

            // Добавляем линии на холст
            dg.Children.Add(new GeometryDrawing
            {
                Geometry = lines,
                Pen = new Pen(Brushes.Black, 1) // Черная обводка толщиной 1
            });

            // 2. РИСУЕМ ТОЧКИ И ЛИНИЮ ГРАФИКА
            // Данные: (X, Y) для сентября, октября, ноября
            // Сентябрь (350) -> X=250, Y=87
            // Октябрь (280) -> X=400, Y=140
            // Ноябрь (400) -> X=550, Y=50
            var graphLines = new GeometryGroup();

            // Соединяем точки линией
            graphLines.Children.Add(new LineGeometry(new System.Windows.Point(250, 87), new System.Windows.Point(400, 140)));
            graphLines.Children.Add(new LineGeometry(new System.Windows.Point(400, 140), new System.Windows.Point(550, 50)));

            // Рисуем кружочки (точки)
            graphLines.Children.Add(new EllipseGeometry(new System.Windows.Point(250, 87), 10, 10));
            graphLines.Children.Add(new EllipseGeometry(new System.Windows.Point(400, 140), 10, 10));
            graphLines.Children.Add(new EllipseGeometry(new System.Windows.Point(550, 50), 10, 10));

            dg.Children.Add(new GeometryDrawing
            {
                Geometry = graphLines,
                Pen = new Pen(Brushes.Black, 2), // Черная линия графика
                Brush = new SolidColorBrush(Color.FromRgb(100, 150, 240)) // Синие точки
            });

            // 3. РИСУЕМ ТЕКСТ (Подписи)
            var textGroup = new GeometryGroup();

            // Подписи по оси Y (цифры)
            textGroup.Children.Add(CreateText("100", 75, 265));
            textGroup.Children.Add(CreateText("200", 75, 190));
            textGroup.Children.Add(CreateText("300", 75, 115));
            textGroup.Children.Add(CreateText("400", 75, 40));

            // Подписи по оси X (Месяцы)
            textGroup.Children.Add(CreateText("Сентябрь", 200, 370));
            textGroup.Children.Add(CreateText("Октябрь", 350, 370));
            textGroup.Children.Add(CreateText("Ноябрь", 500, 370));

            // Названия осей
            textGroup.Children.Add(CreateText("Количество заказов", -100, 180));
            textGroup.Children.Add(CreateText("Месяц", 320, 420));

            dg.Children.Add(new GeometryDrawing
            {
                Geometry = textGroup,
                Brush = Brushes.Black
            });

            // 4. ОТПРАВЛЯЕМ НА ЭКРАН
            var di = new DrawingImage(dg);
            di.Freeze();
            chartImage.Source = di;
            chartImage.Width = 700;
            chartImage.Height = 450;
        }



        // ImageDrawing — наложение картинок
        private void DrawImages()
        {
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
            imageDrawingHost.Source = di;
            imageDrawingHost.Stretch = Stretch.None;
        }

        private void Button_Click_Open(object sender, RoutedEventArgs e)
        {
            if (!isOpenDoterWindow)
            {
                isOpenDoterWindow = true;
                var dotWindow = new WarehouseApp.Windows.Window1();
                dotWindow.Show();
            }
            

        }
    }
}