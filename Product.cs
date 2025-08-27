using System;
using System.ComponentModel;

namespace ResponsiveWpfApp
{
    public class Product : INotifyPropertyChanged
    {
        private string _barCode;
        private string _productName;
        private string _type;
        private string _model;
        private decimal _costPrice;
        private decimal _mrp;
        private decimal _sellingPrice;
        private decimal _discounts;
        private string _size;
        private string _style;
        private string _color;
        private string _batchNo;
        private int _stock;

        public string BarCode
        {
            get => _barCode;
            set { _barCode = value; OnPropertyChanged(nameof(BarCode)); }
        }

        public string ProductName
        {
            get => _productName;
            set { _productName = value; OnPropertyChanged(nameof(ProductName)); }
        }

        public string Type
        {
            get => _type;
            set { _type = value; OnPropertyChanged(nameof(Type)); }
        }

        public string Model
        {
            get => _model;
            set { _model = value; OnPropertyChanged(nameof(Model)); }
        }

        public decimal CostPrice
        {
            get => _costPrice;
            set { _costPrice = value; OnPropertyChanged(nameof(CostPrice)); }
        }

        public decimal MRP
        {
            get => _mrp;
            set { _mrp = value; OnPropertyChanged(nameof(MRP)); }
        }

        public decimal SellingPrice
        {
            get => _sellingPrice;
            set { _sellingPrice = value; OnPropertyChanged(nameof(SellingPrice)); }
        }

        public decimal Discounts
        {
            get => _discounts;
            set { _discounts = value; OnPropertyChanged(nameof(Discounts)); }
        }

        public string Size
        {
            get => _size;
            set { _size = value; OnPropertyChanged(nameof(Size)); }
        }

        public string Style
        {
            get => _style;
            set { _style = value; OnPropertyChanged(nameof(Style)); }
        }

        public string Color
        {
            get => _color;
            set { _color = value; OnPropertyChanged(nameof(Color)); }
        }

        public string BatchNo
        {
            get => _batchNo;
            set { _batchNo = value; OnPropertyChanged(nameof(BatchNo)); }
        }

        public int Stock
        {
            get => _stock;
            set { _stock = value; OnPropertyChanged(nameof(Stock)); }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
