using System;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;

namespace ResponsiveWpfApp
{
    public partial class ProductManagementWindow : Window
    {
        public ObservableCollection<Product> Products { get; set; }
        private Product _selectedProduct;
        private bool _isEditMode = false;

        public ProductManagementWindow()
        {
            InitializeComponent();
            Products = new ObservableCollection<Product>();
            ProductsDataGrid.ItemsSource = Products;
            SetResponsiveSize();
            LoadSampleData();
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
            
            // Set minimum sizes to allow full maximization
            MinWidth = 800 * dpiScale;
            MinHeight = 600 * dpiScale;
            
            // Remove maximum size constraints to allow full screen usage
            MaxWidth = double.PositiveInfinity;
            MaxHeight = double.PositiveInfinity;
        }

        private void UpdateLayoutForWindowSize(Size windowSize)
        {
            // Adjust form layout based on window width
            if (windowSize.Width < 1000)
            {
                // Compact layout - 2 columns
                ProductFormGrid.ColumnDefinitions.Clear();
                ProductFormGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
                ProductFormGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
                
                // Rearrange controls for 2-column layout
                RearrangeFormControls(2);
            }
            else if (windowSize.Width < 1400)
            {
                // Medium layout - 3 columns
                ProductFormGrid.ColumnDefinitions.Clear();
                for (int i = 0; i < 3; i++)
                {
                    ProductFormGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
                }
                RearrangeFormControls(3);
            }
            else
            {
                // Large layout - 4 columns (default)
                ProductFormGrid.ColumnDefinitions.Clear();
                for (int i = 0; i < 4; i++)
                {
                    ProductFormGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
                }
                RearrangeFormControls(4);
            }
        }

        private void RearrangeFormControls(int columns)
        {
            var controls = ProductFormGrid.Children.OfType<StackPanel>().ToList();
            
            for (int i = 0; i < controls.Count; i++)
            {
                var control = controls[i];
                Grid.SetColumn(control, i % columns);
                Grid.SetRow(control, i / columns);
            }
        }

        private void LoadSampleData()
        {
            // Add some sample products with row numbers
            var sampleProducts = new[]
            {
                new Product
                {
                    BarCode = "123456789",
                    ProductName = "Cotton T-Shirt",
                    Type = "Clothing",
                    Model = "Basic",
                    CostPrice = 15.00m,
                    MRP = 25.00m,
                    SellingPrice = 22.00m,
                    Discounts = 0.12m,
                    Size = "M",
                    Style = "Casual",
                    Color = "Blue",
                    BatchNo = "B001",
                    Stock = 50
                },
                new Product
                {
                    BarCode = "987654321",
                    ProductName = "Running Shoes",
                    Type = "Footwear",
                    Model = "Premium",
                    CostPrice = 45.00m,
                    MRP = 80.00m,
                    SellingPrice = 70.00m,
                    Discounts = 0.125m,
                    Size = "L",
                    Style = "Sport",
                    Color = "Black",
                    BatchNo = "B002",
                    Stock = 25
                },
                new Product
                {
                    BarCode = "456789123",
                    ProductName = "Denim Jeans",
                    Type = "Clothing",
                    Model = "Deluxe",
                    CostPrice = 30.00m,
                    MRP = 60.00m,
                    SellingPrice = 50.00m,
                    Discounts = 0.167m,
                    Size = "L",
                    Style = "Casual",
                    Color = "Blue",
                    BatchNo = "B003",
                    Stock = 35
                }
            };

            foreach (var product in sampleProducts)
            {
                Products.Add(product);
            }
        }

