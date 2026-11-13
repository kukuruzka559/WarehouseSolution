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

using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Media.Media3D;
using System.Windows.Threading;

namespace WarehouseApp.Pages
{
    /// <summary>
    /// Логика взаимодействия для ThreeDPage.xaml
    /// </summary>
    public partial class ThreeDPage : Page
    {
        // Размеры коробки
        double boxWidth = 2.0;
        double boxHeight = 1.4;
        double boxDepth = 1.5;

        // Элементы вращения
        AxisAngleRotation3D rotateX;
        AxisAngleRotation3D rotateY;

        // Перемещение объекта
        TranslateTransform3D move;

        // Масштабирование объекта
        ScaleTransform3D scale;

        // Управление мышью
        bool mousePressed = false;
        Point lastMousePosition;

        // Анимация движения
        DispatcherTimer timer;
        double angle = 0;

        // Радиус окружности
        double radius = 1.0;

        public ThreeDPage()
        {
            InitializeComponent();

            // Загружаем фоновые изображения
            LoadBackgrounds();

            // Создаем трехмерную сцену
            CreateScene();

            // Настраиваем таймер
            timer = new DispatcherTimer();
            timer.Interval = TimeSpan.FromMilliseconds(16);
            timer.Tick += Timer_Tick;
        }

        // =========================================
        // ЗАГРУЗКА ФОНОВ
        // =========================================

        void LoadBackgrounds()
        {
            //try
            //{
            //    Background1.Source = new BitmapImage(
            //        new Uri("pack://application:,,,/Images/background1.jpg"));
            //}
            //catch
            //{
            //    Background1.Source = null;
            //}

            //try
            //{
            //    Background2.Source = new BitmapImage(
            //        new Uri("pack://application:,,,/Images/background2.jpg"));
            //}
            //catch
            //{
            //    Background2.Source = null;
            //}
        }

        // =========================================
        // СОЗДАНИЕ ТРЕХМЕРНОЙ СЦЕНЫ
        // =========================================

        void CreateScene()
        {
            // Камера
            PerspectiveCamera camera = new PerspectiveCamera();

            //camera.Position = new Point3D(0, 2.2, 6);
            //camera.LookDirection = new Vector3D(0, -0.2, -6);
            camera.Position = new Point3D(0, 0, 6);
            camera.LookDirection = new Vector3D(0, 0, -6);
            camera.UpDirection = new Vector3D(0, 1, 0);
            camera.FieldOfView = 85;

            SceneViewport.Camera = camera;

            // Группа источников света
            Model3DGroup lights = new Model3DGroup();

            // Первый источник - направленный свет
            DirectionalLight light1 = new DirectionalLight();

            light1.Color = Colors.Yellow;
            light1.Direction = new Vector3D(-1, -2, -3);

            lights.Children.Add(light1);

            // Второй источник - точечный свет
            PointLight light2 = new PointLight();

            light2.Color = Colors.Blue;
            light2.Position = new Point3D(2, 3, 3);

            lights.Children.Add(light2);

            // Добавляем освещение на сцену
            ModelVisual3D lightVisual = new ModelVisual3D();

            lightVisual.Content = lights;

            SceneViewport.Children.Add(lightVisual);

            // Группа трехмерных объектов
            Model3DGroup objects = new Model3DGroup();

            // Загружаем текстуру картона
            Material cardboard = GetCardboardMaterial();

            // Создаем коробку
            CreateBox(objects, cardboard);

            // Создаем первую створку
            CreateFirstFlap(objects, cardboard);

            // Создаем вторую створку
            CreateSecondFlap(objects, cardboard);

            // Создаем визуальный объект
            ModelVisual3D objectVisual = new ModelVisual3D();

            objectVisual.Content = objects;

            // Вращение вокруг осей
            rotateX = new AxisAngleRotation3D(
                new Vector3D(1, 0, 0), 0);

            rotateY = new AxisAngleRotation3D(
                new Vector3D(0, 1, 0), 0);

            RotateTransform3D rotationX =
                new RotateTransform3D(rotateX);

            RotateTransform3D rotationY =
                new RotateTransform3D(rotateY);

            // Масштабирование
            scale = new ScaleTransform3D(1, 1, 1);

            // Перемещение
            move = new TranslateTransform3D();

            // Объединяем все преобразования
            Transform3DGroup transform = new Transform3DGroup();

            transform.Children.Add(rotationX);
            transform.Children.Add(rotationY);
            transform.Children.Add(scale);
            transform.Children.Add(move);


            objectVisual.Transform = transform;

            // Добавляем объект на сцену
            SceneViewport.Children.Add(objectVisual);
        }

