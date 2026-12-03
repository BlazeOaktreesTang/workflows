using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WpfDAQTest1.Models;

namespace WpfDAQTest1.ViewModels
{
    public class TrendViewModel:BindableBase
    {
        private string s_Ref = "345";

        public string sRef { get => s_Ref; set => SetProperty(ref s_Ref, value); }
        readonly IEventAggregator _ea;
        public TrendViewModel(IEventAggregator ea)
        {
            _ea = ea;
            _ea.GetEvent<RefUpdateDataEvent>().Subscribe(onRefUpdateDataEvent, ThreadOption.UIThread);
            System.Diagnostics.Debug.WriteLine("TrendViewModel 创建");
        }
        private void onRefUpdateDataEvent(string obj)
        {
            sRef = (string)obj;
        }
    }
}
