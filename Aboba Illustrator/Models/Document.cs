using System.Collections.ObjectModel;

namespace VectorEditor.Models;

public class Document
{
    public double Width { get; set; } = 800;
    public double Height { get; set; } = 600;
    public ObservableCollection<Shape> Shapes { get; set; } = new();
}