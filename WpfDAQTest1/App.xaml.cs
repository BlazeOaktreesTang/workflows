using System.Configuration;
using System.Data;
using System.IO;
using System.Windows;
using WpfDAQTest1.ViewModels;
using WpfDAQTest1.Views;

namespace WpfDAQTest1
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : PrismApplication
    {
        private FileSystemWatcher? _configWatcher;
        private CancellationTokenSource? _debounceCts;
        //private RuntimeSettingsService? _runtimeSettingsService;
        //private LoggingLevelSwitch? _loggingLevelSwitch;
        protected override Window CreateShell()
        {
            return Container.Resolve<MainWindow>();
            //var window = Container.Resolve<MainWindow>();
            //window.DataContext = Container.Resolve<MainWindowViewModel>();
            //return window;
        }
        protected override void RegisterTypes(IContainerRegistry containerRegistry)
        {
            containerRegistry.RegisterSingleton<MainWindowViewModel>();
            containerRegistry.RegisterSingleton<HomeViewModel>();
            containerRegistry.RegisterSingleton<SystemSettingsViewModel>();
            containerRegistry.RegisterSingleton<TrendViewModel>();
            containerRegistry.RegisterSingleton<VisionInspectionViewModel>();
            containerRegistry.RegisterForNavigation<MainWindow>();
            containerRegistry.RegisterForNavigation<HomeView>();
            containerRegistry.RegisterForNavigation<SystemSettingsView>();
            containerRegistry.RegisterForNavigation<TrendView>();
            containerRegistry.RegisterForNavigation<VisionInspectionView>();

        }
    }

}
