using System;
using System.Windows;
using System.Windows.Media;

namespace ResponsiveWpfApp
{
    public partial class LoginWindow : Window
    {
        public LoginWindow()
        {
            InitializeComponent();
            SetResponsiveSize();
        }

        private void Window_SizeChanged(object sender, SizeChangedEventArgs e)
        {
            ResponsiveHelper.UpdateLayoutForWindowSize(this, e.NewSize);
        }

        private void SetResponsiveSize()
        {
            // Get screen dimensions
            double screenWidth = SystemParameters.PrimaryScreenWidth;
            double screenHeight = SystemParameters.PrimaryScreenHeight;
            
            // Get DPI scaling
            var dpiXProperty = typeof(SystemParameters).GetProperty("DpiX", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static);
            var dpiX = (int)(dpiXProperty?.GetValue(null, null) ?? 96);
            double dpiScale = dpiX / 96.0;
            
            // Calculate responsive size based on screen size and DPI
            double baseWidth = 450;
            double baseHeight = 600; // Increased to accommodate content at higher DPI
            
            // Adjust size based on screen resolution
            if (screenWidth <= 1366) // Small screens
            {
                baseWidth = 400;
                baseHeight = 580;
            }
            else if (screenWidth <= 1920) // Medium screens
            {
                baseWidth = 450;
                baseHeight = 600;
            }
            else // Large screens
            {
                baseWidth = 500;
                baseHeight = 650;
            }
            
            // Apply DPI scaling with extra padding for higher DPI
            Width = baseWidth * dpiScale;
            Height = baseHeight * dpiScale;
            
            // Add extra height for DPI scaling > 100% to prevent button cutoff
            if (dpiScale > 1.0)
            {
                Height += 50 * dpiScale; // Extra space for scaled content
            }
            
            // Ensure minimum size
            MinWidth = 350 * dpiScale;
            MinHeight = 500 * dpiScale;
            
            // Set maximum size to prevent oversizing
            MaxWidth = 650 * dpiScale;
            MaxHeight = 750 * dpiScale;
        }

        private void SignIn_Click(object sender, RoutedEventArgs e)
        {
            string username = UsernameTextBox.Text.Trim();
            string password = PasswordBox.Password;
            
            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                StatusMessage.Text = "Please enter both username and password.";
                StatusMessage.Foreground = new SolidColorBrush(Colors.Red);
                return;
            }
            
            // Simple validation (in real app, this would be proper authentication)
            if (username.Contains("@") && password.Length >= 4)
            {
                StatusMessage.Text = "Login successful! Opening main application...";
                StatusMessage.Foreground = new SolidColorBrush(Colors.Green);
                
                // Open main window and close login
                var mainWindow = new MainWindow();
                mainWindow.Show();
                this.Close();
            }
            else
            {
                StatusMessage.Text = "Invalid credentials. Please try again.";
                StatusMessage.Foreground = new SolidColorBrush(Colors.Red);
            }
        }

        private void Register_Click(object sender, RoutedEventArgs e)
        {
            var registrationWindow = new StudentRegistrationWindow();
            registrationWindow.Show();
            this.Close();
        }

        private void ForgotPassword_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Password reset functionality would be implemented here.\n\nFor demo purposes, use any email and password with 4+ characters.", 
                          "Forgot Password", 
                          MessageBoxButton.OK, 
                          MessageBoxImage.Information);
        }
    }
}
