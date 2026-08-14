using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace WpfApp
{
    public partial class MainWindow : Window
    {
        private int _count = 0;

        public MainWindow()
        {
            InitializeComponent();
        }

        private void IncrementButton_Click(object sender, RoutedEventArgs e)
        {
            _count++;
            CounterLabel.Text = $"Count: {_count}";
        }

        private void ResetButton_Click(object sender, RoutedEventArgs e)
        {
            _count = 0;
            CounterLabel.Text = $"Count: {_count}";
        }
    }
}