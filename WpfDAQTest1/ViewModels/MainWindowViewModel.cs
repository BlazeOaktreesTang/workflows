using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;
using WpfDAQTest1.Models;
using WpfDAQTest1.Services;

namespace WpfDAQTest1.ViewModels
{
    public class MainWindowViewModel : BindableBase
    {
        private readonly IRegionManager _regionManager;
        private readonly IEventAggregator _eventAggregator;
        private readonly AlarmManager _alarmManager;
        public DelegateCommand<string> NavigateCommand { get; }
        public DelegateCommand<NotificationMessage> CloseNotificationCommand { get; }
        public DelegateCommand<NotificationMessage> NotificationClickCommand { get; }
        private string _currentPage = "首页";
        /// <summary>当前页面标题。</summary>
        public string CurrentPage { get => _currentPage; set => SetProperty(ref _currentPage, value); }
        private string _statusMessage = "就绪";
        /// <summary>状态栏消息。</summary>
        public string StatusMessage { get => _statusMessage; set => SetProperty(ref _statusMessage, value); }
        
        public ObservableCollection<NotificationMessage> Notifications { get; } = new();

        public MainWindowViewModel(IRegionManager regionManager, IEventAggregator eventAggregator, AlarmManager alarmManager)
        {
            _regionManager = regionManager;
            _eventAggregator = eventAggregator;
            _alarmManager = alarmManager;

            NavigateCommand = new DelegateCommand<string>(NavigateFun);


            CloseNotificationCommand = new DelegateCommand<NotificationMessage>(msg =>
            {
                if (msg != null && Notifications.Contains(msg))
                    Notifications.Remove(msg);
            });

            NotificationClickCommand = new DelegateCommand<NotificationMessage>(msg =>
            {
                if (msg == null) return;

                // 移除通知
                if (Notifications.Contains(msg))
                    Notifications.Remove(msg);

                // 如果有导航目标，跳转到对应页面
                if (!string.IsNullOrEmpty(msg.NavigateTo))
                {
                    NavigateCommand.Execute(msg.NavigateTo);
                }
            });

            // 订阅全局通知事件
            //_eventAggregator.GetEvent<RefUpdateDataEvent>().Subscribe(onRefUpdateDataEvent,ThreadOption.UIThread);

            //// 页面内部导航统一回到 Shell 命令，避免内容已切换但菜单和标题仍停留在旧页面。
            //_eventAggregator.GetEvent<NavigationRequestEvent>().Subscribe(page => NavigateCommand.Execute(page));

            //// 订阅报警事件
            //_alarmManager.AlarmTriggered += OnAlarmTriggered;
            //_alarmManager.AlarmCleared += OnAlarmCleared;

            //IsConnected = true;
            //StatusMessage = "📍 首页 — 已就绪";

            //// 加载当前活跃报警数
            //ActiveAlarmCount = _alarmManager.GetActiveAlarms().Count;
            Person.DeletOldLogs();
        }
        private void NavigateFun(string page)
        {
           
                if (string.IsNullOrEmpty(page)) return;

                string viewName = page switch
                {
                    "Home" => "HomeView",
                    "Trend" => "TrendView",
                    "VisionInspection" => "VisionInspectionView",
                    "SystemSettings" => "SystemSettingsView",
                    _ => page
                };

                CurrentPage = page switch
                {
                    "Home" => "生产监控中心",
                    "Trend" => "趋势监控",
                    "VisionInspection" => "机器视觉检测",
                    "SystemSettings" => "系统设置",
                    _ => page
                };

                _regionManager.RequestNavigate("MainRegion",
                    viewName,
                    result =>
                    {
                        StatusMessage = result.Success
           ? $"📍 {CurrentPage} — 已就绪"
           : $"导航失败：{result.Exception?.Message ?? "未知错误"}";

                        System.Diagnostics.Debug.WriteLine(
                            $"Navigation success: {result.Success}, exception: {result.Exception}");
                    });

            
        }
        private void onRefUpdateDataEvent(string obj)
        {
            
        }
    }
}
