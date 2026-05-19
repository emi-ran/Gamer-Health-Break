using System;
using System.Linq;
using System.Windows;

namespace twenty.Services
{
    public static class LocaleHelper
    {
        public static void SwitchLocale(string locale)
        {
            var app = System.Windows.Application.Current;
            if (app == null) return;

            // Find existing locale dictionary if any
            var existing = app.Resources.MergedDictionaries
                .FirstOrDefault(d => d.Source != null && d.Source.OriginalString.Contains("/Presentation/Locales/"));

            if (existing != null)
            {
                app.Resources.MergedDictionaries.Remove(existing);
            }

            // Load new one
            string path = $"/Presentation/Locales/{locale}.xaml";
            try
            {
                var dict = new ResourceDictionary
                {
                    Source = new Uri(path, UriKind.RelativeOrAbsolute)
                };
                app.Resources.MergedDictionaries.Add(dict);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error switching locale: {ex.Message}");
            }
        }

        public static string GetString(string key)
        {
            var app = System.Windows.Application.Current;
            if (app != null && app.Resources.Contains(key))
            {
                return app.Resources[key] as string ?? string.Empty;
            }
            return string.Empty;
        }
    }
}
