using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using OpenCvSharp;
using OpenCvSharp.WpfExtensions;

namespace ImageProcessLibrary
{
    public class ImageProcess
    {
        public VideoCapture capture;

        public Mat frame;
        public Mat frame1;
        public bool IsCameraRunning = false;
        static Thread threadCamera;
        public static int iOffsetLimit = 10;

        public int iOffsetX = 0;
        public static double threshMin = 90;
        int iOffsetY = 0;
        public static int iOffSetLimitNormal = 4;
        public bool bOffset = false;
        public static bool bSavePic = false;
        int iCameraNo = 0;
        public static bool bSavePicBytes = false;
        public delegate void delegateDisconnect(int[] data);
        public static event delegateDisconnect EventDisconnect;
        int iDisconnects = 0;
        int iDisconnectsMax = 2;
        //ImageSource im_Initial1 = null;
        public static int iDelay = 40;
        public object cameraLock = new object();

        public int[] GetCentre(Mat Source)
        {
            int[] iXYCentre = new int[5];
            if (!IsCameraRunning) return iXYCentre;
            if (Source == null || Source.Width == 0) return iXYCentre;
            try
            {
                Mat mat = new Mat();
                if (bSavePic)
                {
                    Cv2.ImWrite("img\\" + DateTime.Now.ToString("yyyyMMddHHmmssfff" + "_" + iCameraNo.ToString()) + ".png", Source);
                }
                if (bSavePicBytes)
                {
                    WritePic(Source);
                }
                Cv2.CvtColor(Source, mat, ColorConversionCodes.RGB2GRAY);
                //Mat element = Cv2.GetStructuringElement(MorphShapes.Ellipse, new OpenCvSharp.Size(3, 3));
                Mat element = Cv2.GetStructuringElement(MorphShapes.Rect, new OpenCvSharp.Size(5, 5));
                double thresh = threshMin, maxValue = 255;
                Mat threshImg = mat.Threshold(thresh, maxValue, ThresholdTypes.Binary);
                Mat DilateImg = threshImg.Dilate(element);

                Mat ErodeImg = DilateImg.Erode(element);

                OpenCvSharp.Point[][] counters;
                HierarchyIndex[] hierarchyIndices;
                //Cv2.FindContours(DilateImg, out counters, out hierarchyIndices, RetrievalModes.List, ContourApproximationModes.ApproxTC89KCOS);
                Cv2.FindContours(DilateImg, out counters, out hierarchyIndices, RetrievalModes.External, ContourApproximationModes.ApproxSimple);
                //Cv2.FindContours(threshImg, out counters, out hierarchyIndices, RetrievalModes.External, ContourApproximationModes.ApproxSimple);
                if (counters.Length == 0)
                    return iXYCentre;
                int iIndex = 0;
                int len = counters[0].Length;
                for (int i = 1; i < counters.Length; i++)
                {
                    if (counters[i].Length > len)
                    {
                        iIndex = i;
                        len = counters[i].Length;
                    }
                }
                if (counters[iIndex].Length < 5)
                {
                    Write("counters[iIndex].Length:" + counters[iIndex].Length.ToString());
                    return iXYCentre;
                }
                var El = Cv2.FitEllipse(counters[iIndex]);
                iXYCentre[0] = (int)El.Center.X;
                iXYCentre[1] = (int)El.Center.Y;
                iXYCentre[2] = (int)El.Size.Width;
                iXYCentre[3] = (int)El.Size.Height;
                if (bSavePic || El.Center.Y < 0)
                {
                    Cv2.Circle(ErodeImg, (int)El.Center.X, (int)El.Center.Y, 1, Scalar.Red, -1, LineTypes.Link8, 0);
                    string sPath = "img\\" + DateTime.Now.ToString("ssfff" + "_" + iCameraNo.ToString()) + $"X_{iXYCentre[0]}_Y_{iXYCentre[1]}" + ".png";
                    Cv2.ImWrite(sPath, ErodeImg);
                }

            }
            catch (Exception ex)
            {
                //MessageBox.Show(ex.ToString());
                Write(ex.ToString());
            }
            return iXYCentre;
        }
        int GetChannel(int[] pos, int[] dXpos, int[] dYpos, int[] iChannnel)
        {
            if (!IsCameraRunning) return 0;
            if (pos[0] == 0 && pos[1] == 0) return 0;
            int iMax = 9000000;
            int TestChannel = 0;
            int[] iSquare = new int[20];
            int iTempX = 0, iTempY = 0;
            for (int i = 0; i < dXpos.Count(); i++)
            {
                if (dXpos[i] != 0)
                {
                    iTempX = pos[0] - dXpos[i];
                    iTempX = pos[1] - dYpos[i];
                    iSquare[i] = iTempX * iTempX + iTempY * iTempY;
                }
                else
                    iSquare[i] = iMax;
            }
            TestChannel = Array.IndexOf(iSquare, iSquare.Min());
            if (iSquare[TestChannel] == iMax) return 0;
            return iChannnel[TestChannel];
        }
        public int GetChannel(int[] pos, int[] dXpos, int[] dYpos)
        {
            int TestChannel = 0;
            try
            {

                if (!IsCameraRunning) return 0;
                if (pos[0] == 0 && pos[1] == 0) return 0;
                int iMax = 9000000;

                int[] iSquare = new int[dXpos.Length];
                int iTempX = 0, iTempY = 0;
                for (int i = 0; i < dXpos.Count(); i++)
                {
                    if (dXpos[i] != 0)
                    {
                        iTempX = pos[0] - dXpos[i];
                        iTempY = pos[1] - dYpos[i];
                        iSquare[i] = iTempX * iTempX + iTempY * iTempY;
                    }
                    else
                        iSquare[i] = iMax;
                }
                TestChannel = Array.IndexOf(iSquare, iSquare.Min());
                if (iSquare[TestChannel] == iMax) return 0;
            }
            catch (Exception ex)
            {
                Write(ex.ToString());
            }
            return TestChannel;
        }
        public int GetChannel(int[] pos, int[] dXpos, int[] dYpos, int iTarget)
        {
            int TestChannel = 0;
            try
            {
                if (!IsCameraRunning) return 0;
                if (pos[0] == 0 && pos[1] == 0) return 0;
                if (bOffset)
                {

                    // if ((Math.Abs(iOffsetX) <= iOffsetLimit) && (Math.Abs(iOffsetY) <= iOffsetLimit))
                    if ((Math.Abs(pos[0] - dXpos[iTarget]) <= iOffsetLimit) && (Math.Abs(pos[1] - dYpos[iTarget]) <= iOffsetLimit))
                    {
                        iOffsetX = pos[0] - dXpos[iTarget];
                        iOffsetY = pos[1] - dYpos[iTarget];
                        bOffset = false;
                        return iTarget;
                    }
                }
                if ((Math.Abs(pos[0] - dXpos[iTarget] - iOffsetX) <= iOffSetLimitNormal) && (Math.Abs(pos[1] - dYpos[iTarget] - iOffsetY) <= iOffSetLimitNormal))
                    return iTarget;
                int iMax = 9000000;

                int[] iSquare = new int[dXpos.Length];
                int iTempX = 0, iTempY = 0;
                //int iTempOffX = iOffsetX;
                //int iTempOffY = iOffsetY;
                int iTempOffX = 0;
                int iTempOffY = 0;

                for (int i = 0; i < dXpos.Count(); i++)
                {
                    if (dXpos[i] != 0)
                    {
                        iTempX = pos[0] - dXpos[i] - iTempOffX;
                        iTempY = pos[1] - dYpos[i] - iTempOffY;
                        iSquare[i] = iTempX * iTempX + iTempY * iTempY;
                    }
                    else
                        iSquare[i] = iMax;
                }
                TestChannel = Array.IndexOf(iSquare, iSquare.Min());
                //iOffsetX = pos[0] - dXpos[TestChannel];
                //iOffsetY = pos[1] - dYpos[TestChannel];
                if (iSquare[TestChannel] == iMax) return 0;
                if (TestChannel == iTarget)
                    return 0;
            }
            catch (Exception ex)
            {
                Write(ex.ToString());
            }
            return TestChannel;
        }
        public int GetChannel_20240717(int[] pos, int[] dXpos, int[] dYpos, int iTarget)
        {
            if (!IsCameraRunning) return 0;
            if (pos[0] == 0 && pos[1] == 0) return 0;
            if (iOffsetX == 800)
            {
                iOffsetX = pos[0] - dXpos[iTarget];
                iOffsetY = pos[1] - dYpos[iTarget];
                if ((Math.Abs(iOffsetX) <= iOffsetLimit) && (Math.Abs(iOffsetY) <= iOffsetLimit))
                    return iTarget;
                else
                {
                    iOffsetX = 800;
                    iOffsetY = 0;
                }
            }
            if ((Math.Abs(pos[0] - dXpos[iTarget] - iOffsetX) <= iOffSetLimitNormal) && (Math.Abs(pos[1] - dYpos[iTarget] - iOffsetY) <= iOffSetLimitNormal))
                return iTarget;
            int iMax = 9000000;
            int TestChannel = 0;
            int[] iSquare = new int[dXpos.Length];
            int iTempX = 0, iTempY = 0;
            int iTempOffX = iOffsetX;
            int iTempOffY = iOffsetY;
            if (iOffsetX == 800)
            {
                iTempOffX = 0;
                iTempOffY = 0;
            }
            for (int i = 0; i < dXpos.Count(); i++)
            {
                if (dXpos[i] != 0)
                {
                    iTempX = pos[0] - dXpos[i] - iTempOffX;
                    iTempY = pos[1] - dYpos[i] - iTempOffY;
                    iSquare[i] = iTempX * iTempX + iTempY * iTempY;
                }
                else
                    iSquare[i] = iMax;
            }
            TestChannel = Array.IndexOf(iSquare, iSquare.Min());
            iOffsetX = pos[0] - dXpos[TestChannel];
            iOffsetY = pos[1] - dYpos[TestChannel];
            if (iSquare[TestChannel] == iMax) return 0;
            return TestChannel;
        }
        public int GetChannelTest(Mat Source, int[] dXpos, int[] dYpos, int[] iChannnel)
        {
            return GetChannel(GetCentre(Source), dXpos, dYpos, iChannnel);
        }
        public void CaptureCamera()
        {
            threadCamera = new Thread(new ThreadStart(CaptureCameraCallback));
            threadCamera.Start();
        }
        public bool Open(int iCameras)
        {
            try
            {
                capture = new VideoCapture(iCameras,VideoCaptureAPIs.DSHOW);
                if(!capture.IsOpened())//if (!capture.Open(iCameras))
                {
                    Write("No camera " + iCameras.ToString());
                    return false;
                }
                frame = new Mat();
                frame1 = new Mat();
                IsCameraRunning = true;
                //CaptureCamera();
                capture.FrameWidth = 1280;
                capture.FrameHeight = 960;
                iCameraNo = iCameras;

            }
            catch (Exception ex)
            {
                IsCameraRunning = false;

                Write(ex.ToString());

            }
            return IsCameraRunning;
        }
        public bool OpenAI(int iCameras)
        {
            try
            {
                // 1. 指定高效后端（Windows 推荐 DSHOW）
                capture = new VideoCapture(iCameras, VideoCaptureAPIs.DSHOW);

                // 2. 直接检查是否打开成功，避免重复初始化
                if (!capture.IsOpened())
                {
                    Write($"Camera {iCameras} failed to open.");
                    return false;
                }

                // 3. 先设置分辨率再读取帧（减少重新初始化的概率）
                capture.FrameWidth = 640;   // 初始低分辨率
                capture.FrameHeight = 480;

                // 4. 预热摄像头（首次读取可能较慢）
                frame = new Mat();
                frame1 = new Mat();
                if (!capture.Read(frame))    // 尝试读取一帧
                {
                    Write($"Camera {iCameras} read failed.");
                    return false;
                }

                // 5. 提高分辨率（可选）
                //CaptureCamera();
                capture.FrameWidth = 1280;
                capture.FrameHeight = 960;

                IsCameraRunning = true;
                iCameraNo = iCameras;
                Write($"Camera {iCameras} opened successfully.");
            }
            catch (Exception ex)
            {
                IsCameraRunning = false;
                Write($"Camera {iCameras} error: {ex.Message}");
            }
            return IsCameraRunning;
        }
        public void InitialCamera()
        {
            frame = new Mat();
            frame1 = new Mat();
            if (capture != null)
            {
                CaptureCamera();
            }
            else
            {
                Write("capture is null:" + iCameraNo.ToString());
            }
        }
        public void SetFrameWidthHeight()
        {
            SetFrameWidthHeight(1280, 960);
        }
        public void SetFrameWidthHeight(int iWidth, int iHeight)
        {
            capture.FrameWidth = iWidth;
            capture.FrameHeight = iHeight;
        }
        public bool Close()
        {
            try
            {
                IsCameraRunning = false;
                if (capture != null)
                    capture.Release();
            }
            catch (Exception ex)
            {
                IsCameraRunning = true;
                //MessageBox.Show("Disconnect Error", "Warnning");
            }
            return IsCameraRunning;
        }
        public int[] GetCentre()
        {
            int[] iPos = new int[5];
            try
            {
                bool bRead, bRead1 = false;
                if (IsCameraRunning)
                {
                    if(capture.Brightness < 0)
                    {
                        EventDisconnect(new int[] { iCameraNo });
                        //return iPos;
                        Thread.Sleep(5000);
                    }
                    lock (cameraLock)
                    {
                        bRead = capture.Read(frame1);
                        Thread.Sleep(iDelay);
                        bRead1 = capture.Read(frame);
                        if (!bRead1)
                        {
                            if (!bRead)
                            {
                                EventDisconnect(new int[] { iCameraNo });
                                //return iPos;
                            }
                            //Write($"The Camera {iCameraNo} second Read Pic error");
                            frame = frame1.Clone();
                        }

                        iPos = GetCentre(frame.Clone());
                    }
                }
            }
            catch (Exception ex)
            {
                Write(ex.ToString());
            }
            return iPos;
        }
    void CaptureCameraCallback()
    {
        try
        {

            if (capture.IsOpened())
            {
                while (IsCameraRunning)
                {
                    try
                    {
                        if (capture.Read(frame1))
                        {
                            iDisconnects = 0;
                        }
                        else
                        {
                            if (iDisconnects++ >= iDisconnectsMax)
                            {
                                iDisconnects = 0;
                                EventDisconnect(new int[] { iCameraNo });
                            }
                        }
                        frame = frame1.Clone();

                    }
                    catch (Exception ex)
                    {
                        Write(ex.ToString());
                    }
                    Thread.Sleep(25);
                }
            }
        }
        catch (Exception ex)
        {
            Write(ex.ToString());
        }
    }

