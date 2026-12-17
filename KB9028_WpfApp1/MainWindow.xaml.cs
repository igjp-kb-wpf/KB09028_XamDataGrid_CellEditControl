using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace KB9028_WpfApp1
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void xamDataGrid1_EditModeStarting(object sender, Infragistics.Windows.DataPresenter.Events.EditModeStartingEventArgs e)
        {
            // 編集モードに入ったセルが「ShippedDate」の列の場合で、
            // 「IsShipped」の列のセルの値がtrueの場合
            if (e.Cell.Field.Name == "ShippedDate" && (bool)e.Cell.Record.Cells["IsShipped"].Value)
            {
                // イベントをキャンセルして編集不可とする。
                e.Cancel = true;
            }
        }
    }
}
