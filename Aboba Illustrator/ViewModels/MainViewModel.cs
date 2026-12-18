using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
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
    private void SelectTool(ToolType tool)
    {
        if (_drawing is PolygonShape)
        {
            Shapes.Remove(_drawing);
            _drawing = null;
        }
        CurrentTool = tool;
    }
    
    [RelayCommand]
    private void DeleteSelected()
    {
        if (SelectedShape is null) return;

        // TODO (feature/undo): сохранить состояние в историю ДО удаления
        Shapes.Remove(SelectedShape);
        SelectedShape = null;   // заодно уберёт рамку выделения и ручки
        _dragMode = DragMode.None;
    }

    [Flags] private enum Sides { None = 0, Left = 1, Top = 2, Right = 4, Bottom = 8 }
    private enum DragMode { None, Move, Resize }

    private const double HandleSize = 8;

    [ObservableProperty] private Handle[] _handles = [];

    private DragMode _dragMode;
    private Sides _resizeSides;
    private Point _dragStart;     // где нажали (для ресайза) / где был курсор в прошлый раз (для перемещения)
    private Rect _origBounds;     // рамка фигуры в момент нажатия
    
    public void OnPressed(double x, double y)
    {
        switch (CurrentTool)
        {
            case ToolType.Select:
                // Сначала проверяем ручки у уже выделенной фигуры
                if (SelectedShape is not null && HitHandle(SelectedShape, x, y) is { } sides)
                {
                    _dragMode = DragMode.Resize;
                    _resizeSides = sides;
                    _dragStart = new Point(x, y);
                    _origBounds = new Rect(SelectedShape.X, SelectedShape.Y,
                        SelectedShape.Width, SelectedShape.Height);
                    return;
                }

                SelectAt(x, y);
                if (SelectedShape is not null)
                {
                    _dragMode = DragMode.Move;
                    _dragStart = new Point(x, y);
                }
                break;

            case ToolType.Rectangle or ToolType.Ellipse or ToolType.Line:
                BeginDraw(x, y);
                break;
            case ToolType.Polygon:
                AddPolygonPoint(x, y);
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
        SelectedShape = null;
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
        if (_drawing is PolygonShape polygon)
        {
            polygon.SetAbsolutePoints([.. _polygonPoints, new Point(x, y)]);
            return;
        }

        // Нормализуем, чтобы можно было тянуть в любую сторону
        _drawing.X = Math.Min(_start.X, x);
        _drawing.Y = Math.Min(_start.Y, y);
        _drawing.Width = Math.Abs(x - _start.X);
        _drawing.Height = Math.Abs(y - _start.Y);
        if (_drawing is LineShape line)
            line.TopLeftToBottomRight = (x - _start.X) * (y - _start.Y) >= 0;
    }

    public void EndDraw()
    {
        if (_drawing is null or PolygonShape) return;

        // Простой клик без протягивания не создаёт фигуру
        bool tooSmall = _drawing is LineShape
            ? _drawing.Width < MinShapeSize && _drawing.Height < MinShapeSize
            : _drawing.Width < MinShapeSize || _drawing.Height < MinShapeSize;
        if (tooSmall) Shapes.Remove(_drawing);

        // TODO (feature/undo): здесь сохранять состояние в историю
        _drawing = null;
    }

    private static Shape? CreateShape(ToolType tool) => tool switch
    {
        ToolType.Rectangle => new RectangleShape(),
        ToolType.Ellipse => new EllipseShape(),
        ToolType.Line => new LineShape(),
        ToolType.Polygon => new PolygonShape(),
        _ => null
    };
    private readonly List<Point> _polygonPoints = new();

    private void AddPolygonPoint(double x, double y)
    {
        if (_drawing is not PolygonShape polygon)   // первый клик
        {
            BeginDraw(x, y);
            _polygonPoints.Clear();
            _polygonPoints.Add(new Point(x, y));
            return;
        }

        var first = _polygonPoints[0];
        if (_polygonPoints.Count >= 3 &&
            Math.Abs(x - first.X) <= HandleSize && Math.Abs(y - first.Y) <= HandleSize)
        {
            polygon.SetAbsolutePoints(_polygonPoints);   // замыкаем
            _drawing = null;
            return;
        }

        _polygonPoints.Add(new Point(x, y));
        polygon.SetAbsolutePoints(_polygonPoints);
    }
        public void OnMoved(double x, double y)
    {
        switch (_dragMode)
        {
            case DragMode.Move when SelectedShape is not null:
                SelectedShape.Move(x - _dragStart.X, y - _dragStart.Y);
                _dragStart = new Point(x, y);   // двигаем приращениями
                RefreshHandles();
                break;

            case DragMode.Resize when SelectedShape is not null:
                Resize(SelectedShape, x, y);
                RefreshHandles();
                break;

            default:
                UpdateDraw(x, y);   // обычное рисование
                break;
        }
    }

    public void OnReleased()
    {
        if (_dragMode != DragMode.None)
        {
            _dragMode = DragMode.None;
            // TODO (feature/undo): сохранить состояние в историю
        }
        else EndDraw();
    }

    private void Resize(Shape shape, double x, double y)
    {
        double dx = x - _dragStart.X, dy = y - _dragStart.Y;
        double l = _origBounds.X, t = _origBounds.Y, r = _origBounds.Right, b = _origBounds.Bottom;

        // Двигаем только те стороны, за которые тянем
        if (_resizeSides.HasFlag(Sides.Left))   l += dx;
        if (_resizeSides.HasFlag(Sides.Right))  r += dx;
        if (_resizeSides.HasFlag(Sides.Top))    t += dy;
        if (_resizeSides.HasFlag(Sides.Bottom)) b += dy;

        // min/abs позволяют перетянуть через противоположный край (фигура «переворачивается»)
        shape.SetBounds(Math.Min(l, r), Math.Min(t, b), Math.Abs(r - l), Math.Abs(b - t));
    }

    private static IEnumerable<(Sides sides, double cx, double cy)> HandlePositions(Shape s)
    {
        double l = s.X, t = s.Y, r = s.X + s.Width, b = s.Y + s.Height;
        double mx = l + s.Width / 2, my = t + s.Height / 2;
        yield return (Sides.Left | Sides.Top,     l,  t);
        yield return (Sides.Top,                  mx, t);
        yield return (Sides.Right | Sides.Top,    r,  t);
        yield return (Sides.Right,                r,  my);
        yield return (Sides.Right | Sides.Bottom, r,  b);
        yield return (Sides.Bottom,               mx, b);
        yield return (Sides.Left | Sides.Bottom,  l,  b);
        yield return (Sides.Left,                 l,  my);
    }

    private static Sides? HitHandle(Shape s, double x, double y)
    {
        foreach (var (sides, cx, cy) in HandlePositions(s))
            if (Math.Abs(x - cx) <= HandleSize && Math.Abs(y - cy) <= HandleSize)
                return sides;
        return null;
    }

    private void RefreshHandles() =>
        Handles = SelectedShape is null
            ? []
            : HandlePositions(SelectedShape)
                .Select(h => new Handle(h.cx - HandleSize / 2, h.cy - HandleSize / 2))
                .ToArray();

    // CommunityToolkit сам генерирует этот partial-метод для свойства SelectedShape
    partial void OnSelectedShapeChanged(Shape? value) => RefreshHandles();
}