using OpenCvSharp;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WpfDAQTest1.Models
{
    internal class Camera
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
        bool bInitial = false;
        public OpenCvSharp.Rect RLimitXY;
        public static Scalar sPen = new Scalar(0, 0, 255);
        int iWHLimit = 15;

        public int[] GetCentre(Mat Source, out Mat matOut, out string[] sXY)
        {
            int[] iXYCentre = new int[5];
            matOut = Source.Clone();
            sXY = new string[2] { "No.png", "NoRe.png" };
            if (Source == null || Source.Width == 0)
            {
                if (iDisconnects++ >= iDisconnectsMax)
                {
                    iDisconnects = 0;
                    EventDisconnect(new int[] { iCameraNo });
                }
                return iXYCentre;
            }
            try
            {
                Mat mat = new Mat();

                sXY[0] = DateTime.Now.ToString("_fff" + "_" + iCameraNo.ToString()) + ".png";//sXY[0] = DateTime.Now.ToString("yyyyMMddHHmmssfff" + "_" + iCameraNo.ToString()) + ".png";
                sXY[1] = DateTime.Now.ToString("_fff" + "_" + iCameraNo.ToString()) + "NoRe.png";
                Cv2.CvtColor(Source, mat, ColorConversionCodes.RGB2GRAY);
                if (RLimitXY.Width > mat.Width)
                {
                    RLimitXY.Width = mat.Width;
                }
                if (RLimitXY.Height > mat.Height)
                {
                    RLimitXY.Height = mat.Height;
                }
                Mat mBlack = Mat.Zeros(mat.Size(), mat.Type());
                using (Mat matSource = new Mat(mat, RLimitXY))
                using (Mat desSource = new Mat(mBlack, RLimitXY))
                {
                    matSource.CopyTo(desSource);
                }
                //Mat element = Cv2.GetStructuringElement(MorphShapes.Ellipse, new OpenCvSharp.Size(3, 3));
                Mat element = Cv2.GetStructuringElement(MorphShapes.Rect, new OpenCvSharp.Size(5, 5));
                double thresh = threshMin, maxValue = 255;
                Mat threshImg = mBlack.Threshold(thresh, maxValue, ThresholdTypes.Binary);
                Mat DilateImg = threshImg.Dilate(element);

                Mat ErodeImg = DilateImg.Erode(element);

                OpenCvSharp.Point[][] counters;
                HierarchyIndex[] hierarchyIndices;
                Cv2.FindContours(DilateImg, out counters, out hierarchyIndices, RetrievalModes.External, ContourApproximationModes.ApproxNone);
                //Cv2.FindContours(DilateImg, out counters, out hierarchyIndices, RetrievalModes.External, ContourApproximationModes.ApproxSimple);
                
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
                
                {
                    Cv2.Rectangle(ErodeImg, RLimitXY, Scalar.White, 1);
                    int iRadius = (iXYCentre[2] > iWHLimit && iXYCentre[3] > iWHLimit) ? 3 : 20;
                    int iThink = iRadius == 3 ? 2 : 1;
                    Scalar sca = iRadius == 3 ? Scalar.Black : Scalar.White;
                    Cv2.Circle(ErodeImg, (int)El.Center.X, (int)El.Center.Y, iRadius, sca, iThink, LineTypes.Link8, 0);

                    
                    sXY[1] = DateTime.Now.ToString("fff" + "_" + iCameraNo.ToString()) + $"X_{iXYCentre[0]}_Y_{iXYCentre[1]}_W_{iXYCentre[2]}_H_{iXYCentre[3]}" + ".png";
                    matOut = ErodeImg;
                }

            }
            catch (Exception ex)
            {
                //MessageBox.Show(ex.ToString());
                Write(ex.ToString());
            }
            return iXYCentre;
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
                capture = new VideoCapture(iCameras, VideoCaptureAPIs.DSHOW);
                if (!capture.IsOpened())//if (!capture.Open(iCameras))
                {
                    Write("No camera " + iCameras.ToString());
                    return false;
                }
                frame = new Mat();
                frame1 = new Mat();
                IsCameraRunning = true;
                //CaptureCamera();
                //if (!bInitial)
                //{
                //    capture.FrameWidth = 1280;
                //    capture.FrameHeight = 960;
                //    bInitial = true;
                //}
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
        public int[] GetCentre(out Mat fra, out Mat fraCentre, out string[] sXY)
        {
            int[] iPos = new int[5];
            sXY = new string[2];
            fra = null;
            fraCentre = null;
            try
            {
                bool bRead, bRead1 = false;
                if (IsCameraRunning)
                {
                    lock (cameraLock)
                    {
                        if (capture.Brightness < 0)
                        {
                            EventDisconnect(new int[] { iCameraNo });
                            //return iPos;
                            Thread.Sleep(5000);
                        }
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
                    }
                    fra = frame.Clone();
                    iPos = GetCentre(frame.Clone(), out fraCentre, out sXY);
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
                            Cv2.Rectangle(frame, RLimitXY, sPen, 2);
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
        public bool SetExposure(int iExposure)
        {
            try
            {
                return capture.Set(VideoCaptureProperties.Exposure, iExposure);
            }
            catch (Exception ex)
            {
                Write(ex.ToString());
                return false;
            }
        }
    }
}
