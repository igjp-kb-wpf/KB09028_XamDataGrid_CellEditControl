using KB9028_WpfApp1.Infrastructure;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KB9028_WpfApp1.Model
{
    internal class SampleDataItem : ObservableObject
    {
		private int _id;

		public int ID
		{
			get { return _id; }
			set { _id = value; OnPropertyChanged(); }
		}

        private String? _customerName;

        public String? CustomerName
        {
            get { return _customerName; }
            set { _customerName = value; OnPropertyChanged(); }
        }

		private String? _productName;

		public String? ProductName
		{
			get { return _productName; }
			set { _productName = value; OnPropertyChanged(); }
		}

		private bool _isShipped;

		public bool IsShipped
		{
			get { return _isShipped; }
			set { _isShipped = value; OnPropertyChanged(); }
		}

		private DateTime? _shippedDate;

		public DateTime? ShippedDate
		{
			get { return _shippedDate; }
			set { _shippedDate = value; OnPropertyChanged(); }
		}

		public SampleDataItem()
		{

		}
	}
}
