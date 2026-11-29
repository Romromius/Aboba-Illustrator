using System;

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

    public override bool HitTest(double px, double py) => throw new NotImplementedException();
    public override Shape Clone() => throw new NotImplementedException();
    public override string ToSvg() => throw new NotImplementedException();
}