        private void Add_Click(object sender, RoutedEventArgs e)
        {
            if (ValidateForm())
            {
                var product = CreateProductFromForm();
                
                if (_isEditMode && _selectedProduct != null)
                {
                    // Update existing product
                    var index = Products.IndexOf(_selectedProduct);
                    Products[index] = product;
                    _isEditMode = false;
                    _selectedProduct = null;
                }
                else
                {
                    // Add new product
                    Products.Add(product);
                }
                
                ClearForm();
                MessageBox.Show(_isEditMode ? "Product updated successfully!" : "Product added successfully!", 
                              "Success", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private void Edit_Click(object sender, RoutedEventArgs e)
        {
            if (ProductsDataGrid.SelectedItem is Product selectedProduct)
            {
                _selectedProduct = selectedProduct;
                _isEditMode = true;
                PopulateFormFromProduct(selectedProduct);
            }
            else
            {
                MessageBox.Show("Please select a product to edit.", "No Selection", 
                              MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            ClearForm();
            _isEditMode = false;
            _selectedProduct = null;
        }

        private void UploadItems_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Upload functionality would be implemented here.\nThis could include CSV import, Excel import, or bulk data entry.", 
                          "Upload Items", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void ProductsDataGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            // Optional: Auto-populate form when selecting a row
            if (ProductsDataGrid.SelectedItem is Product selectedProduct && !_isEditMode)
            {
                PopulateFormFromProduct(selectedProduct);
            }
        }

        private bool ValidateForm()
        {
            if (string.IsNullOrWhiteSpace(BarCodeTextBox.Text))
            {
                MessageBox.Show("Bar Code is required.", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                BarCodeTextBox.Focus();
                return false;
            }

            if (ProductNameComboBox.Text == "Select Product" || string.IsNullOrWhiteSpace(ProductNameComboBox.Text))
            {
                MessageBox.Show("Product Name is required.", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                ProductNameComboBox.Focus();
                return false;
            }

            if (!decimal.TryParse(CostPriceTextBox.Text, out _))
            {
                MessageBox.Show("Please enter a valid Cost Price.", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                CostPriceTextBox.Focus();
                return false;
            }

            if (!decimal.TryParse(MRPTextBox.Text, out _))
            {
                MessageBox.Show("Please enter a valid MRP.", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                MRPTextBox.Focus();
                return false;
            }

            if (!decimal.TryParse(SellingPriceTextBox.Text, out _))
            {
                MessageBox.Show("Please enter a valid Selling Price.", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                SellingPriceTextBox.Focus();
                return false;
            }

            if (!int.TryParse(StockTextBox.Text, out _))
            {
                MessageBox.Show("Please enter a valid Stock quantity.", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                StockTextBox.Focus();
                return false;
            }

            return true;
        }

        private Product CreateProductFromForm()
        {
            return new Product
            {
                BarCode = BarCodeTextBox.Text,
                ProductName = ProductNameComboBox.Text,
                Type = TypeComboBox.Text == "Select Type" ? "" : TypeComboBox.Text,
                Model = ModelComboBox.Text == "Select Model" ? "" : ModelComboBox.Text,
                CostPrice = decimal.Parse(CostPriceTextBox.Text),
                MRP = decimal.Parse(MRPTextBox.Text),
                SellingPrice = decimal.Parse(SellingPriceTextBox.Text),
                //Discounts = string.IsNullOrWhiteSpace(DiscountsTextBox.Text) ? 0 : decimal.Parse(DiscountsTextBox.Text) / 100,
                Size = SizeComboBox.Text == "Select Size" ? "" : SizeComboBox.Text,
                Style = StyleComboBox.Text == "Select Style" ? "" : StyleComboBox.Text,
                Color = ColorComboBox.Text == "Select Color" ? "" : ColorComboBox.Text,
                BatchNo = BatchNoTextBox.Text,
                Stock = int.Parse(StockTextBox.Text)
            };
        }

        private void PopulateFormFromProduct(Product product)
        {
            BarCodeTextBox.Text = product.BarCode;
            ProductNameComboBox.Text = product.ProductName;
            TypeComboBox.Text = string.IsNullOrEmpty(product.Type) ? "Select Type" : product.Type;
            ModelComboBox.Text = string.IsNullOrEmpty(product.Model) ? "Select Model" : product.Model;
            CostPriceTextBox.Text = product.CostPrice.ToString("F2");
            MRPTextBox.Text = product.MRP.ToString("F2");
            SellingPriceTextBox.Text = product.SellingPrice.ToString("F2");
            //DiscountsTextBox.Text = (product.Discounts * 100).ToString("F1");
            SizeComboBox.Text = string.IsNullOrEmpty(product.Size) ? "Select Size" : product.Size;
            StyleComboBox.Text = string.IsNullOrEmpty(product.Style) ? "Select Style" : product.Style;
            ColorComboBox.Text = string.IsNullOrEmpty(product.Color) ? "Select Color" : product.Color;
            BatchNoTextBox.Text = product.BatchNo;
            StockTextBox.Text = product.Stock.ToString();
        }

        private void ClearForm()
        {
            BarCodeTextBox.Clear();
            ProductNameComboBox.SelectedIndex = 0;
            TypeComboBox.SelectedIndex = 0;
            ModelComboBox.SelectedIndex = 0;
            CostPriceTextBox.Clear();
            MRPTextBox.Clear();
            SellingPriceTextBox.Clear();
            //DiscountsTextBox.Clear();
            SizeComboBox.SelectedIndex = 0;
            StyleComboBox.SelectedIndex = 0;
            ColorComboBox.SelectedIndex = 0;
            BatchNoTextBox.Clear();
            StockTextBox.Clear();
        }
    }

}
