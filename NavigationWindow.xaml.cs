using System;
using System.Windows;
using System.Windows.Controls;

namespace ResponsiveWpfApp
{
    public partial class NavigationWindow : Window
    {
        public NavigationWindow()
        {
            InitializeComponent();
        }

        // Toggle submenu visibility
        private void ToggleSubMenu_Click(object sender, RoutedEventArgs e)
        {
            Button clickedButton = sender as Button;
            
            if (clickedButton == UserManagementBtn)
            {
                ToggleSubmenu(UserManagementSubMenu, UserManagementIcon);
            }
            else if (clickedButton == ProductsBtn)
            {
                ToggleSubmenu(ProductsSubMenu, ProductsIcon);
            }
            else if (clickedButton == ReportsBtn)
            {
                ToggleSubmenu(ReportsSubMenu, ReportsIcon);
            }
            else if (clickedButton == SettingsBtn)
            {
                ToggleSubmenu(SettingsSubMenu, SettingsIcon);
            }
        }

        private void ToggleSubmenu(StackPanel submenu, TextBlock icon)
        {
            if (submenu.Visibility == Visibility.Collapsed)
            {
                submenu.Visibility = Visibility.Visible;
                icon.Text = "▼";
            }
            else
            {
                submenu.Visibility = Visibility.Collapsed;
                icon.Text = "▶";
            }
        }

        // Handle menu item clicks
        private void MenuItem_Click(object sender, RoutedEventArgs e)
        {
            Button clickedButton = sender as Button;
            string buttonContent = clickedButton.Content.ToString();
            
            // Update page title and content based on selection
            UpdatePageContent(buttonContent);
        }

        private void UpdatePageContent(string menuItem)
        {
            // Clear current content
            ContentArea.Children.Clear();
            
            // Update page title and subtitle
            switch (menuItem)
            {
                case "📊 Dashboard":
                    ShowDashboardContent();
                    break;
                case "• View Users":
                    ShowUsersContent();
                    break;
                case "• Add User":
                    ShowAddUserContent();
                    break;
                case "• Edit User":
                    ShowEditUserContent();
                    break;
                case "• User Permissions":
                    ShowUserPermissionsContent();
                    break;
                case "• Product List":
                    ShowProductListContent();
                    break;
                case "• Add Product":
                    ShowAddProductContent();
                    break;
                case "• Categories":
                    ShowCategoriesContent();
                    break;
                case "• Inventory":
                    ShowInventoryContent();
                    break;
                case "• Price Management":
                    ShowPriceManagementContent();
                    break;
                case "• Sales Reports":
                    ShowSalesReportsContent();
                    break;
                case "• User Activity":
                    ShowUserActivityContent();
                    break;
                case "• Financial Reports":
                    ShowFinancialReportsContent();
                    break;
                case "• Export Data":
                    ShowExportDataContent();
                    break;
                case "• General Settings":
                    ShowGeneralSettingsContent();
                    break;
                case "• Security":
                    ShowSecurityContent();
                    break;
                case "• Notifications":
                    ShowNotificationsContent();
                    break;
                case "• Backup & Restore":
                    ShowBackupRestoreContent();
                    break;
                case "❓ Help & Support":
                    ShowHelpContent();
                    break;
                case "🚪 Logout":
                    HandleLogout();
                    break;
                default:
                    ShowDefaultContent(menuItem);
                    break;
            }
        }

