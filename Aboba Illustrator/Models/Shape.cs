using System;
using System.Text.Json.Serialization;

namespace Aboba_Illustrator.Models;

[JsonPolymorphic(TypeDiscriminatorPropertyName = "type")]
[JsonDerivedType(typeof(RectangleShape), "rectangle")]
[JsonDerivedType(typeof(EllipseShape), "ellipse")]
[JsonDerivedType(typeof(LineShape), "line")]
[JsonDerivedType(typeof(PolygonShape), "polygon")]
// TODO: зарегистрировать EllipseShape, LineShape, PolygonShape
public abstract class Shape
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public string Fill { get; set; } = "#FFFFFF";
    public string Stroke { get; set; } = "#000000";
    public double StrokeThickness { get; set; } = 1;

    // Ограничивающий прямоугольник: на нём строятся выделение, перемещение и ресайз
    public abstract double X { get; set; }
    public abstract double Y { get; set; }
    public abstract double Width { get; set; }
    public abstract double Height { get; set; }

    public abstract bool HitTest(double px, double py);

    public abstract Shape Clone();

    // Нужен для SVG-экспорта
    public abstract string ToSvg();

    public void Move(double dx, double dy)
    {
        X += dx;
        Y += dy;
    }
}