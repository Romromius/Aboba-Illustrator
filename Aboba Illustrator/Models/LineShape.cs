using System;
using System.ComponentModel;
using System.Globalization;
using System.Text.Json.Serialization;
using Avalonia;


namespace Aboba_Illustrator.Models
{
    public class LineShape : Shape
    {


        private bool _topLeftToBottomRight = true;
        public bool TopLeftToBottomRight
        {
            get => _topLeftToBottomRight;
            set => SetProperty(ref _topLeftToBottomRight, value);
        }

        [JsonIgnore] public double X1 => X;
        [JsonIgnore] public double Y1 => TopLeftToBottomRight ? Y : Y + Height;
        [JsonIgnore] public double X2 => X + Width;
        [JsonIgnore] public double Y2 => TopLeftToBottomRight ? Y + Height : Y;

// для экрана: координаты относительно левого верхнего угла фигуры
        [JsonIgnore] public Point StartPoint => new(0, (int)(TopLeftToBottomRight ? 0 : Height));
        [JsonIgnore] public Point EndPoint => new((int)Width, (int)(TopLeftToBottomRight ? Height : 0));

        protected override void OnPropertyChanged(PropertyChangedEventArgs e)
        {
            base.OnPropertyChanged(e);
            if (e.PropertyName is nameof(Width) or nameof(Height) or nameof(TopLeftToBottomRight))
            {
                base.OnPropertyChanged(new PropertyChangedEventArgs(nameof(StartPoint)));
                base.OnPropertyChanged(new PropertyChangedEventArgs(nameof(EndPoint)));
            }
        }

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
