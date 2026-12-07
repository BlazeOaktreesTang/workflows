using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Documents;
using System.Xml;
//using JW18001B.Helpers;
using WpfDAQTest1.Models;

namespace WpfDAQTest1
{
    internal class Person

    {
        public static string sWindowTitle = "JW18001_FA-20261204_1";
        //public static int i_TestDelay = 0;
        public static int[] i_TestDelay = new int[5] {800, 800, 800, 800, 800 };
        public static int i_Threshold = -1;
        public static int i_TestType = 0;
        public static int iFinishToPos = 0;
        public static bool bCameraConnectAutoFresh;
        public static bool b_ILOppositeNumber;
        public static int iTestPosMoreDelayTimes = 0;
        public static int iNeedDelayPolarMore = 0;
        public static int iImageSaveType = 0;
        public static string sImageLimit = "0,0,0,0";
        //public static int iCurrentMode = 0;
        public static ObservableCollection<string> ThresholdNames = new ObservableCollection<string>();
        public static bool b_CheckWave1;
        public static bool b_CheckWave2;
        public static bool b_CheckWave3;
        public static bool b_CheckWave4;
        public static string[] TestWave;
        public static int iNeedSavePositions = 0;
        public static bool bSerialNumberTemp;


        public static ObservableCollection<string> Threshold { get; set; } = new ObservableCollection<string>();
        public static Dictionary<int, string> DicWave = new Dictionary<int, string>
        {
            {0,string.Empty},
            {1, "850"},
            {2, "1300"},
            {3, "1310"},
            {4, "1490"},
            {5, "1550"},
            {6, "1625"}
        };
        /// <summary>
        /// 服务器名称
        /// </summary>
        public static string ServerName;

        /// <summary>
        /// 登录名
        /// </summary>
        public static string ServerLoginName;

        /// <summary>
        /// 登录密码
        /// </summary>
        public static string ServerLoginPsd;

        /// <summary>
        /// 数据库名称
        /// </summary>
        public static string DbName;
        public static bool bUseRemote;
        //files
        public const string XmlPath = @".\Config.xml";

        //dirs
        public const string Configdir = @".\Config";

        public const string Config = "Config";
        public const string Templatedir = @".\Template";
        public const string Template = "Template";
        public const string Defaultsavedir = @"DefaultSave\";
        public const string saveDir = @"Save\";
        public const string Defaultsave = "DefaultSave";

        public static string LoginName;
        public static string LoginPsd;
        public static bool bLogin;
        public static int[] iExposure = new int[2];
        public static int[] iContrast = new int[2];
        public static int[] iSaturation = new int[2];
        public static int[] iGamma = new int[2];
        public static int[] iSharpness = new int[2];
        public static int[] iBrightNess = new int[2];
        public static int[] iExposureLimit = new int[2];
        public static string OCSerialNumbers;

        public static string ConfigFile;
        public static bool MemsRLRef;
        public static bool MemsRLRefAll;
        public static int Relay1500ms = 0;
        public static bool ReadRlData;

        public static string Templatefile;
        public static string StartupPath = AppDomain.CurrentDomain.BaseDirectory;
        public static string saveSingleExlDirectory;
        public static string saveTemplateExlDirectory;

        //excel扩展
        public static string ExcelExtension = ".xlsx";

       
        /// <summary>
        /// 测试类型选择
        /// </summary>
        public static string[] TestType = { "IL", "IL-RL", "RL" };

        /// <summary>
        /// 光源选择
        /// </summary>
        public static string[] SourceWave = { "-", "850", "1300", "1310", "1550" };

        //功率计选择
        public static string[] Power = { "18001", "18000" };

        public static string[] QueryField =
        {
            "SerialNum", "WorkNo", "Oper", "ProductNum", "Customer",
            "BatchNum", "OrderNum", "CableId", "CableType", "CableInfo", "CableSpec", "TestTime"
        };

        //public static int TestChannel;
        public static int TestChannel = 48;

       
        public static int SourceConfigRow;
        //public static List<object[]> Threshold = new List<object[]>();
        public static bool IsLink;
        public static bool IsDeviceInit;
       

