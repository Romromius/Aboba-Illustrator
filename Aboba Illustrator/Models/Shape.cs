using System;
using System.Text.Json.Serialization;
using CommunityToolkit.Mvvm.ComponentModel;

namespace Aboba_Illustrator.Models;

[JsonPolymorphic(TypeDiscriminatorPropertyName = "type")]
[JsonDerivedType(typeof(RectangleShape), "rectangle")]
[JsonDerivedType(typeof(EllipseShape), "ellipse")]
//[JsonDerivedType(typeof(LineShape), "line")]
//[JsonDerivedType(typeof(PolygonShape), "polygon")]
// TODO: зарегистрировать EllipseShape, LineShape, PolygonShape
public abstract partial class Shape : ObservableObject
{
    public Guid Id { get; set; } = Guid.NewGuid();

    [ObservableProperty] private string _fill = "#FFFFFF";
    [ObservableProperty] private string _stroke = "#000000";
    [ObservableProperty] private double _strokeThickness = 1;

    [ObservableProperty] private double _x;
    [ObservableProperty] private double _y;
    [ObservableProperty] private double _width;
    [ObservableProperty] private double _height;

    public abstract bool HitTest(double px, double py);
    public abstract Shape Clone();
    public abstract string ToSvg();

    // Задать новую рамку фигуры. Прямоугольник и эллипс просто меняют X/Y/W/H,
    // а для линии и многоугольника напарник переопределит и пересчитает точки.
    public virtual void SetBounds(double x, double y, double w, double h)
    {
        X = x; Y = y; Width = w; Height = h;
    }
    public void Move(double dx, double dy)
    {
        X += dx;
        Y += dy;
    }
}