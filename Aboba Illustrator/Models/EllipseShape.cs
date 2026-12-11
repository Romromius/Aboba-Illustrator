using System;
using System.Globalization;

namespace Aboba_Illustrator.Models;

// TODO: реализовать по аналогии с RectangleShape
// HitTest: ((px-cx)/rx)^2 + ((py-cy)/ry)^2 <= 1
// SVG: <ellipse cx cy rx ry ... />
public class EllipseShape : Shape
{
    public override double X { get; set; }
    public override double Y { get; set; }
    public override double Width { get; set; }
    public override double Height { get; set; }

    public override bool HitTest(double px, double py)
    {
        if (Width <= 0 || Height <= 0) return false;

        double cx = X + Width / 2.0;
        double cy = Y + Height / 2.0;
        double rx = Width / 2.0;
        double ry = Height / 2.0;

        double dx = (px - cx) / rx;
        double dy = (py - cy) / ry;

        return dx * dx + dy * dy <= 1.0;
    }


    public override Shape Clone() => new EllipseShape
    {
        Id = Id,
        Fill = Fill,
        Stroke = Stroke,
        StrokeThickness = StrokeThickness,
        X = X,
        Y = Y,
        Width = Width,
        Height = Height,
    };

    public override string ToSvg()
    {
        var c = CultureInfo.InvariantCulture;
        double cx = X + Width / 2.0;
        double cy = Y + Height / 2.0;
        double rx = Width / 2.0;
        double ry = Height / 2.0;

        return string.Create(c, $"<ellipse cx=\"{cx}\" cy=\"{cy}\" rx=\"{rx}\" ry=\"{ry}\" " +
            $"fill=\"{Fill}\" stroke=\"{Stroke}\" stroke-width=\"{StrokeThickness}\" />");
    }
}