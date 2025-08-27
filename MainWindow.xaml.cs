using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace ResponsiveWpfApp
{
    public partial class MainWindow : Window
    {
        private bool isFullscreen = false;
        private WindowState previousWindowState;
        private WindowStyle previousWindowStyle;
        private ResizeMode previousResizeMode;

        public MainWindow()
        {
            InitializeComponent();
            UpdateDisplayInfo();
            CreateDynamicContent();
        }

        private void Window_SizeChanged(object sender, SizeChangedEventArgs e)
        {
            UpdateDisplayInfo();
            ResponsiveHelper.UpdateLayoutForWindowSize(this, e.NewSize);
            UpdateDynamicContent(e.NewSize);
        }

        private void UpdateDisplayInfo()
        {
            // Update window size display
            WindowSizeDisplay.Text = $"{(int)ActualWidth} x {(int)ActualHeight}";
            
            // Update DPI display
            var dpiXProperty = typeof(SystemParameters).GetProperty("DpiX", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static);
            var dpiX = (int)(dpiXProperty?.GetValue(null, null) ?? 96);
            DpiDisplay.Text = $"DPI: {dpiX}";
            
            // Update layout mode
            string layoutMode = "Large";
            double scaleFactor = 1.0;
            
            if (ActualWidth < 800)
            {
                layoutMode = "Compact";
                scaleFactor = 0.9;
            }
            else if (ActualWidth < 1200)
            {
                layoutMode = "Medium";
                scaleFactor = 1.0;
            }
            else
            {
                layoutMode = "Large";
                scaleFactor = 1.1;
            }
            
            LayoutModeDisplay.Text = $"Layout Mode: {layoutMode}";
            ScaleFactorDisplay.Text = $"Scale: {(int)(scaleFactor * 100)}%";
        }

        private void CreateDynamicContent()
        {
            UpdateDynamicContent(new Size(ActualWidth, ActualHeight));
        }

        private void UpdateDynamicContent(Size windowSize)
        {
            DynamicContentGrid.Children.Clear();
            DynamicContentGrid.RowDefinitions.Clear();
            DynamicContentGrid.ColumnDefinitions.Clear();

            bool isCompactMode = windowSize.Width < 800;
            bool isMediumMode = windowSize.Width >= 800 && windowSize.Width < 1200;

            if (isCompactMode)
            {
                CreateCompactLayout();
            }
            else if (isMediumMode)
            {
                CreateMediumLayout();
            }
            else
            {
                CreateLargeLayout();
            }
        }

        private void CreateCompactLayout()
        {
            // Single column layout for compact mode
            DynamicContentGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            
            for (int i = 0; i < 4; i++)
            {
                DynamicContentGrid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            }

            // Create cards in vertical stack
            CreateCard(0, 0, "Feature Card 1", "This card adapts to compact layout with full width.", Colors.LightBlue);
            CreateCard(1, 0, "Feature Card 2", "Content automatically reflows in compact mode.", Colors.LightGreen);
            CreateCard(2, 0, "Feature Card 3", "Font sizes scale appropriately for smaller screens.", Colors.LightCoral);
            CreateCard(3, 0, "Statistics", "Compact mode optimizes for mobile-like experience.", Colors.LightGoldenrodYellow);
        }

        private void CreateMediumLayout()
        {
            // Two column layout for medium mode
            DynamicContentGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            DynamicContentGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            
            DynamicContentGrid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            DynamicContentGrid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });

            // Create cards in 2x2 grid
            CreateCard(0, 0, "Feature Card 1", "Medium layout uses a balanced 2-column approach.", Colors.LightBlue);
            CreateCard(0, 1, "Feature Card 2", "Optimal for tablet-sized screens and medium windows.", Colors.LightGreen);
            CreateCard(1, 0, "Feature Card 3", "Content is well-distributed across available space.", Colors.LightCoral);
            CreateCard(1, 1, "Statistics", "Medium mode balances content density and readability.", Colors.LightGoldenrodYellow);
        }

        private void CreateLargeLayout()
        {
            // Three column layout for large mode
            for (int i = 0; i < 3; i++)
            {
                DynamicContentGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            }
            
            DynamicContentGrid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            DynamicContentGrid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });

            // Create cards in 3-column layout
            CreateCard(0, 0, "Feature Card 1", "Large layout maximizes screen real estate with 3 columns.", Colors.LightBlue);
            CreateCard(0, 1, "Feature Card 2", "Perfect for desktop screens and large displays.", Colors.LightGreen);
            CreateCard(0, 2, "Feature Card 3", "Enhanced productivity with more content visible.", Colors.LightCoral);
            
            // Span the statistics card across all columns in the second row
            var statsCard = CreateCard(1, 0, "Statistics & Analytics", "Large mode provides the best overview with maximum information density. All responsive features are active including DPI scaling, font adaptation, and layout optimization.", Colors.LightGoldenrodYellow);
            Grid.SetColumnSpan(statsCard, 3);
        }

        private Border CreateCard(int row, int column, string title, string content, Color backgroundColor)
        {
            var card = new Border
            {
                Style = (Style)FindResource("CardStyle"),
                Background = new SolidColorBrush(backgroundColor),
                Margin = new Thickness(5)
            };

            var stackPanel = new StackPanel();
            
            var titleBlock = new TextBlock
            {
                Text = title,
                Style = (Style)FindResource("HeaderTextStyle"),
                FontSize = (double)FindResource("LargeFontSize"),
                Margin = new Thickness(0, 0, 0, 10)
            };

            var contentBlock = new TextBlock
            {
                Text = content,
                Style = (Style)FindResource("ResponsiveTextStyle"),
                TextWrapping = TextWrapping.Wrap
            };

            stackPanel.Children.Add(titleBlock);
            stackPanel.Children.Add(contentBlock);
            card.Child = stackPanel;

            Grid.SetRow(card, row);
            Grid.SetColumn(card, column);
            DynamicContentGrid.Children.Add(card);

            return card;
        }

        private void ToggleFullscreen_Click(object sender, RoutedEventArgs e)
        {
            if (!isFullscreen)
            {
                // Store current window state
                previousWindowState = WindowState;
                previousWindowStyle = WindowStyle;
                previousResizeMode = ResizeMode;

                // Enter fullscreen
                WindowStyle = WindowStyle.None;
                WindowState = WindowState.Maximized;
                ResizeMode = ResizeMode.NoResize;
                isFullscreen = true;
                
                ((Button)sender).Content = "Exit Fullscreen";
            }
            else
            {
                // Exit fullscreen
                WindowStyle = previousWindowStyle;
                WindowState = previousWindowState;
                ResizeMode = previousResizeMode;
                isFullscreen = false;
                
                ((Button)sender).Content = "Toggle Fullscreen";
            }
        }

        private void ResetWindow_Click(object sender, RoutedEventArgs e)
        {
            if (isFullscreen)
            {
                // Exit fullscreen first
                ToggleFullscreen_Click(sender, e);
            }
            
            // Reset to default size and position
            Width = 1000;
            Height = 600;
            WindowStartupLocation = WindowStartupLocation.CenterScreen;
            WindowState = WindowState.Normal;
        }

        private void Login_Click(object sender, RoutedEventArgs e)
        {
            var loginWindow = new LoginWindow();
            loginWindow.Show();
        }

        private void Register_Click(object sender, RoutedEventArgs e)
        {
            var registrationWindow = new StudentRegistrationWindow();
            registrationWindow.Show();
        }

        private void Products_Click(object sender, RoutedEventArgs e)
        {
            var productWindow = new ProductManagementWindow();
            productWindow.Show();
        }

        private void Navigation_Click(object sender, RoutedEventArgs e)
        {
            var navigationWindow = new NavigationWindow();
            navigationWindow.Show();
        }
    }
}
