using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Aboba_Illustrator.ViewModels;

namespace Aboba_Illustrator.Views;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
    }

    private void Surface_PointerPressed(object? sender, PointerPressedEventArgs e)
    {
        System.Diagnostics.Debug.WriteLine("pressed");
        if (DataContext is not MainViewModel vm || sender is not InputElement surface) return;
        if (!e.GetCurrentPoint(surface).Properties.IsLeftButtonPressed) return;

        var p = e.GetPosition(surface);
        vm.BeginDraw(p.X, p.Y);
        // vm.Shapes.CollectionChanged
        e.Pointer.Capture(surface); // чтобы не потерять мышь, если вышли за холст
    }

    private void Surface_PointerMoved(object? sender, PointerEventArgs e)
    {
        if (DataContext is not MainViewModel vm || sender is not InputElement surface) return;

        var p = e.GetPosition(surface);
        vm.UpdateDraw(p.X, p.Y);
    }

    private void Surface_PointerReleased(object? sender, PointerReleasedEventArgs e)
    {
        System.Diagnostics.Debug.WriteLine("released");
        if (DataContext is not MainViewModel vm) return;

        vm.EndDraw();
        e.Pointer.Capture(null);
    }
    
    
    
}