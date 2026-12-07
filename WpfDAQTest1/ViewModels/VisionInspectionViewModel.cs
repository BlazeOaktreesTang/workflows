using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace WpfDAQTest1.ViewModels
{
    public class VisionInspectionViewModel:BindableBase
    {
        double dRate = 1.0;
        string s_ThreshMin = "20";
        public string sThreshMin
        {
            get { return s_ThreshMin; }
            set
            {
                try
                {
                    s_ThreshMin = value;
                    RaisePropertyChanged("sThreshMin");
                }
                catch (Exception e)
                {

                }
            }
        }
        string s_Exposure;
        public string sExposure
        {
            get { return s_Exposure; }
            set
            {
                try
                {
                    s_Exposure = value;
                    RaisePropertyChanged("sExposure");
                }
                catch (Exception ex)
                {
                    Person.Write(ex.ToString());
                }
            }
        }
        string s_Contrast;
        public string sContrast
        {
            get { return s_Contrast; }
            set
            {
                try
                {
                    s_Contrast = value;

                    RaisePropertyChanged("sContrast");
                }
                catch (Exception ex)
                {
                    Person.Write(ex.ToString());
                }
            }
        }
        string s_Saturation;
        public string sSaturation
        {
            get { return s_Saturation; }
            set
            {
                try
                {
                    s_Saturation = value;
                    RaisePropertyChanged("sSaturation");
                }
                catch (Exception ex)
                {
                    Person.Write(ex.ToString());
                }
            }
        }
        string s_Gamma;
        public string sGamma
        {
            get { return s_Gamma; }
            set
            {
                try
                {

                    s_Gamma = value;
                    RaisePropertyChanged("sGamma");
                }
                catch (Exception ex)
                {
                    Person.Write(ex.ToString());
                }
            }
        }
        string s_Sharpness;
        public string sSharpness
        {
            get { return s_Sharpness; ; }
            set
            {
                try
                {
                    s_Sharpness = value;
                    RaisePropertyChanged("sSharpness");
                }
                catch (Exception ex)
                {
                    Person.Write(ex.ToString());
                }
            }
        }
        string s_BrightNess;
        public string sBrightNess
        {
            get { return s_BrightNess; }
            set
            {
                try
                {
                    s_BrightNess = value;
                    RaisePropertyChanged("sBrightNess");
                }
                catch (Exception ex)
                {
                    Person.Write(ex.ToString());
                }
            }
        }
        public ICommand Camera1SetCommand { get; set; }
        public ICommand Camera1SaveCommand { get; set; }
    }
}
