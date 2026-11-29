using System.Collections.ObjectModel;
using Aboba_Illustrator.Models;

namespace Aboba_Illustrator.ViewModels;

public partial class MainViewModel : ViewModelBase
{
    public Document Document { get; } = new();

    public ObservableCollection<Shape> Shapes => Document.Shapes;

    public MainViewModel()
    {
        // ВРЕМЕННО: тестовые фигуры для проверки рендера, убрать в feature/tools-add
        Shapes.Add(new RectangleShape
        {
            X = 50, Y = 50, Width = 200, Height = 120,
            Fill = "#FFCC00", Stroke = "#333333", StrokeThickness = 2
        });
        Shapes.Add(new RectangleShape
        {
            X = 300, Y = 150, Width = 100, Height = 100,
            Fill = "#66AAFF", Stroke = "#000000", StrokeThickness = 1
        });
    }
}