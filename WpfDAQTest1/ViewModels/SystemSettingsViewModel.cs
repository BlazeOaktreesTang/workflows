using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using WpfDAQTest1.Models;

namespace WpfDAQTest1.ViewModels
{
    public class SystemSettingsViewModel:BindableBase
    {
        public ObservableCollection<string> AvailableThemes { get; } = new() { "DarkTheme", "LightTheme" };
        private string _selectedTheme = "DarkTheme";
        public string SelectedTheme
        {
            get => _selectedTheme;
            set
            {
                if (SetProperty(ref _selectedTheme, value))
                {
                    ApplyTheme(value);
                }
            }
        }
        private string _statusMessage = "就绪";
        /// <summary>操作状态消息。</summary>
        public string StatusMessage { get => _statusMessage; set => SetProperty(ref _statusMessage, value); }
        private string s_Ref = "123";
        
        public string sRef { get => s_Ref; set => SetProperty(ref s_Ref, value); }
        public DelegateCommand SetRefCommand { get; set; }
        public double dRef = 0;
        readonly IEventAggregator _ea;
        public SystemSettingsViewModel(IEventAggregator ea)
        {
            SetRefCommand = new DelegateCommand(SetRefFun);
            _ea = ea;
            System.Diagnostics.Debug.WriteLine("SystemSettingsViewModel 创建");
        }
        private void SetRefFun()
        {
            dRef += Convert.ToDouble(sRef);
            _ea.GetEvent<RefUpdateDataEvent>().Publish(dRef.ToString());
        }
        private void ApplyTheme(string themeName)
        {
            var app = Application.Current;
            if (app == null) return;

            try
            {
                var resources = app.Resources.MergedDictionaries;

                // 找到并移除现有的主题字典
                var existingTheme = resources.FirstOrDefault(d => d.Source != null && d.Source.ToString().Contains("Theme.xaml"));
                if (existingTheme != null)
                {
                    resources.Remove(existingTheme);
                }

                // 使用与 App.xaml 一致的相对路径添加新主题
                resources.Add(new ResourceDictionary
                {
                    Source = new Uri($"Themes/{themeName}.xaml", UriKind.Relative)
                });

                StatusMessage = $"✓ 主题已切换至 {themeName}";
            }
            catch (Exception ex)
            {
                StatusMessage = $"✗ 主题切换失败: {ex.Message}";
            }
        }
    }
}
