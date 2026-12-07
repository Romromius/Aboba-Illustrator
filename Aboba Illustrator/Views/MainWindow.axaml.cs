using System;
using Aboba_Illustrator.Models;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Aboba_Illustrator.ViewModels;

namespace Aboba_Illustrator.Views;

public partial class MainWindow : Window
{
    private MainViewModel? ViewModel => DataContext as MainViewModel;
    public MainWindow()
    {
        InitializeComponent();
    }

    private void Surface_PointerPressed(object? sender, PointerPressedEventArgs e)
    {
        if (DataContext is not MainViewModel vm || sender is not InputElement surface) return;
        if (!e.GetCurrentPoint(surface).Properties.IsLeftButtonPressed) return;

        var p = e.GetPosition(surface);
        switch (vm.CurrentTool)
        {
            case ToolType.Select:
                Console.WriteLine("Select");
                
                break;
            case ToolType.Rectangle:
                Console.WriteLine("Rectangle");
                vm.BeginDraw(p.X, p.Y);
                break;
            default:
                Console.WriteLine("Unknown");
                break;
        }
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