        private void ShowDashboardContent()
        {
            PageTitle.Text = "Dashboard";
            PageSubtitle.Text = "Welcome to the navigation demo";
            
            // Add dashboard content
            var titleBlock = new TextBlock
            {
                Text = "Dashboard Overview",
                Style = (Style)FindResource("HeaderTextStyle"),
                Foreground = System.Windows.Media.Brushes.DarkSlateGray,
                Margin = new Thickness(0, 0, 0, 20)
            };
            ContentArea.Children.Add(titleBlock);

            // Add stats grid
            var statsGrid = new Grid();
            statsGrid.ColumnDefinitions.Add(new ColumnDefinition());
            statsGrid.ColumnDefinitions.Add(new ColumnDefinition());
            statsGrid.ColumnDefinitions.Add(new ColumnDefinition());

            AddStatsCard(statsGrid, 0, "👥", "Total Users", "1,234", "#FF3498DB");
            AddStatsCard(statsGrid, 1, "📦", "Products", "567", "#FF2ECC71");
            AddStatsCard(statsGrid, 2, "📈", "Sales", "$89,123", "#FFE74C3C");

            ContentArea.Children.Add(statsGrid);

            // Add recent activity
            var activityTitle = new TextBlock
            {
                Text = "Recent Activity",
                Style = (Style)FindResource("HeaderTextStyle"),
                Foreground = System.Windows.Media.Brushes.DarkSlateGray,
                Margin = new Thickness(0, 30, 0, 15)
            };
            ContentArea.Children.Add(activityTitle);

            AddActivityItem("• New user registered: john.doe@example.com");
            AddActivityItem("• Product updated: Wireless Headphones");
            AddActivityItem("• Sales report generated for Q4 2024");
        }

        private void AddStatsCard(Grid parent, int column, string icon, string title, string value, string color)
        {
            var border = new Border
            {
                Background = (System.Windows.Media.Brush)new System.Windows.Media.BrushConverter().ConvertFrom(color),
                CornerRadius = new CornerRadius(8),
                Margin = new Thickness(5),
                Padding = new Thickness(20)
            };
            Grid.SetColumn(border, column);

            var stackPanel = new StackPanel();
            
            var iconBlock = new TextBlock
            {
                Text = icon,
                FontSize = 30,
                HorizontalAlignment = HorizontalAlignment.Center,
                Foreground = System.Windows.Media.Brushes.White
            };
            
            var titleBlock = new TextBlock
            {
                Text = title,
                Style = (Style)FindResource("ResponsiveTextStyle"),
                HorizontalAlignment = HorizontalAlignment.Center,
                Foreground = System.Windows.Media.Brushes.White
            };
            
            var valueBlock = new TextBlock
            {
                Text = value,
                FontSize = 24,
                FontWeight = FontWeights.Bold,
                HorizontalAlignment = HorizontalAlignment.Center,
                Foreground = System.Windows.Media.Brushes.White
            };

            stackPanel.Children.Add(iconBlock);
            stackPanel.Children.Add(titleBlock);
            stackPanel.Children.Add(valueBlock);
            border.Child = stackPanel;
            parent.Children.Add(border);
        }

        private void AddActivityItem(string text)
        {
            var border = new Border
            {
                Background = System.Windows.Media.Brushes.WhiteSmoke,
                CornerRadius = new CornerRadius(5),
                Padding = new Thickness(15),
                Margin = new Thickness(0, 0, 0, 10)
            };

            var textBlock = new TextBlock
            {
                Text = text,
                Style = (Style)FindResource("ResponsiveTextStyle")
            };

            border.Child = textBlock;
            ContentArea.Children.Add(border);
        }

        private void ShowUsersContent()
        {
            PageTitle.Text = "User Management";
            PageSubtitle.Text = "View and manage system users";
            
            var titleBlock = new TextBlock
            {
                Text = "User List",
                Style = (Style)FindResource("HeaderTextStyle"),
                Foreground = System.Windows.Media.Brushes.DarkSlateGray
            };
            ContentArea.Children.Add(titleBlock);

            var descBlock = new TextBlock
            {
                Text = "Here you can view all registered users, their roles, and manage their accounts.",
                Style = (Style)FindResource("ResponsiveTextStyle"),
                Margin = new Thickness(0, 0, 0, 20)
            };
            ContentArea.Children.Add(descBlock);
        }

        private void ShowAddUserContent()
        {
            PageTitle.Text = "Add New User";
            PageSubtitle.Text = "Create a new user account";
            
            var titleBlock = new TextBlock
            {
                Text = "User Registration Form",
                Style = (Style)FindResource("HeaderTextStyle"),
                Foreground = System.Windows.Media.Brushes.DarkSlateGray
            };
            ContentArea.Children.Add(titleBlock);
        }

