using CommunityToolkit.Mvvm.ComponentModel;

namespace Aboba_Illustrator.ViewModels;

public partial class MainViewModel : ViewModelBase
{
    [ObservableProperty] public partial string Greeting { get; set; } = "Aboba Ilustrata!";
}