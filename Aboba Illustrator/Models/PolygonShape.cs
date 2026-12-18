using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Avalonia;
using System.Text.Json.Serialization;


namespace Aboba_Illustrator.Models
{
    public class PolygonShape : Shape
    {

        [JsonIgnore]
        public IList<Point> RenderPoints =>
            Points.Select(p => new Point(p.X * Width, p.Y * Height)).ToList();

// принимает точки холста, считает рамку и доли внутри неё (0..1)
        public void SetAbsolutePoints(IReadOnlyList<Point> pts)
        {
            double minX = pts.Min(p => p.X), minY = pts.Min(p => p.Y);
            double w = pts.Max(p => p.X) - minX, h = pts.Max(p => p.Y) - minY;

            Points = pts.Select(p => new NormalizedPoint(
                w == 0 ? 0 : (p.X - minX) / w,
                h == 0 ? 0 : (p.Y - minY) / h)).ToList();

            X = minX; Y = minY; Width = w; Height = h;
            OnPropertyChanged(nameof(RenderPoints));
        }

        protected override void OnPropertyChanged(System.ComponentModel.PropertyChangedEventArgs e)
        {
            base.OnPropertyChanged(e);
            if (e.PropertyName is nameof(Width) or nameof(Height))
                base.OnPropertyChanged(new System.ComponentModel.PropertyChangedEventArgs(nameof(RenderPoints)));
        }
        public List<NormalizedPoint> Points { get; set; } = new();

        private IEnumerable<(double X, double Y)> AbsolutePoints()
        {
            foreach (var p in Points)
            {
                yield return (X + p.X * Width, Y + p.Y * Height);
            }
        }

        public override bool HitTest(global::System.Double px, global::System.Double py)
        {
            if (Points.Count < 3)
                return false;

            var pts = AbsolutePoints().ToList();

            bool inside = false;

            for (int i = 0, j = pts.Count - 1; i < pts.Count; j = i++)
            {

                var (xi, yi) = pts[i];
                var (xj, yj) = pts[j];

                bool crosses = (yi > py) != (yj > py);
                if (crosses)
                {
                    double xCross = (xj - xi) * (py - yi) / (yj - yi) + xi;
                    if (px < xCross)
                        inside = !inside;
                }
            }
            return inside;
        }

        public override Shape Clone() => new PolygonShape
        {
            Id = Id,
            Fill = Fill,
            Stroke = Stroke,
            StrokeThickness = StrokeThickness,
            X = X,
            Y = Y,
            Width = Width,
            Height = Height,
            Points = Points.Select(p => new NormalizedPoint(p.X, p.Y)).ToList()
        };

        public override string ToSvg()
        {
            var c = CultureInfo.InvariantCulture;
            var pts = string.Join(" ",
                AbsolutePoints().Select(p => string.Create(c, $"{p.X},{p.Y}")));
            return string.Create(c,
                $"<polygon points=\"{pts}\" " +
                $"fill=\"{Fill}\" stroke=\"{Stroke}\" stroke-width=\"{StrokeThickness}\" />");
        }
    }
}

public struct NormalizedPoint
{
    public double X { get; set; }
    public double Y { get; set; }
    public NormalizedPoint(double x, double y) { X = x; Y = y; }
}