        // =========================================
        // МАТЕРИАЛ И ТЕКСТУРА КАРТОНА
        // =========================================

        Material GetCardboardMaterial()
        {
            try
            {
                BitmapImage texture = new BitmapImage(
                    new Uri("pack://application:,,,/Images/cardboard.jpg"));

                ImageBrush brush = new ImageBrush(texture);

                brush.Stretch = Stretch.Fill;

                return new DiffuseMaterial(brush);
            }
            catch
            {
                // Если текстуры нет, используем коричневый цвет
                SolidColorBrush brush = new SolidColorBrush(
                    Color.FromRgb(160, 105, 55));

                return new DiffuseMaterial(brush);
            }
        }

        // =========================================
        // СОЗДАНИЕ ПРЯМОУГОЛЬНОЙ ПОВЕРХНОСТИ
        // =========================================

        void AddQuad(
            Model3DGroup group,
            Point3D p1,
            Point3D p2,
            Point3D p3,
            Point3D p4,
            Material material)
        {
            MeshGeometry3D mesh = new MeshGeometry3D();

            // Координаты четырех вершин
            mesh.Positions.Add(p1);
            mesh.Positions.Add(p2);
            mesh.Positions.Add(p3);
            mesh.Positions.Add(p4);

            // Текстурные координаты
            mesh.TextureCoordinates.Add(new Point(0, 1));
            mesh.TextureCoordinates.Add(new Point(1, 1));
            mesh.TextureCoordinates.Add(new Point(1, 0));
            mesh.TextureCoordinates.Add(new Point(0, 0));

            // Нормаль поверхности
            Vector3D normal = Vector3D.CrossProduct(
                p2 - p1,
                p3 - p1);

            normal.Normalize();

            mesh.Normals.Add(normal);
            mesh.Normals.Add(normal);
            mesh.Normals.Add(normal);
            mesh.Normals.Add(normal);

            // Два треугольника образуют прямоугольник
            mesh.TriangleIndices.Add(0);
            mesh.TriangleIndices.Add(1);
            mesh.TriangleIndices.Add(2);

            mesh.TriangleIndices.Add(0);
            mesh.TriangleIndices.Add(2);
            mesh.TriangleIndices.Add(3);

            GeometryModel3D model = new GeometryModel3D();

            model.Geometry = mesh;
            model.Material = material;
            model.BackMaterial = material;

            group.Children.Add(model);
        }

        // =========================================
        // СОЗДАНИЕ ОСНОВНОЙ КОРОБКИ
        // =========================================

        void CreateBox(Model3DGroup group, Material material)
        {
            double x = boxWidth / 2;
            double y = boxHeight / 2;
            double z = boxDepth / 2;

            // Передняя стенка
            AddQuad(group,
                new Point3D(-x, -y, z),
                new Point3D(x, -y, z),
                new Point3D(x, y, z),
                new Point3D(-x, y, z),
                material);

            // Задняя стенка
            AddQuad(group,
                new Point3D(x, -y, -z),
                new Point3D(-x, -y, -z),
                new Point3D(-x, y, -z),
                new Point3D(x, y, -z),
                material);

            // Левая стенка
            AddQuad(group,
                new Point3D(-x, -y, -z),
                new Point3D(-x, -y, z),
                new Point3D(-x, y, z),
                new Point3D(-x, y, -z),
                material);

            // Правая стенка
            AddQuad(group,
                new Point3D(x, -y, z),
                new Point3D(x, -y, -z),
                new Point3D(x, y, -z),
                new Point3D(x, y, z),
                material);

            // Нижняя стенка
            AddQuad(group,
                new Point3D(-x, -y, -z),
                new Point3D(x, -y, -z),
                new Point3D(x, -y, z),
                new Point3D(-x, -y, z),
                material);

            // Верхняя стенка
            AddQuad(group,
                new Point3D(-x, y, z),
                new Point3D(x, y, z),
                new Point3D(x, y, -z),
                new Point3D(-x, y, -z),
                material);
        }

        // =========================================
        // ПЕРВАЯ СТВОРКА
        // =========================================

        void CreateFirstFlap(Model3DGroup group, Material material)
        {
            double x = boxWidth / 2;
            double y = boxHeight / 2;
            double z = boxDepth / 2;

            // Створка расположена слева
            AddQuad(group,

                new Point3D(-x, y, -z),

                new Point3D(-x, y, z),

                new Point3D(-x - 0.9, y + 0.55, z),

                new Point3D(-x - 0.9, y + 0.55, -z),

                material);
        }

