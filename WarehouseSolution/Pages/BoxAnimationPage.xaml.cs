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
using System.Windows.Shapes;

namespace WarehouseApp.Pages
{
    /// <summary>
    /// Логика взаимодействия для BoxAnimationPage.xaml
    /// </summary>
    public partial class BoxAnimationPage : Page
    {
        private double _angle = 0; // Угол t
        private readonly double _radius = 150; // Радиус круга (R)
        private readonly Point _center = new Point(300, 300); // Центр вращения (X0, Y0)
        private readonly double _speed = 0.003; // Скорость вращения

        public BoxAnimationPage()
        {
            InitializeComponent();
            // Подписываемся на отрисовку каждого кадра
            CompositionTarget.Rendering += OnRender;

            ParentCanvas_SizeChanged(null, null);
        }

        private void OnRender(object sender, EventArgs e)
        {
            _angle += _speed;

            // Вычисляем координаты по формуле круга
            double x = _center.X + _radius * Math.Cos(_angle);
            double y = _center.Y + _radius * Math.Sin(_angle);

            // Смещаем Canvas с коробкой
            Canvas.SetLeft(MovingBox, x);
            Canvas.SetTop(MovingBox, y);
        }

        private void ParentCanvas_SizeChanged(object sender, SizeChangedEventArgs e)
        {
            double centerX = (MainCanvas.ActualWidth - ChildCanvas.Width) / 2;
            double centerY = (MainCanvas.ActualHeight - ChildCanvas.Height) / 2;

            Canvas.SetLeft(ChildCanvas, centerX);
            Canvas.SetTop(ChildCanvas, centerY);
        }
    }
}
