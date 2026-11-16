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

namespace WPF_Day1_FirstApp_Solution
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            // initierar gränssnittet som definierats i XAML.
            InitializeComponent();
        }
        private void GreetButton_Click(object sender, RoutedEventArgs e)
        {
            string name = nameTextBox.Text.Trim();

            if (string.IsNullOrWhiteSpace(name))
            {
                MessageBox.Show(
                    "Du måste skriva in ditt namn!",
                    "Varning"
                );

                return;
            }

            MessageBox.Show(
                $"Hej {name}! Välkommen till WPF!",
                "Hälsning"
            );
        }

        private void ClearButton_Click(object sender, RoutedEventArgs e)
        {
            nameTextBox.Clear();
            nameTextBox.Focus(); // Gör att markören hamnar i textrutan igen.
        }
    }
}