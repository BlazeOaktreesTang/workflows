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
using WpfDAQTest1.ViewModels;

namespace WpfDAQTest1
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            var app = (App)Application.Current;
            var vm = app.Container.Resolve<MainWindowViewModel>();
            DataContext = vm;
            Loaded += (_, _) =>
            {
                System.Diagnostics.Debug.WriteLine(
                    $"DataContext: {DataContext?.GetType().FullName ?? "null"}");
            };
        }
    }
}