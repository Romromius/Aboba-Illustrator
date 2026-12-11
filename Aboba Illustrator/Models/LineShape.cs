using System;
using System.Globalization;
using System.Text.Json.Serialization;


namespace Aboba_Illustrator.Models
{
    public class LineShape : Shape
    {
        public override double X { get; set; }
        public override double Y { get; set; }
        public override double Width { get; set; }
        public override double Height { get; set; }


        public bool TopLeftToBottomRight { get; set; } = true;

        [JsonIgnore] public double X1 => TopLeftToBottomRight ? X : X + Width;
        [JsonIgnore] public double Y1 => TopLeftToBottomRight ? Y : Y + Height;
        [JsonIgnore] public double X2 => TopLeftToBottomRight ? X + Width : X;
        [JsonIgnore] public double Y2 => TopLeftToBottomRight ? Y + Height : Y;

        public override bool HitTest(double px, double py)
        {
            double dx = X2 - X1, dy = Y2 - Y1;
            double len2 = dx * dx + dy * dy;

            double t = len2 == 0 ? 0 : ((px - X1) * dx + (py - Y1) * dy) / len2;
            t = Math.Clamp(t, 0, 1);

            double cx = X1 + t * dx;
            double cy = Y1 + t * dy;

            double dist = Math.Sqrt((px - cx) * (px - cx) + (py - cy) * (py - cy));
            return dist <= Math.Max(StrokeThickness / 2.0, 4.0);
        }


        public override Shape Clone() => new LineShape()
        {
            Id = Id,
            Fill = Fill,
            Stroke = Stroke,
            StrokeThickness = StrokeThickness,
            X = X,
            Y = Y,
            Width = Width,
            Height = Height,
            TopLeftToBottomRight = TopLeftToBottomRight
        };

        public override global::System.String ToSvg()
        {
            var c = CultureInfo.InvariantCulture;
            return string.Create(c, $"<line x1=\"{X1}\" y1=\"{Y1}\" x2=\"{X2}\" y2=\"{Y2}\" " +
            $"stroke=\"{Stroke}\" stroke-width=\"{StrokeThickness}\" />");
        }
    }
}
