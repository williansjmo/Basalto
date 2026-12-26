using System;
using System.Windows;

namespace Basalto.Wpf.Controls;

internal static class ThemeResourceLookup
{
    private static ResourceDictionary? _controls;
    private static bool _attempted;

    public static Style? FindStyle(FrameworkElement element, string key)
    {
        if (element.TryFindResource(key) is Style direct)
        {
            return direct;
        }

        if (!_attempted)
        {
            _attempted = true;
            try
            {
                _controls = new ResourceDictionary
                {
                    Source = new Uri("/Basalto.Wpf;component/Themes/Controls.xaml", UriKind.Relative),
                };
            }
            catch
            {
                _controls = null;
            }
        }

        return _controls?[key] as Style;
    }
}
