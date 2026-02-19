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

namespace StarProCleanPC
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

        private void lbfastclean_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            FastCleanWindow fastCleanWindow = new FastCleanWindow();
            fastCleanWindow.Show();
        }

        private void lbfullclean_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            FullCleanWindow fullCleanWindow = new FullCleanWindow();
            fullCleanWindow.Show();
        }
    }
}