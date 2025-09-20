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

namespace _20._09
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
        private async void TimerButton_Click(object sender, RoutedEventArgs e)
        {
            TimerButton.IsEnabled = false;

            for (int i = 10; i > 0; i--)
            {
                TimerButton.Content = i.ToString();
                await Task.Delay(1000);
            }

            TimerButton.Content = "Start";
            TimerButton.IsEnabled = true;
        }
    }
}
