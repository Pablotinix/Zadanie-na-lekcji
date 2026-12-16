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

namespace WpfApp2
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

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            string wpisanyTekst = TextBox.Text;
            if (Datapicker.SelectedDate.HasValue)
            {
                string wybranaData = Datapicker.SelectedDate.Value.ToShortDateString();

               
                Listview.Items.Add($"{wpisanyTekst} + {wybranaData}");
                TextBox.Clear();
            }
            else
            {
                MessageBox.Show("Wybierz date");
            }
        }

        private void Listview_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {

        }
    }
}