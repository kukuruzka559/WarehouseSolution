using System;
using System.Collections.Generic;
using System.Text;

using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace WarehouseApp.Controls
{
    /// <summary>Собственный контейнер: укладывает детей по окружности с поворотом.</summary>
    /// MeasureOverride спрашивает у детей их желаемый размер. 
    /// ArrangeOverride расставляет их по окружности через Math.Cos/Sin и поворачивает каждый RotateTransform. 
    /// Используется на OrdersPage для вкладки «Кругом»

    public class CircularPanel : Panel
    {
        protected override Size MeasureOverride(Size availableSize)
        {
            double maxW = 0, maxH = 0;
            foreach (UIElement child in InternalChildren)
            {
                child.Measure(availableSize);
                maxW = Math.Max(maxW, child.DesiredSize.Width);
                maxH = Math.Max(maxH, child.DesiredSize.Height);
            }
            double radius = maxW * InternalChildren.Count / (2 * Math.PI) + maxH;
            return new Size(radius * 2, radius * 2);
        }

        protected override Size ArrangeOverride(Size finalSize)
        {
            int n = InternalChildren.Count;
            if (n == 0) return finalSize;
            Point center = new Point(finalSize.Width / 2, finalSize.Height / 2);
            double r = Math.Min(finalSize.Width, finalSize.Height) / 2 - 40;
            double step = 360.0 / n;

            for (int i = 0; i < n; i++)
            {
                UIElement child = InternalChildren[i];
                double angle = step * i * Math.PI / 180;
                double x = center.X + r * Math.Cos(angle) - child.DesiredSize.Width / 2;
                double y = center.Y + r * Math.Sin(angle) - child.DesiredSize.Height / 2;

                child.RenderTransform = new RotateTransform(step * i,
                    child.DesiredSize.Width / 2, child.DesiredSize.Height / 2);
                child.Arrange(new Rect(new Point(x, y), child.DesiredSize));
            }
            return finalSize;
        }
    }
}