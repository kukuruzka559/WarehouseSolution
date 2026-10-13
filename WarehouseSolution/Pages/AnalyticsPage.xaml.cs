using System;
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

        private void DrawChart()
        {
            // Точки: месяц + количество заказов
            var data = new (string month, int count)[]
            {
                ("Август",    550),
                ("Сентябрь",  780),
                ("Октябрь",   736)
            };

            var dg = new DrawingGroup();

            // 1. Фон
            dg.Children.Add(new GeometryDrawing
            {
                Geometry = new RectangleGeometry(new Rect(0, 0, 1, 1)),
                Brush = Brushes.WhiteSmoke,
                Pen = new Pen(Brushes.Black, 0.004)
            });

            // 2. Сетка (горизонтальные линии)
            var grid = new GeometryGroup();
            for (int i = 1; i <= 9; i++)
                grid.Children.Add(new LineGeometry(
                    new Point(0, i * 0.1), new Point(1, i * 0.1)));
            dg.Children.Add(new GeometryDrawing
            {
                Geometry = grid,
                Pen = new Pen(Brushes.LightGray, 0.002)
            });

            // 3. Линия графика + точки
            int max = 780;
            var line = new GeometryGroup();
            Point[] pts = new Point[data.Length];

            for (int i = 0; i < data.Length; i++)
            {
                double x = 0.15 + i * 0.35;
                double y = 0.9 - (double)data[i].count / max * 0.8;
                pts[i] = new Point(x, y);
            }

            // Соединяем точки линиями
            for (int i = 0; i < pts.Length - 1; i++)
                line.Children.Add(new LineGeometry(pts[i], pts[i + 1]));

            // Рисуем сами точки
            foreach (var p in pts)
                line.Children.Add(new EllipseGeometry(p, 0.02, 0.02));

            dg.Children.Add(new GeometryDrawing
            {
                Geometry = line,
                Brush = Brushes.Red,
                Pen = new Pen(Brushes.Blue, 0.006)
            });

            // 4. Подписи месяцев (через FormattedText)
            var labels = new GeometryGroup();
            for (int i = 0; i < data.Length; i++)
            {
                var ft = new FormattedText(
                    data[i].month,
                    System.Globalization.CultureInfo.CurrentCulture,
                    FlowDirection.LeftToRight,
                    new Typeface("Segoe UI"),
                    0.06,
                    Brushes.Black);

                // Центрируем над точкой
                var origin = new Point(pts[i].X - 0.05, 0.93);
                labels.Children.Add(ft.BuildGeometry(origin));
            }
            dg.Children.Add(new GeometryDrawing
            {
                Geometry = labels,
                Brush = Brushes.Black
            });

            var di = new DrawingImage(dg);
            di.Freeze();
            chartImage.Source = di;
            chartImage.Width = 500;
            chartImage.Height = 250;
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
    }
}