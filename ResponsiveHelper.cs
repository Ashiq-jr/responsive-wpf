using System;
using System.Windows;
using System.Windows.Media;

namespace ResponsiveWpfApp
{
    public static class ResponsiveHelper
    {
        public static void InitializeResponsiveSettings()
        {
            // Get system DPI
            var dpiXProperty = typeof(SystemParameters).GetProperty("DpiX", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static);
            var dpiYProperty = typeof(SystemParameters).GetProperty("Dpi", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static);
            
            var dpiX = (int)(dpiXProperty?.GetValue(null, null) ?? 96);
            var dpiY = (int)(dpiYProperty?.GetValue(null, null) ?? 96);
            
            // Calculate scaling factor
            double scaleFactor = Math.Max(dpiX, dpiY) / 96.0;
            
            // Update font sizes based on DPI
            UpdateFontSizes(scaleFactor);
        }
        
        private static void UpdateFontSizes(double scaleFactor)
        {
            var app = Application.Current;
            if (app?.Resources == null) return;
            
            // Base font sizes
            double baseFontSize = 14 * scaleFactor;
            
            app.Resources["SmallFontSize"] = baseFontSize * 0.85;
            app.Resources["MediumFontSize"] = baseFontSize;
            app.Resources["LargeFontSize"] = baseFontSize * 1.15;
            app.Resources["ExtraLargeFontSize"] = baseFontSize * 1.4;
            app.Resources["HeaderFontSize"] = baseFontSize * 1.7;
            
            // Update margins based on scale
            double baseMargin = 10 * scaleFactor;
            app.Resources["SmallMargin"] = new Thickness(baseMargin * 0.5);
            app.Resources["MediumMargin"] = new Thickness(baseMargin);
            app.Resources["LargeMargin"] = new Thickness(baseMargin * 1.5);
            app.Resources["ExtraLargeMargin"] = new Thickness(baseMargin * 2);
        }
        
        public static void UpdateLayoutForWindowSize(FrameworkElement element, Size windowSize)
        {
            if (element == null) return;
            
            // Determine layout mode based on window width
            bool isCompactMode = windowSize.Width < 800;
            bool isMediumMode = windowSize.Width >= 800 && windowSize.Width < 1200;
            
            // Update resources based on window size
            var app = Application.Current;
            if (app?.Resources == null) return;
            
            if (isCompactMode)
            {
                // Compact mode - smaller fonts and margins
                app.Resources["CurrentLayoutMode"] = "Compact";
                UpdateResourcesForMode(0.9);
            }
            else if (isMediumMode)
            {
                // Medium mode - standard sizes
                app.Resources["CurrentLayoutMode"] = "Medium";
                UpdateResourcesForMode(1.0);
            }
            else
            {
                // Large mode - larger fonts and margins
                app.Resources["CurrentLayoutMode"] = "Large";
                UpdateResourcesForMode(1.1);
            }
        }
        
        private static void UpdateResourcesForMode(double multiplier)
        {
            var app = Application.Current;
            if (app?.Resources == null) return;
            
            // Get base DPI scaling
            var dpiXProperty = typeof(SystemParameters).GetProperty("DpiX", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static);
            var dpiX = (int)(dpiXProperty?.GetValue(null, null) ?? 96);
            double dpiScale = dpiX / 96.0;
            
            double finalScale = dpiScale * multiplier;
            double baseFontSize = 14 * finalScale;
            
            app.Resources["SmallFontSize"] = baseFontSize * 0.85;
            app.Resources["MediumFontSize"] = baseFontSize;
            app.Resources["LargeFontSize"] = baseFontSize * 1.15;
            app.Resources["ExtraLargeFontSize"] = baseFontSize * 1.4;
            app.Resources["HeaderFontSize"] = baseFontSize * 1.7;
        }
    }
}