        private void ShowEditUserContent()
        {
            PageTitle.Text = "Edit User";
            PageSubtitle.Text = "Modify user information";
            
            var titleBlock = new TextBlock
            {
                Text = "Edit User Details",
                Style = (Style)FindResource("HeaderTextStyle"),
                Foreground = System.Windows.Media.Brushes.DarkSlateGray
            };
            ContentArea.Children.Add(titleBlock);
        }

        private void ShowUserPermissionsContent()
        {
            PageTitle.Text = "User Permissions";
            PageSubtitle.Text = "Manage user roles and permissions";
            
            var titleBlock = new TextBlock
            {
                Text = "Permission Management",
                Style = (Style)FindResource("HeaderTextStyle"),
                Foreground = System.Windows.Media.Brushes.DarkSlateGray
            };
            ContentArea.Children.Add(titleBlock);
        }

        private void ShowProductListContent()
        {
            PageTitle.Text = "Products";
            PageSubtitle.Text = "Browse and manage products";
            
            var titleBlock = new TextBlock
            {
                Text = "Product Catalog",
                Style = (Style)FindResource("HeaderTextStyle"),
                Foreground = System.Windows.Media.Brushes.DarkSlateGray
            };
            ContentArea.Children.Add(titleBlock);
        }

        private void ShowAddProductContent()
        {
            PageTitle.Text = "Add Product";
            PageSubtitle.Text = "Create a new product entry";
            
            var titleBlock = new TextBlock
            {
                Text = "New Product Form",
                Style = (Style)FindResource("HeaderTextStyle"),
                Foreground = System.Windows.Media.Brushes.DarkSlateGray
            };
            ContentArea.Children.Add(titleBlock);
        }

        private void ShowCategoriesContent()
        {
            PageTitle.Text = "Categories";
            PageSubtitle.Text = "Manage product categories";
            
            var titleBlock = new TextBlock
            {
                Text = "Category Management",
                Style = (Style)FindResource("HeaderTextStyle"),
                Foreground = System.Windows.Media.Brushes.DarkSlateGray
            };
            ContentArea.Children.Add(titleBlock);
        }

        private void ShowInventoryContent()
        {
            PageTitle.Text = "Inventory";
            PageSubtitle.Text = "Track stock levels and inventory";
            
            var titleBlock = new TextBlock
            {
                Text = "Inventory Overview",
                Style = (Style)FindResource("HeaderTextStyle"),
                Foreground = System.Windows.Media.Brushes.DarkSlateGray
            };
            ContentArea.Children.Add(titleBlock);
        }

        private void ShowPriceManagementContent()
        {
            PageTitle.Text = "Price Management";
            PageSubtitle.Text = "Manage product pricing";
            
            var titleBlock = new TextBlock
            {
                Text = "Pricing Controls",
                Style = (Style)FindResource("HeaderTextStyle"),
                Foreground = System.Windows.Media.Brushes.DarkSlateGray
            };
            ContentArea.Children.Add(titleBlock);
        }

        private void ShowSalesReportsContent()
        {
            PageTitle.Text = "Sales Reports";
            PageSubtitle.Text = "View sales analytics and reports";
            
            var titleBlock = new TextBlock
            {
                Text = "Sales Analytics",
                Style = (Style)FindResource("HeaderTextStyle"),
                Foreground = System.Windows.Media.Brushes.DarkSlateGray
            };
            ContentArea.Children.Add(titleBlock);
        }

        private void ShowUserActivityContent()
        {
            PageTitle.Text = "User Activity";
            PageSubtitle.Text = "Monitor user activity and logs";
            
            var titleBlock = new TextBlock
            {
                Text = "Activity Logs",
                Style = (Style)FindResource("HeaderTextStyle"),
                Foreground = System.Windows.Media.Brushes.DarkSlateGray
            };
            ContentArea.Children.Add(titleBlock);
        }

        private void ShowFinancialReportsContent()
        {
            PageTitle.Text = "Financial Reports";
            PageSubtitle.Text = "View financial data and reports";
            
            var titleBlock = new TextBlock
            {
                Text = "Financial Overview",
                Style = (Style)FindResource("HeaderTextStyle"),
                Foreground = System.Windows.Media.Brushes.DarkSlateGray
            };
            ContentArea.Children.Add(titleBlock);
        }

