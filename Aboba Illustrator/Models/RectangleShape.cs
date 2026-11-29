using System.Globalization;

namespace Aboba_Illustrator.Models;

public class RectangleShape : Shape
{
    public override double X { get; set; }
    public override double Y { get; set; }
    public override double Width { get; set; }
    public override double Height { get; set; }

    public override bool HitTest(double px, double py) =>
        px >= X && px <= X + Width && py >= Y && py <= Y + Height;

    public override Shape Clone() => new RectangleShape
    {
        Id = Id, Fill = Fill, Stroke = Stroke, StrokeThickness = StrokeThickness,
        X = X, Y = Y, Width = Width, Height = Height
    };

    public override string ToSvg()
    {
        var c = CultureInfo.InvariantCulture;
        return string.Create(c,
            $"<rect x=\"{X}\" y=\"{Y}\" width=\"{Width}\" height=\"{Height}\" " +
            $"fill=\"{Fill}\" stroke=\"{Stroke}\" stroke-width=\"{StrokeThickness}\" />");
    }
}