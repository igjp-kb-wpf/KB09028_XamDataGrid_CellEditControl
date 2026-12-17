using KB9028_WpfApp1.Infrastructure;
using KB9028_WpfApp1.Model;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KB9028_WpfApp1
{
    internal class MainWindowViewModel : ObservableObject
    {
		private ObservableCollection<SampleDataItem>? _sampleData;

		public ObservableCollection<SampleDataItem>? SampleData
		{
			get { return _sampleData; }
			set { _sampleData = value; OnPropertyChanged(); }
		}

		public MainWindowViewModel()
		{
			_sampleData = new ObservableCollection<SampleDataItem>();
			_sampleData.Add(new SampleDataItem() { ID = 0, CustomerName = "田沢 泰三", ProductName = "液晶テレビ", IsShipped = true, ShippedDate = DateTime.Today });
            _sampleData.Add(new SampleDataItem() { ID = 0, CustomerName = "玉木 裕美子", ProductName = "冷蔵庫", IsShipped = false, ShippedDate = null });
        }
    }
}