        private void ShowExportDataContent()
        {
            PageTitle.Text = "Export Data";
            PageSubtitle.Text = "Export system data to various formats";
            
            var titleBlock = new TextBlock
            {
                Text = "Data Export Tools",
                Style = (Style)FindResource("HeaderTextStyle"),
                Foreground = System.Windows.Media.Brushes.DarkSlateGray
            };
            ContentArea.Children.Add(titleBlock);
        }

        private void ShowGeneralSettingsContent()
        {
            PageTitle.Text = "General Settings";
            PageSubtitle.Text = "Configure application settings";
            
            var titleBlock = new TextBlock
            {
                Text = "Application Configuration",
                Style = (Style)FindResource("HeaderTextStyle"),
                Foreground = System.Windows.Media.Brushes.DarkSlateGray
            };
            ContentArea.Children.Add(titleBlock);
        }

        private void ShowSecurityContent()
        {
            PageTitle.Text = "Security Settings";
            PageSubtitle.Text = "Manage security and authentication";
            
            var titleBlock = new TextBlock
            {
                Text = "Security Configuration",
                Style = (Style)FindResource("HeaderTextStyle"),
                Foreground = System.Windows.Media.Brushes.DarkSlateGray
            };
            ContentArea.Children.Add(titleBlock);
        }

        private void ShowNotificationsContent()
        {
            PageTitle.Text = "Notifications";
            PageSubtitle.Text = "Configure notification preferences";
            
            var titleBlock = new TextBlock
            {
                Text = "Notification Settings",
                Style = (Style)FindResource("HeaderTextStyle"),
                Foreground = System.Windows.Media.Brushes.DarkSlateGray
            };
            ContentArea.Children.Add(titleBlock);
        }

        private void ShowBackupRestoreContent()
        {
            PageTitle.Text = "Backup & Restore";
            PageSubtitle.Text = "Manage data backup and restoration";
            
            var titleBlock = new TextBlock
            {
                Text = "Backup Management",
                Style = (Style)FindResource("HeaderTextStyle"),
                Foreground = System.Windows.Media.Brushes.DarkSlateGray
            };
            ContentArea.Children.Add(titleBlock);
        }

        private void ShowHelpContent()
        {
            PageTitle.Text = "Help & Support";
            PageSubtitle.Text = "Get help and support information";
            
            var titleBlock = new TextBlock
            {
                Text = "Support Center",
                Style = (Style)FindResource("HeaderTextStyle"),
                Foreground = System.Windows.Media.Brushes.DarkSlateGray
            };
            ContentArea.Children.Add(titleBlock);

            var helpText = new TextBlock
            {
                Text = "Welcome to the help section. Here you can find documentation, tutorials, and contact support.",
                Style = (Style)FindResource("ResponsiveTextStyle"),
                Margin = new Thickness(0, 10, 0, 0)
            };
            ContentArea.Children.Add(helpText);
        }

        private void HandleLogout()
        {
            var result = MessageBox.Show("Are you sure you want to logout?", "Confirm Logout", 
                MessageBoxButton.YesNo, MessageBoxImage.Question);
            
            if (result == MessageBoxResult.Yes)
            {
                // Close current window and show login window
                var loginWindow = new LoginWindow();
                loginWindow.Show();
                this.Close();
            }
        }

        private void ShowDefaultContent(string menuItem)
        {
            PageTitle.Text = menuItem.Replace("•", "").Replace("📊", "").Replace("👥", "").Replace("📦", "").Replace("📈", "").Replace("⚙️", "").Replace("❓", "").Replace("🚪", "").Trim();
            PageSubtitle.Text = "Content for " + PageTitle.Text;
            
            var titleBlock = new TextBlock
            {
                Text = PageTitle.Text,
                Style = (Style)FindResource("HeaderTextStyle"),
                Foreground = System.Windows.Media.Brushes.DarkSlateGray
            };
            ContentArea.Children.Add(titleBlock);

            var descBlock = new TextBlock
            {
                Text = "This section is under development. Content will be added soon.",
                Style = (Style)FindResource("ResponsiveTextStyle"),
                Margin = new Thickness(0, 10, 0, 0)
            };
            ContentArea.Children.Add(descBlock);
        }
    }
}
