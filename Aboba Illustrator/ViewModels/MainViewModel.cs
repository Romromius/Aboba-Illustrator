using System;
using System.Collections.ObjectModel;
using Avalonia;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Aboba_Illustrator.Models;

namespace Aboba_Illustrator.ViewModels;

public partial class MainViewModel : ViewModelBase
{
    private const double MinShapeSize = 2;

    public Document Document { get; } = new();
    public ObservableCollection<Shape> Shapes => Document.Shapes;

    [ObservableProperty] private ToolType _currentTool = ToolType.Rectangle;
    [ObservableProperty] private string _fillColor = "#FFCC00";
    [ObservableProperty] private string _strokeColor = "#000000";
    [ObservableProperty] private Shape? _selectedShape;

    private Shape? _drawing;
    private Point _start;

    [RelayCommand]
    private void SelectTool(ToolType tool) => CurrentTool = tool;
    
    public void OnPressed(double x, double y)
    {
        switch (CurrentTool)
        {
            case ToolType.Select:
                SelectAt(x, y);
                break;
            case ToolType.Rectangle:
                BeginDraw(x, y);
                break;
        }
    }

    private void SelectAt(double x, double y)
    {
        SelectedShape = null;
        for (int i = Shapes.Count - 1; i >= 0; i--)   // сверху вниз
        {
            if (Shapes[i].HitTest(x, y))
            {
                SelectedShape = Shapes[i];
                break;
            }
        }
    }

    public void BeginDraw(double x, double y)
    {
        _drawing = CreateShape(CurrentTool);
        if (_drawing is null) return; // Select или инструмент ещё не реализован

        _start = new Point(x, y);
        _drawing.X = x;
        _drawing.Y = y;
        _drawing.Fill = FillColor;
        _drawing.Stroke = StrokeColor;
        Shapes.Add(_drawing);
    }

    public void UpdateDraw(double x, double y)
    {
        if (_drawing is null) return;

        // Нормализуем, чтобы можно было тянуть в любую сторону
        _drawing.X = Math.Min(_start.X, x);
        _drawing.Y = Math.Min(_start.Y, y);
        _drawing.Width = Math.Abs(x - _start.X);
        _drawing.Height = Math.Abs(y - _start.Y);
    }

    public void EndDraw()
    {
        if (_drawing is null) return;

        // Простой клик без протягивания не создаёт фигуру
        if (_drawing.Width < MinShapeSize || _drawing.Height < MinShapeSize)
            Shapes.Remove(_drawing);

        // TODO (feature/undo): здесь сохранять состояние в историю
        _drawing = null;
    }

    private static Shape? CreateShape(ToolType tool) => tool switch
    {
        ToolType.Rectangle => new RectangleShape(),
        // TODO: ToolType.Ellipse => new EllipseShape(),
        // TODO: ToolType.Line => new LineShape(),   (линии нужны две точки, не bounding box)
        // TODO: ToolType.Polygon => new PolygonShape(), (рисуется кликами по вершинам)
        _ => null
    };
}