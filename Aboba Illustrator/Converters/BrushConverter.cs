using Avalonia.Data.Converters;
using Avalonia.Media;

namespace Aboba_Illustrator.Converters;

public static class BrushConverters
{
    public static readonly FuncValueConverter<string?, IBrush?> StringToBrush =
        new(s => s is not null && Color.TryParse(s, out var color)
            ? new SolidColorBrush(color)
            : Brushes.Transparent);
}