        // =========================================
        // ВТОРАЯ СТВОРКА
        // =========================================

        void CreateSecondFlap(Model3DGroup group, Material material)
        {
            double x = boxWidth / 2;
            double y = boxHeight / 2;
            double z = boxDepth / 2;

            // Створка расположена справа
            AddQuad(group,

                new Point3D(x, y, z),

                new Point3D(x, y, -z),

                new Point3D(x + 0.9, y + 0.55, -z),

                new Point3D(x + 0.9, y + 0.55, z),

                material);
        }

        // =========================================
        // ПЕРЕМЕЩЕНИЕ С ПОМОЩЬЮ КЛАВИАТУРЫ
        // =========================================

        void Page_PreviewKeyDown(object sender, KeyEventArgs e)
        {
            double speed = 0.15;

            if (e.Key == Key.W)
            {
                move.OffsetY += speed;
            }

            if (e.Key == Key.S)
            {
                move.OffsetY -= speed;
            }

            if (e.Key == Key.A)
            {
                move.OffsetX -= speed;
            }

            if (e.Key == Key.D)
            {
                move.OffsetX += speed;
            }

            e.Handled = true;
        }

        // =========================================
        // ВРАЩЕНИЕ МЫШЬЮ
        // =========================================

        void Viewport_MouseDown(object sender, MouseButtonEventArgs e)
        {
            mousePressed = true;

            lastMousePosition = e.GetPosition(SceneViewport);

            SceneViewport.CaptureMouse();
        }

        void Viewport_MouseUp(object sender, MouseButtonEventArgs e)
        {
            mousePressed = false;

            SceneViewport.ReleaseMouseCapture();
        }

        void Viewport_MouseMove(object sender, MouseEventArgs e)
        {
            if (mousePressed)
            {
                Point currentPosition = e.GetPosition(SceneViewport);

                double deltaX = currentPosition.X - lastMousePosition.X;
                double deltaY = currentPosition.Y - lastMousePosition.Y;

                rotateY.Angle += deltaX * 0.7;
                rotateX.Angle += deltaY * 0.7;

                lastMousePosition = currentPosition;
            }
        }

        // =========================================
        // МАСШТАБИРОВАНИЕ КОЛЕСИКОМ МЫШИ
        // =========================================

        void Viewport_MouseWheel(object sender, MouseWheelEventArgs e)
        {
            double step = 1.1;

            if (e.Delta > 0)
            {
                scale.ScaleX *= step;
                scale.ScaleY *= step;
                scale.ScaleZ *= step;
            }
            else
            {
                scale.ScaleX /= step;
                scale.ScaleY /= step;
                scale.ScaleZ /= step;
            }

            // Ограничиваем минимальный и максимальный размер
            if (scale.ScaleX < 0.3)
            {
                scale.ScaleX = 0.3;
                scale.ScaleY = 0.3;
                scale.ScaleZ = 0.3;
            }

            if (scale.ScaleX > 3.0)
            {
                scale.ScaleX = 3.0;
                scale.ScaleY = 3.0;
                scale.ScaleZ = 3.0;
            }

            e.Handled = true;
        }

        // =========================================
        // ЗАПУСК ДВИЖЕНИЯ ПО ОКРУЖНОСТИ
        // =========================================

        void StartAnimation_Click(object sender, RoutedEventArgs e)
        {
            timer.Start();
        }

        // =========================================
        // ОСТАНОВКА ДВИЖЕНИЯ
        // =========================================

        void StopAnimation_Click(object sender, RoutedEventArgs e)
        {
            timer.Stop();
        }

        // =========================================
        // АНИМАЦИЯ ПО АНАЛИТИЧЕСКОЙ ТРАЕКТОРИИ
        // =========================================

        void Timer_Tick(object sender, EventArgs e)
        {
            // Увеличиваем параметр времени
            angle += 0.05;

            // Вычисляем координаты по окружности
            double x = radius * Math.Cos(angle);
            double y = radius * Math.Sin(angle);

            // Перемещаем объект
            move.OffsetX = x;
            move.OffsetY = y;
        }

        // =========================================
        // ПОЛУЧЕНИЕ ФОКУСА СТРАНИЦЕЙ
        // =========================================

        void Page_Loaded(object sender, RoutedEventArgs e)
        {
            Focus();
        }
    }
}