    public static void Write(string s)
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
    public void WritePic(Mat mat)
    {
        try
        {
            string path = System.IO.Directory.GetCurrentDirectory() + @"\log\data" + DateTime.Now.ToString("yyyyMMddHHmmss.fff") + ".txt";
            FileStream fs = new FileStream(path, FileMode.Append);
            StreamWriter sw = new StreamWriter(fs);
            byte[] bContent = mat.ToBytes();
            string s = mat.ToString();
            //开始写入
            sw.Write(DateTime.Now.ToString("HH:mm:ss\r\n"));
            sw.Write(s + "\r\n");
            string s1 = string.Join(",", bContent);
            sw.Write(s1 + "\r\n");
            //清空缓冲区
            sw.Flush();
            //关闭流
            sw.Close();
            fs.Close();
        }
        catch (Exception ex)
        {
            Write(ex.ToString());
        }
    }
    public void Reset()
    {
        bOffset = true;
        iOffsetX = 0;
        iOffsetY = 0;
    }
    public static List<double> GetPosFeatures1(List<int> dXpos, List<int> dYpos)
    {
        int iLen = dXpos.Count;
        List<double> Res = new List<double>();
        List<int> dXInpos = new List<int>();
        List<int> dYInpos = new List<int>();
        int interval = 0;
        try
        {
            for (int i = 1; i < iLen; i++)
            {
                if (dXpos[i] == 0 || dYpos[i] == 0)
                {
                    interval++;
                    continue;
                }
                if (dXpos[i - 1 - interval] != 0)
                    dXInpos.Add((dXpos[i] - dXpos[i - 1 - interval]) / (interval + 1));
                if (dYpos[i - 1 - interval] != 0)
                    dYInpos.Add((dYpos[i] - dYpos[i - 1 - interval]) / (interval + 1));
                interval = 0;
            }
            if (dXInpos.Count == 0)
            {
                return new List<double>() { 0, 0, 0, 0, 0, 0 };
            }
            Res.Add(dXInpos.Average());
            Res.Add(dYInpos.Average());
            Res.Add(dXInpos.Min());
            Res.Add(dXInpos.Max());
            Res.Add(dYInpos.Min());
            Res.Add(dYInpos.Max());
        }
        catch (Exception ex)
        {
            Write(ex.ToString());
        }
        return Res;
    }
    public static int[] GetPolarResult0(List<double> feature, List<int> liX, List<int> liY)
    {
        int iLen = liX.Count;
        int[] Res = new int[iLen];
        double iTempX = 0, iTempY = 0;
        List<int> dXInpos = new List<int>();
        List<int> dYInpos = new List<int>();
        int iStand = 0;
        double indexEstimate = 0;
        while (liX[iStand] == 0 && liY[iStand] == 0 && iStand < iLen)
        {
            iStand++;
        }
        if (iStand == iLen) return Res;
        for (int i = 0; i < iLen; i++)
        {
            if (liX[iStand] == 0 && liY[iStand] == 0) continue;
            iTempX = liX[i] - liX[iStand];
            iTempY = liY[i] - liY[iStand];
            if ((iTempX >= feature[0] * (i - iStand) - iOffSetLimitNormal) && (iTempX <= feature[0] * (i - iStand) + iOffSetLimitNormal)
                && (iTempY >= feature[1] * (i - iStand) - iOffSetLimitNormal) && (iTempY <= feature[1] * (i - iStand) + iOffSetLimitNormal))
                Res[i] = i + 1;
            else
            {
                indexEstimate = 2 * iStand + iTempX / feature[0] + iTempY / feature[1];
                Res[i] = (int)indexEstimate;
            }
        }

        return Res;
    }
    public static List<double> GetPosFeatures(List<int> dXpos, List<int> dYpos)
    {
        int iLen = dXpos.Count;
        List<double> Res = new List<double>();
        List<int> dXInpos = new List<int>();
        List<int> dYInpos = new List<int>();

        int interval = 0;
        try
        {
            for (int i = 1; i < iLen; i++)
            {
                if (dXpos[i] == 0 || dYpos[i] == 0)
                {
                    interval++;
                    continue;
                }
                if (dXpos[i - 1 - interval] != 0)
                    dXInpos.Add((dXpos[i] - dXpos[i - 1 - interval]) / (interval + 1));
                if (dYpos[i - 1 - interval] != 0)
                    dYInpos.Add((dYpos[i] - dYpos[i - 1 - interval]) / (interval + 1));
                interval = 0;
            }
            if (dXInpos.Count == 0)
            {
                return new List<double>() { 0, 0, 0, 0, 0, 0 };
            }
            Res.Add(dXInpos.Average());
            Res.Add(dYInpos.Average());
            Res.Add(dXInpos.Min());
            Res.Add(dXInpos.Max());
            Res.Add(dYInpos.Min());
            Res.Add(dYInpos.Max());
        }
        catch (Exception ex)
        {
            Write(ex.ToString());
        }
        return Res;
    }
    public static int[] GetPolarResult(List<double> feature, List<int> liX, List<int> liY)
    {
        int iLen = liX.Count;
        int[] Res = new int[iLen];
        double iTemp = 0;
        List<int> dXInpos = new List<int>();
        List<int> dYInpos = new List<int>();
        int iStand = 0;

        try
        {
            List<double> liResTemp = GetPosFeatures(liX, liY);
            int iIndex = Math.Abs(liResTemp[0]) > Math.Abs(liResTemp[1]) ? 0 : 1;
            List<int> liTemp = new List<int>(iIndex == 0 ? liX : liY);
            List<int> liSort = new List<int>(liTemp);
            liSort.Sort();
            while (iStand < iLen && liSort[iStand] == 0)
            {
                iStand++;
            }
            bool bReverse = liResTemp[iIndex] < 0;
            if (bReverse)
                liSort.Reverse();

            if (iStand == iLen) return Res;
            int Zeros = 0;
            for (int i = 0; i < iLen; i++)
            {

                //iTemp = liSort[i] - liSort[iStand];

                //if ((iTemp >= feature[iIndex] * (i - iStand) - iOffSetLimitNormal) && (iTemp <= feature[iIndex] * (i - iStand) + iOffSetLimitNormal))
                //Res[i] = liTemp.IndexOf(liSort[i]) + 1 + iStand;
                //if (liSort[i] == 0)
                //    Res[i] = 0;
                //else
                //{
                //    indexEstimate = iStand + iTemp / feature[iIndex];
                //    Res[i] = ((int)indexEstimate)+1;
                //}
                if (liTemp[i] == 0)
                {
                    Zeros++;
                    Res[i] = -1;
                }
                else
                {
                    int iIn = liSort.IndexOf(liTemp[i]);
                    //Res[i] = iIn + 1 - iStand + Zeros;
                    Res[i] = iIn + 1 + Zeros;
                    if (!bReverse)
                        //Res[i] += iStand;
                        Res[i] -= iStand;
                    if (iIn > 0 && (Math.Abs(liSort[iIn] - liSort[iIn - 1]) < Math.Abs(liResTemp[iIndex] * 0.2)))
                        Res[i] = Res[i] - 1;
                }

            }

            //Res.Reverse();
        }
        catch (Exception ex)
        {
            Write(ex.ToString());
        }
        return Res;
    }
    public static int[] GetPolarResult(List<int> liX, List<int> liY)
    {
        int iLen = liX.Count;
        int[] Res = new int[iLen];
        double iTemp = 0;
        List<int> dXInpos = new List<int>();
        List<int> dYInpos = new List<int>();
        int iStand = 0;


        List<double> liResTemp = GetPosFeatures(liX, liY);
        int iIndex = Math.Abs(liResTemp[0]) > Math.Abs(liResTemp[1]) ? 0 : 1;
        List<int> liTemp = new List<int>(iIndex == 0 ? liX : liY);
        List<int> liSort = new List<int>(liTemp);
        liSort.Sort();
        if (liResTemp[iIndex] < 0)
            liSort.Reverse();
        while (iStand < iLen && liSort[iStand] == 0)
        {
            iStand++;
        }
        if (iStand == iLen) return Res;
        int Zeros = 0;
        for (int i = 0; i < iLen; i++)
        {


            if (liTemp[i] == 0)
            {
                Zeros++;
                Res[i] = 0;
            }
            else
            {
                int iIn = liSort.IndexOf(liTemp[i]);
                Res[i] = iIn + 1 - iStand + Zeros;
                if (iIn > 0 && (liSort[iIn] - liSort[iIn - 1] < liResTemp[iIndex] * 0.2))
                    Res[i] = Res[i] - 1;
            }
        }
        return Res;
    }
    public static int[] GetChannelsPolar(List<int> liX, List<int> liY, int[] dXpos, int[] dYpos, int[] iChannnel)
    {
        int[] iRes = new int[liX.Count];
        //if (!IsCameraRunning) return iRes;

        int iMax = 9000000;
        int TestChannel = 0;

        int iTempX = 0, iTempY = 0;
        for (int j = 0; j < liX.Count; j++)
        {
            int[] iSquare = new int[dXpos.Count()];
            for (int i = 0; i < dXpos.Count(); i++)
            {
                if (liX[j] != 0)
                {
                    iTempX = liX[j] - dXpos[i];
                    iTempY = liY[j] - dYpos[i];
                    iSquare[i] = iTempX * iTempX + iTempY * iTempY;
                }
                else
                    iSquare[i] = iMax;
            }
            TestChannel = Array.IndexOf(iSquare, iSquare.Min());
            if (iSquare[TestChannel] != iMax)
            {
                iTempX = Array.IndexOf(iChannnel, TestChannel);
                if (iTempX >= 0 && Math.Abs(liX[j] - dXpos[TestChannel]) <= iOffSetLimitNormal && Math.Abs(liY[j] - dYpos[TestChannel]) <= iOffSetLimitNormal)
                    iRes[j] = iChannnel[iTempX];
                else
                    iRes[j] = -1;
            }
        }


        return iRes;
    }
    //获取背光补偿参数
    public double GetCAP_PROP_BACKLIGHT()
    {
        double iRes = -1;
        try
        {
            // 读取 CAP_PROP_BACKLIGHT = 32
            //iRes = capture.Get(32); // 32 是 CAP_PROP_BACKLIGHT
            iRes = capture.Get(VideoCaptureProperties.BackLight);
        }
        catch (Exception ex)
        {
            Write(ex.ToString());
        }
        return iRes;
    }
}
}
