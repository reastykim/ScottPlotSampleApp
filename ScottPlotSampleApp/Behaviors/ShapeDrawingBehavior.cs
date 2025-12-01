using Microsoft.Xaml.Behaviors;
using ScottPlotSampleApp.Data;
using ScottPlotSampleApp.Utilities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Shapes;

namespace ScottPlotSampleApp.Behaviors
{
    public class ShapeDrawingBehavior : Behavior<Canvas>
    {
        private Point _startPoint;
        private bool _isDrawing;
        private Shape? _previewShape;

        #region Dependency Properties

        public static readonly DependencyProperty ModifierKeyProperty =
            DependencyProperty.Register(
                nameof(ModifierKey),
                typeof(ModifierKeys),
                typeof(ShapeDrawingBehavior),
                new PropertyMetadata(ModifierKeys.None));

        public static readonly DependencyProperty PointSizeMultiplierProperty =
            DependencyProperty.Register(
                nameof(PointSizeMultiplier),
                typeof(double),
                typeof(ShapeDrawingBehavior),
                new PropertyMetadata(3.0d));

        public static readonly DependencyProperty ShapeTypeProperty =
            DependencyProperty.Register(
                nameof(ShapeType),
                typeof(ShapeType),
                typeof(ShapeDrawingBehavior),
                new PropertyMetadata(ShapeType.Rectangle));

        public static readonly DependencyProperty ShapeProperty =
            DependencyProperty.Register(
                nameof(Shape),
                typeof(Shape),
                typeof(ShapeDrawingBehavior),
                new FrameworkPropertyMetadata(
                    null,
                    FrameworkPropertyMetadataOptions.BindsTwoWayByDefault,
                    OnShapeChanged));

        public static readonly DependencyProperty StrokeThicknessProperty =
            DependencyProperty.Register(
                nameof(StrokeThickness),
                typeof(double),
                typeof(ShapeDrawingBehavior),
                new PropertyMetadata(2.0));

        public static readonly DependencyProperty StrokeProperty =
            DependencyProperty.Register(
                nameof(Stroke),
                typeof(Brush),
                typeof(ShapeDrawingBehavior),
                new PropertyMetadata(Brushes.Black));

        public static readonly DependencyProperty FillColorProperty =
            DependencyProperty.Register(
                nameof(FillColor),
                typeof(Brush),
                typeof(ShapeDrawingBehavior),
                new PropertyMetadata(Brushes.Transparent));

        public ModifierKeys ModifierKey
        {
            get { return (ModifierKeys)GetValue(ModifierKeyProperty); }
            set { SetValue(ModifierKeyProperty, value); }
        }

        public double PointSizeMultiplier
        {
            get { return (double)GetValue(PointSizeMultiplierProperty); }
            set { SetValue(PointSizeMultiplierProperty, value); }
        }

        public ShapeType ShapeType
        {
            get => (ShapeType)GetValue(ShapeTypeProperty);
            set => SetValue(ShapeTypeProperty, value);
        }

        public Shape? Shape
        {
            get => (Shape?)GetValue(ShapeProperty);
            set => SetValue(ShapeProperty, value);
        }

        public double StrokeThickness
        {
            get => (double)GetValue(StrokeThicknessProperty);
            set => SetValue(StrokeThicknessProperty, value);
        }

        public Brush Stroke
        {
            get => (Brush)GetValue(StrokeProperty);
            set => SetValue(StrokeProperty, value);
        }

        public Brush FillColor
        {
            get => (Brush)GetValue(FillColorProperty);
            set => SetValue(FillColorProperty, value);
        }

        #endregion

        #region Property Changed Callbacks

