using System;
using System.Linq;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace ResponsiveWpfApp
{
    public partial class StudentRegistrationWindow : Window
    {
        public StudentRegistrationWindow()
        {
            InitializeComponent();
            SetResponsiveSize();
            GenerateStudentId();
            SetDefaultValues();
        }

        private void Window_SizeChanged(object sender, SizeChangedEventArgs e)
        {
            ResponsiveHelper.UpdateLayoutForWindowSize(this, e.NewSize);
            UpdateLayoutForWindowSize(e.NewSize);
        }

        private void SetResponsiveSize()
        {
            // Get DPI scaling for minimum size calculations
            var dpiXProperty = typeof(SystemParameters).GetProperty("DpiX", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static);
            var dpiX = (int)(dpiXProperty?.GetValue(null, null) ?? 96);
            double dpiScale = dpiX / 96.0;
            
            // Only set minimum sizes to allow full maximization
            MinWidth = 600 * dpiScale;
            MinHeight = 700 * dpiScale;
            
            // Remove maximum size constraints to allow full screen usage
            MaxWidth = double.PositiveInfinity;
            MaxHeight = double.PositiveInfinity;
        }

        private void UpdateLayoutForWindowSize(Size windowSize)
        {
            // Switch to single column layout for smaller windows
            if (windowSize.Width < 800)
            {
                // Single column layout
                FormGrid.ColumnDefinitions.Clear();
                FormGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
                
                // Move second column content to first column
                var secondColumnChildren = FormGrid.Children.Cast<FrameworkElement>()
                    .Where(child => Grid.GetColumn(child) == 1).ToList();
                
                foreach (var child in secondColumnChildren)
                {
                    Grid.SetColumn(child, 0);
                    if (child is StackPanel stackPanel)
                    {
                        stackPanel.Margin = new Thickness(0, 20, 0, 0);
                    }
                }
            }
            else
            {
                // Two column layout
                if (FormGrid.ColumnDefinitions.Count == 1)
                {
                    FormGrid.ColumnDefinitions.Clear();
                    FormGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
                    FormGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
                    
                    // Restore original column assignments
                    RestoreOriginalLayout();
                }
            }
        }

        private void RestoreOriginalLayout()
        {
            var allChildren = FormGrid.Children.Cast<FrameworkElement>().ToList();
            if (allChildren.Count >= 2)
            {
                Grid.SetColumn(allChildren[1], 1);
                if (allChildren[1] is StackPanel stackPanel)
                {
                    stackPanel.Margin = new Thickness(10, 0, 0, 0);
                }
            }
        }

        private void GenerateStudentId()
        {
            // Generate a unique student ID
            var random = new Random();
            var year = DateTime.Now.Year;
            var id = random.Next(1000, 9999);
            StudentIdTextBox.Text = $"STU{year}{id}";
        }

        private void SetDefaultValues()
        {
            GenderComboBox.SelectedIndex = 0;
            ProgramComboBox.SelectedIndex = 0;
            YearLevelComboBox.SelectedIndex = 0;
            DateOfBirthPicker.DisplayDateEnd = DateTime.Now.AddYears(-16); // Minimum age 16
            GraduationDatePicker.DisplayDateStart = DateTime.Now.AddYears(1);
        }

        private void Register_Click(object sender, RoutedEventArgs e)
        {
            if (ValidateForm())
            {
                ValidationMessage.Text = "Registration successful! Redirecting to login...";
                ValidationMessage.Foreground = new SolidColorBrush(Colors.Green);
                
                // Simulate registration process
                System.Threading.Tasks.Task.Delay(2000).ContinueWith(_ =>
                {
                    Dispatcher.Invoke(() =>
                    {
                        var loginWindow = new LoginWindow();
                        loginWindow.Show();
                        this.Close();
                    });
                });
            }
        }

        private bool ValidateForm()
        {
            ValidationMessage.Foreground = new SolidColorBrush(Colors.Red);
            
            // Check required fields
            if (string.IsNullOrWhiteSpace(FirstNameTextBox.Text))
            {
                ValidationMessage.Text = "First Name is required.";
                FirstNameTextBox.Focus();
                return false;
            }
            
            if (string.IsNullOrWhiteSpace(LastNameTextBox.Text))
            {
                ValidationMessage.Text = "Last Name is required.";
                LastNameTextBox.Focus();
                return false;
            }
            
            if (!DateOfBirthPicker.SelectedDate.HasValue)
            {
                ValidationMessage.Text = "Date of Birth is required.";
                DateOfBirthPicker.Focus();
                return false;
            }
            
            if (string.IsNullOrWhiteSpace(EmailTextBox.Text) || !IsValidEmail(EmailTextBox.Text))
            {
                ValidationMessage.Text = "Valid Email Address is required.";
                EmailTextBox.Focus();
                return false;
            }
            
            if (string.IsNullOrWhiteSpace(PhoneTextBox.Text))
            {
                ValidationMessage.Text = "Phone Number is required.";
                PhoneTextBox.Focus();
                return false;
            }
            
            if (ProgramComboBox.SelectedIndex <= 0)
            {
                ValidationMessage.Text = "Please select a Program/Course.";
                ProgramComboBox.Focus();
                return false;
            }
            
            if (YearLevelComboBox.SelectedIndex <= 0)
            {
                ValidationMessage.Text = "Please select a Year Level.";
                YearLevelComboBox.Focus();
                return false;
            }
            
            if (string.IsNullOrWhiteSpace(PasswordBox.Password))
            {
                ValidationMessage.Text = "Password is required.";
                PasswordBox.Focus();
                return false;
            }
            
            if (PasswordBox.Password.Length < 6)
            {
                ValidationMessage.Text = "Password must be at least 6 characters long.";
                PasswordBox.Focus();
                return false;
            }
            
            if (PasswordBox.Password != ConfirmPasswordBox.Password)
            {
                ValidationMessage.Text = "Passwords do not match.";
                ConfirmPasswordBox.Focus();
                return false;
            }
            
            if (!TermsCheckBox.IsChecked.GetValueOrDefault())
            {
                ValidationMessage.Text = "Please accept the Terms and Conditions.";
                TermsCheckBox.Focus();
                return false;
            }
            
            ValidationMessage.Text = "";
            return true;
        }

        private bool IsValidEmail(string email)
        {
            try
            {
                var emailRegex = new Regex(@"^[^@\s]+@[^@\s]+\.[^@\s]+$");
                return emailRegex.IsMatch(email);
            }
            catch
            {
                return false;
            }
        }

        private void BackToLogin_Click(object sender, RoutedEventArgs e)
        {
            var loginWindow = new LoginWindow();
            loginWindow.Show();
            this.Close();
        }
    }
}