        public static bool IsSendConnect;
        public static int SendCount;
        public const int SendCountMax = 5;
        public static int SelThreId;
        public static bool IsEdit;
        public static bool IsBulkEdit;
        
        public static bool IsMonitor = true;
        public static bool Isflag = true;
        public static bool bMyDebug = false;

        public static void MyMessageBox(string strText)
        {
            Application.Current.Dispatcher.Invoke(new Action(() =>
            {
                MessageBox.Show(strText);
            }));
        }

        public static void Show(Func<bool> func)
        {
            Application.Current.Dispatcher.Invoke(new Action(() =>
            {
                func();
            }));
        }

        //public static string[] LangFile = { @".\lang\ZH-CN.xaml" @".\lang\EN-US.xaml" };
        public static string[] LangFile = { "lang/ZH-CN.xaml", "lang/EN-US.xaml" };

        public static string SelLang;
        public static string SelTest;
        public static string ReleaseVer;

        public static List<bool> Result = new List<bool>();

        public const string InvaildData = "-";
        public static string sTimeColumn = "TestTime";
        public static string sTerminalColumn = "Terminal";
        public static string sResultFail = "FAIL";
        public static string sResultPass = "PASS";
        //  public static string[,] Result;
        //public static bool Result = true;
        //public static float[,] fThresholdLimit = new float[4,2];
        public static bool bDebug
        {
            get
            {
#if DEBUG
                return true;
#endif
                return false;
            }
        }

        #region  20190412
        public static void Write(string s)
        {
            try
            { 
            string path = System.IO.Directory.GetCurrentDirectory() + @"\log\" + DateTime.Now.ToString("yyyy-MM-dd") + ".txt";
            FileStream fs = new FileStream(path, FileMode.Append);
            StreamWriter sw = new StreamWriter(fs);
            //开始写入
            sw.Write(DateTime.Now.ToString("HH:mm:ss\r\n"));
            sw.Write(s + "\r\n");
            //清空缓冲区
            sw.Flush();
            //关闭流
            sw.Close();
            fs.Close();
            }
            catch (Exception ex)
            {
                ;
            }
        }
        public static void DeletOldLogs()
        {
            try
            {
                string[] sFiles = LoadFile();
                DateTimeFormatInfo dtFormat = new DateTimeFormatInfo();// new DateTimeFormatInfo("yyyy-MM-dd");
                dtFormat.ShortDatePattern = "yyyy-MM-dd";
                for (int i = 0; i < sFiles.Length; i++)
                {
                    DateTime dt = Convert.ToDateTime(sFiles[i].Substring(sFiles[i].Length - 14, 10), dtFormat);
                    TimeSpan tmSpan = DateTime.Now - dt;
                    if (tmSpan.Days > 10)
                    {
                        File.Delete(sFiles[i]);
                    }
                }
                DeletOldImagess();
             }
            catch(Exception ex)
            {
                Person.Write(ex.ToString());
            }
}
        public static string[] LoadFile()
        {
            string path = System.IO.Directory.GetCurrentDirectory() + @"\log\";
            string[] sFiles = Directory.GetFiles(path);
            return sFiles;
        }
        public static void DeletOldImagess()
        {
            try
            {
                string path = System.IO.Directory.GetCurrentDirectory() + @"\img\";
                string[] sFiles = Directory.GetDirectories(path);
                DateTimeFormatInfo dtFormat = new DateTimeFormatInfo();// new DateTimeFormatInfo("yyyy-MM-dd");
                dtFormat.ShortDatePattern = "yyyyMMdd";
                for (int i = 0; i < sFiles.Length; i++)
                {
                    //DateTime dt = Convert.ToDateTime(sFiles[i].Substring(sFiles[i].Length - 8, 8), dtFormat);
                    DateTime dt;
                    bool bRe = DateTime.TryParseExact(sFiles[i].Substring(sFiles[i].Length - 8, 8), "yyyyMMdd",
    System.Globalization.CultureInfo.InvariantCulture, System.Globalization.DateTimeStyles.None, out dt);
                    if (bRe)
                    {
                        TimeSpan tmSpan = DateTime.Now - dt;
                        if (tmSpan.Days > 10)
                        {
                            Directory.Delete(sFiles[i],true);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Person.Write(ex.ToString());
            }
        }
        #endregion
    }
}