        private static void OnShapeChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is ShapeDrawingBehavior behavior && behavior.AssociatedObject != null)
            {
                // 이전 Shape 제거
                if (e.OldValue is Shape oldShape)
                {
                    behavior.AssociatedObject.Children.Remove(oldShape);
                }

                // 새로운 Shape 추가 (null이 아닐 때)
                if (e.NewValue is Shape newShape)
                {
                    try
                    {
                        behavior.AssociatedObject.Children.Add(newShape);
                    }
                    catch { }
                }
            }
        }

        #endregion

        #region Behavior Lifecycle

        protected override void OnAttached()
        {
            base.OnAttached();

            if (AssociatedObject == null) return;

            AssociatedObject.MouseLeftButtonDown += OnMouseLeftButtonDown;
            AssociatedObject.MouseMove += OnMouseMove;
            AssociatedObject.MouseLeftButtonUp += OnMouseLeftButtonUp;
            AssociatedObject.MouseLeave += OnMouseLeave;
            AssociatedObject.LostMouseCapture += OnLostMouseCapture;
        }

        protected override void OnDetaching()
        {
            base.OnDetaching();

            if (AssociatedObject == null) return;

            AssociatedObject.MouseLeftButtonDown -= OnMouseLeftButtonDown;
            AssociatedObject.MouseMove -= OnMouseMove;
            AssociatedObject.MouseLeftButtonUp -= OnMouseLeftButtonUp;
            AssociatedObject.MouseLeave -= OnMouseLeave;
            AssociatedObject.LostMouseCapture -= OnLostMouseCapture;

            ClearCurrentShape();
        }

        #endregion

        #region Mouse Event Handlers

        private void OnMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (AssociatedObject == null) return;

            if (Keyboard.Modifiers == ModifierKey)
            {
                // 이전에 그린 Shape 제거
                ClearCurrentShape();

                _startPoint = e.GetPosition(AssociatedObject);
                _startPoint = ClampToCanvas(_startPoint);
                _isDrawing = true;

                // 마우스 캡처 - Canvas 밖에서도 이벤트 받기
                AssociatedObject.CaptureMouse();

                // Point와 Cross는 클릭 한 번으로 완성
                if (ShapeType == ShapeType.Point || ShapeType == ShapeType.Cross)
                {
                    CreateFinalShape(_startPoint, _startPoint);
                    CancelDrawing();
                }
            }
        }

        private void OnMouseMove(object sender, MouseEventArgs e)
        {
            if (!_isDrawing || ShapeType == ShapeType.Point || ShapeType == ShapeType.Cross || AssociatedObject == null)
                return;

            Point currentPoint = e.GetPosition(AssociatedObject);
            currentPoint = ClampToCanvas(currentPoint);
            UpdatePreview(_startPoint, currentPoint);
        }

        private void OnMouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            if (!_isDrawing || ShapeType == ShapeType.Point || ShapeType == ShapeType.Cross || AssociatedObject == null)
                return;

            Point endPoint = e.GetPosition(AssociatedObject);
            endPoint = ClampToCanvas(endPoint);

            // 프리뷰 제거
            if (_previewShape != null)
            {
                AssociatedObject.Children.Remove(_previewShape);
                _previewShape = null;
            }

            // 최종 도형 생성
            CreateFinalShape(_startPoint, endPoint);

            // 그리기 모드 종료
            CancelDrawing();
        }

        private void OnMouseLeave(object sender, MouseEventArgs e)
        {
            CancelDrawing();
        }

        private void OnLostMouseCapture(object sender, MouseEventArgs e)
        {
            CancelDrawing();
        }

        #endregion

        #region Shape Management

        private void UpdatePreview(Point start, Point end)
        {
            if (AssociatedObject == null) return;

            if (_previewShape != null)
            {
                AssociatedObject.Children.Remove(_previewShape);
            }

            _previewShape = CreateShape(start, end, isPreview: true);
            if (_previewShape != null)
            {
                AssociatedObject.Children.Add(_previewShape);
            }
        }

        private void CreateFinalShape(Point start, Point end)
        {
            if (AssociatedObject == null) return;

            Shape? shape = CreateShape(start, end, isPreview: false);
            if (shape != null)
            {
                // Shape 프로퍼티 설정만 하면 OnShapeChanged에서 Canvas 추가 처리
                Shape = shape;
            }
        }

        private void ClearCurrentShape()
        {
            // Shape 프로퍼티를 null로 설정하면 OnShapeChanged에서 Canvas 제거 처리
            Shape = null;
        }

        private void CancelDrawing()
        {
            _isDrawing = false;

            // 마우스 캡처 해제
            if (AssociatedObject != null && AssociatedObject.IsMouseCaptured)
            {
                AssociatedObject.ReleaseMouseCapture();
            }

            // 프리뷰 제거
            if (_previewShape != null && AssociatedObject != null)
            {
                AssociatedObject.Children.Remove(_previewShape);
                _previewShape = null;
            }
        }

        /// <summary>
        /// 현재 그려진 Shape을 제거합니다.
        /// </summary>
        public void Clear()
        {
            ClearCurrentShape();
        }

        #endregion

        #region Shape Creation

        private Shape? CreateShape(Point start, Point end, bool isPreview)
        {
            Shape? shape = null;
            double opacity = isPreview ? 0.5 : 1.0;

            switch (ShapeType)
            {
                case ShapeType.Point:
                    shape = ShapeFactory.CreatePoint(start, StrokeThickness, PointSizeMultiplier, Stroke, opacity);
                    break;

                case ShapeType.Cross:
                    shape = ShapeFactory.CreateCross(start, StrokeThickness, PointSizeMultiplier, Stroke, opacity);
                    break;

                case ShapeType.Line:
                    // 무한 직선 - Canvas 경계까지 확장
                    var linePoints = ExtendLineToCanvasBounds(start, end);
                    shape = ShapeFactory.CreateLine(linePoints.start, linePoints.end, StrokeThickness, Stroke, opacity);
                    break;

                case ShapeType.LineSegment:
                    shape = ShapeFactory.CreateLine(start, end, StrokeThickness, Stroke, opacity);
                    break;

                case ShapeType.Rectangle:
                    double rectWidth = Math.Abs(end.X - start.X);
                    double rectHeight = Math.Abs(end.Y - start.Y);
                    Point rectTopLeft = new Point(Math.Min(start.X, end.X), Math.Min(start.Y, end.Y));
                    shape = ShapeFactory.CreateRectangle(rectTopLeft, rectWidth, rectHeight, StrokeThickness, Stroke, FillColor, opacity);
                    break;

                case ShapeType.Circle:
                    double radius = Math.Sqrt(Math.Pow(end.X - start.X, 2) + Math.Pow(end.Y - start.Y, 2));
                    shape = ShapeFactory.CreateCircle(start, radius, StrokeThickness, Stroke, FillColor, opacity);
                    break;

                case ShapeType.Ellipse:
                    double ellipseWidth = Math.Abs(end.X - start.X);
                    double ellipseHeight = Math.Abs(end.Y - start.Y);
                    Point ellipseTopLeft = new Point(Math.Min(start.X, end.X), Math.Min(start.Y, end.Y));
                    shape = ShapeFactory.CreateEllipse(ellipseTopLeft, ellipseWidth, ellipseHeight, StrokeThickness, Stroke, FillColor, opacity);
                    break;

                    //case ShapeType.Polygon:
                    //    // 간단한 예: 삼각형 (실제로는 다중 클릭 구현 필요)
                    //    shape = new Polygon
                    //    {
                    //        Points = new PointCollection
                    //        {
                    //            start,
                    //            new Point(end.X, start.Y),
                    //            end
                    //        },
                    //        Stroke = Stroke,
                    //        Fill = FillColor,
                    //        StrokeThickness = StrokeThickness,
                    //        Opacity = opacity
                    //    };
                    //    break;
            }

            return shape;
        }

        #endregion

        #region Helper Methods

        /// <summary>
        /// Point를 Canvas 경계 내로 제한합니다.
        /// </summary>
        private Point ClampToCanvas(Point point)
        {
            if (AssociatedObject == null)
                return point;

            double width = AssociatedObject.ActualWidth;
            double height = AssociatedObject.ActualHeight;

            // Canvas 크기가 아직 계산되지 않은 경우
            if (width <= 0 || height <= 0)
                return point;

            double clampedX = Math.Max(0, Math.Min(point.X, width));
            double clampedY = Math.Max(0, Math.Min(point.Y, height));

            // 정수 좌표로 반올림 (픽셀 단위)
            clampedX = Math.Round(clampedX);
            clampedY = Math.Round(clampedY);

            return new Point(clampedX, clampedY);
        }

        private (Point start, Point end) ExtendLineToCanvasBounds(Point p1, Point p2)
        {
            if (AssociatedObject == null || AssociatedObject.ActualWidth == 0 || AssociatedObject.ActualHeight == 0)
                return (p1, p2);

            double width = AssociatedObject.ActualWidth;
            double height = AssociatedObject.ActualHeight;

            // 기울기 계산
            double dx = p2.X - p1.X;
            double dy = p2.Y - p1.Y;

            if (Math.Abs(dx) < 0.001) // 수직선
            {
                return (new Point(p1.X, 0), new Point(p1.X, height));
            }

            if (Math.Abs(dy) < 0.001) // 수평선
            {
                return (new Point(0, p1.Y), new Point(width, p1.Y));
            }

            // 네 경계와의 교점 계산
            double t1 = (0 - p1.X) / dx;           // 왼쪽 경계
            double t2 = (width - p1.X) / dx;       // 오른쪽 경계
            double t3 = (0 - p1.Y) / dy;           // 위쪽 경계
            double t4 = (height - p1.Y) / dy;      // 아래쪽 경계

            double tMin = Math.Max(Math.Min(t1, t2), Math.Min(t3, t4));
            double tMax = Math.Min(Math.Max(t1, t2), Math.Max(t3, t4));

            Point start = new Point(p1.X + tMin * dx, p1.Y + tMin * dy);
            Point end = new Point(p1.X + tMax * dx, p1.Y + tMax * dy);

            return (start, end);
        }

        #endregion
    }
}
