using ScottPlotSampleApp.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;

namespace ScottPlotSampleApp.Utilities
{
    /// <summary>
    /// Shape 생성 로직을 중앙화하는 Factory
    /// ShapeDrawingBehavior와 Converter에서 공유
    /// </summary>
    public static class ShapeFactory
    {
        /// <summary>
        /// ShapeType과 좌표로 Shape 생성
        /// </summary>
        public static Shape? CreateShape(
            ShapeType shapeType,
            Point position,
            double strokeThickness,
            double pointSizeMultiplier,
            Brush stroke,
            Brush fill,
            double opacity = 1.0)
        {
            return shapeType switch
            {
                ShapeType.Point => CreatePoint(position, strokeThickness, pointSizeMultiplier, stroke, opacity),
                ShapeType.Cross => CreateCross(position, strokeThickness, pointSizeMultiplier, stroke, opacity),
                _ => throw new NotSupportedException($"ShapeType {shapeType} is not supported for single point creation")
            };
        }

        /// <summary>
        /// Point (Ellipse) 생성
        /// </summary>
        public static Ellipse CreatePoint(
            Point position,
            double strokeThickness,
            double pointSizeMultiplier,
            Brush brush,
            double opacity = 1.0)
        {
            double pointSize = strokeThickness * pointSizeMultiplier;

            var ellipse = new Ellipse
            {
                Width = pointSize,
                Height = pointSize,
                Fill = brush,
                Stroke = null,
                StrokeThickness = 0,
                Opacity = opacity,
                Tag = position,
                RenderTransform = new TranslateTransform(-pointSize / 2, -pointSize / 2)
            };

            Canvas.SetLeft(ellipse, position.X);
            Canvas.SetTop(ellipse, position.Y);

            return ellipse;
        }

        /// <summary>
        /// Cross (십자선) 생성
        /// </summary>
        public static Path CreateCross(
            Point position,
            double strokeThickness,
            double pointSizeMultiplier,
            Brush brush,
            double opacity = 1.0)
        {
            double crossSize = strokeThickness * pointSizeMultiplier * 2;
            double halfCross = crossSize / 2;

            var crossGeometry = new GeometryGroup();

            // 수평선
            crossGeometry.Children.Add(new LineGeometry(
                new Point(0, halfCross),
                new Point(crossSize, halfCross)
            ));

            // 수직선
            crossGeometry.Children.Add(new LineGeometry(
                new Point(halfCross, 0),
                new Point(halfCross, crossSize)
            ));

            var path = new Path
            {
                Data = crossGeometry,
                Stroke = brush,
                StrokeThickness = 1,
                Opacity = opacity,
                Tag = position,
                RenderTransform = new TranslateTransform(-halfCross, -halfCross)
            };

            Canvas.SetLeft(path, position.X);
            Canvas.SetTop(path, position.Y);

            return path;
        }

        /// <summary>
        /// Circle 생성
        /// </summary>
        public static Ellipse CreateCircle(
            Point center,
            double radius,
            double strokeThickness,
            Brush stroke,
            Brush fill,
            double opacity = 1.0)
        {
            var ellipse = new Ellipse
            {
                Width = radius * 2,
                Height = radius * 2,
                Stroke = stroke,
                Fill = fill,
                StrokeThickness = strokeThickness,
                Opacity = opacity,
                RenderTransform = new TranslateTransform(-radius, -radius)
            };

            Canvas.SetLeft(ellipse, center.X);
            Canvas.SetTop(ellipse, center.Y);

            return ellipse;
        }

        /// <summary>
        /// Rectangle 생성
        /// </summary>
        public static Rectangle CreateRectangle(
            Point topLeft,
            double width,
            double height,
            double strokeThickness,
            Brush stroke,
            Brush fill,
            double opacity = 1.0)
        {
            var rectangle = new Rectangle
            {
                Width = width,
                Height = height,
                Stroke = stroke,
                Fill = fill,
                StrokeThickness = strokeThickness,
                Opacity = opacity
            };

            Canvas.SetLeft(rectangle, topLeft.X);
            Canvas.SetTop(rectangle, topLeft.Y);

            return rectangle;
        }

        /// <summary>
        /// Ellipse (타원) 생성
        /// </summary>
        public static Ellipse CreateEllipse(
            Point topLeft,
            double width,
            double height,
            double strokeThickness,
            Brush stroke,
            Brush fill,
            double opacity = 1.0)
        {
            var ellipse = new Ellipse
            {
                Width = width,
                Height = height,
                Stroke = stroke,
                Fill = fill,
                StrokeThickness = strokeThickness,
                Opacity = opacity
            };

            Canvas.SetLeft(ellipse, topLeft.X);
            Canvas.SetTop(ellipse, topLeft.Y);

            return ellipse;
        }

        /// <summary>
        /// Line (선분) 생성
        /// </summary>
        public static Line CreateLine(
            Point start,
            Point end,
            double strokeThickness,
            Brush stroke,
            double opacity = 1.0)
        {
            return new Line
            {
                X1 = start.X,
                Y1 = start.Y,
                X2 = end.X,
                Y2 = end.Y,
                Stroke = stroke,
                StrokeThickness = strokeThickness,
                Opacity = opacity
            };
        }

        /// <summary>
        /// Tag에서 좌표 추출
        /// </summary>
        public static Point? GetPositionFromTag(Shape shape)
        {
            return shape.Tag as Point?;
        }

        /// <summary>
        /// Shape의 실제 위치 가져오기 (Canvas 좌표)
        /// </summary>
        public static Point GetCanvasPosition(Shape shape)
        {
            double left = Canvas.GetLeft(shape);
            double top = Canvas.GetTop(shape);

            if (double.IsNaN(left)) left = 0;
            if (double.IsNaN(top)) top = 0;

            return new Point(left, top);
        }

        /// <summary>
        /// Point나 Cross인지 확인
        /// </summary>
        public static bool IsCenteredShape(Shape shape)
        {
            return (shape is Ellipse ellipse && ellipse.Stroke == null) ||
                   (shape is Path path && path.Data is GeometryGroup);
        }
    }
}
