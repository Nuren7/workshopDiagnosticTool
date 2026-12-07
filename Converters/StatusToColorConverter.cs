using Microsoft.UI.Xaml.Data;
using Microsoft.UI.Xaml.Media;
using Windows.UI;
using WorkshopDiagnostics.Models;

namespace WorkshopDiagnostics.Converters;

public sealed class StatusToColorConverter : IValueConverter
{
    private static readonly StatusToColorConverter Instance = new();

    public object Convert(object value, Type targetType, object parameter, string language)
    {
        var color = value is DeviceStatus status
            ? status switch
            {
                DeviceStatus.Online => Color.FromArgb(255, 34, 197, 94),
                DeviceStatus.Warning => Color.FromArgb(255, 245, 158, 11),
                DeviceStatus.Error => Color.FromArgb(255, 239, 68, 68),
                DeviceStatus.Offline => Color.FromArgb(255, 148, 163, 184),
                _ => Color.FromArgb(255, 148, 163, 184)
            }
            : Color.FromArgb(255, 148, 163, 184);

        return new SolidColorBrush(color);
    }

    public static SolidColorBrush GetBrush(DeviceStatus status)
    {
        return (SolidColorBrush)Instance.Convert(status, typeof(SolidColorBrush), null!, string.Empty);
    }

    public object ConvertBack(object value, Type targetType, object parameter, string language)
    {
        throw new NotSupportedException();
    }
}
