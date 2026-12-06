using HalconDotNet;
using System.Diagnostics;
using System.Threading.Tasks;

namespace HalconOCRApp
{
    public partial class Form1 : Form
    {
        private HTuple hv_AcqHandle;
        private CancellationTokenSource cts;
        private CancellationToken token;
        private HObject ho_Image;
        private HObject imagePart;
        private HObject grayImage;
        private HObject sortedRegions;

        //图像存储的根路径
        private readonly string IMG_ROOT = Environment.CurrentDirectory;
        public Form1()
        {
            InitializeComponent();
        }

        private void zhaoxiGroupBox1_Enter(object sender, EventArgs e)
        {

        }
        #region 连接相机
        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                //判断相机是否存在
                if (hv_AcqHandle != null)
                {
                    //关闭相机
                    HOperatorSet.CloseFramegrabber(hv_AcqHandle);
                    hv_AcqHandle.Dispose();
                    hv_AcqHandle = null;
                }
                //使用Halcon提供GigEVision2库来连接相机
                var cameraOptions = Environment.GetEnvironmentVariable("MATERIAL_OCR_GIGE_OPTIONS") ?? string.Empty;
                HOperatorSet.OpenFramegrabber("GigEVision2", 0, 0, 0, 0, 0, 0, "progressive",
        -1, "default", cameraOptions, "false", "default", "default", 0,
        -1, out hv_AcqHandle);
                //判断相机是否连接成功
                if (hv_AcqHandle != null)
                {
                    //相机连接成功
                    MessageBox.Show("相机连接成功", "提示", MessageBoxButtons.OK);
                }
                else
                {
                    //相机连接失败
                    MessageBox.Show("相机连接失败", "提示", MessageBoxButtons.OK);
                }

            }
            catch (Exception ex)
            {
                Trace.WriteLine($"连接相机异常:{ex.Message}");
            }

        }
        #endregion

        #region 连续采集
        private void button2_Click(object sender, EventArgs e)
        {
            if (hv_AcqHandle == null)
            {
                MessageBox.Show("相机连接失败", "提示", MessageBoxButtons.OK);
                return;
            }

            //判断相机是否处于连续采集的情况
            if (cts != null && !cts.IsCancellationRequested)
            {

                MessageBox.Show("相机处于连续采集状态，请勿操作", "提示", MessageBoxButtons.OK);
            }
            else
            {
                //实例化线程取消
                cts = new CancellationTokenSource();
                //获取对象提供的Token对象
                token = cts.Token;
            }

            //开启连续采集的线程
            Task.Run(async () =>
            {
                while (!token.IsCancellationRequested)
                {
                    Trace.WriteLine($"采集中...{token.IsCancellationRequested}");
                    try
                    {
                        //使用相机采集图像
                        HOperatorSet.GrabImage(out ho_Image, hv_AcqHandle);
                        hSmartWindowControl1.HalconWindow.DispObj(ho_Image);
                        hSmartWindowControl1.SetFullImagePart();
                    }
                    catch (Exception ex)
                    {

                        Trace.WriteLine($"连续采集异常...{ex.Message}");
                        break;
                    }
                    await Task.Delay(100);
                }
                Trace.WriteLine($"连续结束...{token.IsCancellationRequested}");
            }, token);
        }

        #endregion

        #region 停止连续采集
        private void button3_Click(object sender, EventArgs e)
        {
            if (cts != null)
            {
                //发送线程取消的标识
                cts.Cancel();
                cts.Dispose();
                cts = null;
            }
        }
        #endregion



        #region 关闭相机
        private async void button8_Click(object sender, EventArgs e)
        {
            try
            {
                if (cts != null)
                {
                    //发送线程取消的标识
                    cts.Cancel();
                    cts.Dispose();
                    cts = null;
                }
                await Task.Delay(500);
                //判断相机是否存在
                if (hv_AcqHandle != null)
                {
                    //关闭相机
                    HOperatorSet.CloseFramegrabber(hv_AcqHandle);
                    hv_AcqHandle.Dispose();
                    hv_AcqHandle = null;
                    MessageBox.Show($"关闭相机成功", "提示", MessageBoxButtons.OK);
                }
            }
            catch (Exception ex)
            {

                Trace.WriteLine($"关闭相机异常...{ex.Message}");
            }

        }
        #endregion

        #region 拍照抓图
        private async void button4_Click(object sender, EventArgs e)
        {


            if (hv_AcqHandle == null)
            {
                MessageBox.Show("相机连接失败", "提示", MessageBoxButtons.OK);
                return;
            }
            //停止采集

            if (cts != null)
            {
                //发送线程取消的标识
                cts.Cancel();
                cts.Dispose();
                cts = null;
            }
            //等待停止采集任务完成
            await Task.Delay(500);

            try
            {
                //使用相机采集图像
                HOperatorSet.GrabImage(out ho_Image, hv_AcqHandle);
                hSmartWindowControl1.HalconWindow.DispObj(ho_Image);
                hSmartWindowControl1.SetFullImagePart();
                //生成文件名称
                var fileName = Path.Combine(IMG_ROOT, $"{Guid.NewGuid().ToString("N")}.bmp");
                //把图像保存到指定目录
                HOperatorSet.WriteImage(ho_Image, "bmp", 0, fileName);
                MessageBox.Show($"采集成功，图像路径为:{fileName}", "提示", MessageBoxButtons.OK);
            }
            catch (Exception ex)
            {
                Trace.WriteLine($"拍照抓图异常...{ex.Message}");
            }
        }

        #endregion


        #region 加载本地采集的图像
        private void button9_Click(object sender, EventArgs e)
        {
            //创建文件资源对话框
            var dialog = new OpenFileDialog();
            dialog.InitialDirectory = IMG_ROOT;
            dialog.FileName = "图像类型 | *.png;*.jpg;*.bmp";
            if (dialog.ShowDialog() == DialogResult.OK)
            {
                //获取选择的资源路径
                var imUrl = dialog.FileName;
                //创建图像对象
                ho_Image = new HImage(imUrl);
                //显示加载图像
                hSmartWindowControl1.HalconWindow.DispObj(ho_Image);
                hSmartWindowControl1.SetFullImagePart();
            }
        }
        #endregion

        #region 绘制ROI区域
        private async void button5_Click(object sender, EventArgs e)
        {
            var wd = hSmartWindowControl1.HalconWindow;
            //设置窗口属性
            wd.SetColor("red");
            wd.SetDraw("margin");

            await Task.Run(() =>
            {
                //使用窗口绘制ROI
                wd.DrawRectangle1(out var r1, out var c1, out var r2, out var c2);
                //显示绘制ROI
                wd.DispRectangle1(r1, c1, r2, c2);
                HOperatorSet.GenRectangle1(out var rect1, r1, c1, r2, c2);
                HOperatorSet.ReduceDomain(ho_Image, rect1, out var imageReduced);
                HOperatorSet.CropDomain(imageReduced, out imagePart);
                wd.ClearWindow();
                wd.DispObj(imagePart);

            });
        }

        #endregion

        #region 处理识别区域
        private void ViewImage(HWindow wd, params HObject[] hObjects)
        {
            wd.ClearWindow();
            foreach (var obj in hObjects)
            {
                wd.DispObj(obj);
            }

            hSmartWindowControl1.SetFullImagePart();
            HOperatorSet.WaitSeconds(2);
        }
        private void button6_Click_1(object sender, EventArgs e)
        {
            // 获取HSmartWindowControl控件的HalconWindow对象
            var wd = hSmartWindowControl1.HalconWindow;
            // 设置窗口属性
            wd.SetColor("red");
            wd.SetDraw("fill");

            // 把图像转换为灰度图像
            HOperatorSet.Rgb1ToGray(imagePart, out grayImage);
            // 显示处理灰度图像
            ViewImage(wd, grayImage);

            // 使用中值滤波去噪
            HOperatorSet.MedianImage(grayImage, out var ho_ImageMedian, "square", 3, "mirrored");
            // 显示处理灰度图像
            ViewImage(wd, ho_ImageMedian);

            // 对区域进行二值化操作
            HOperatorSet.Threshold(ho_ImageMedian, out var thresholdRegion, 0, 120);
            ViewImage(wd, ho_ImageMedian, thresholdRegion);

            // 使用开运算【去毛刺】
            HOperatorSet.OpeningCircle(thresholdRegion, out var ho_RegionOpening, 1.5);
            ViewImage(wd, ho_ImageMedian, ho_RegionOpening);

            // 把选择区域断开
            HOperatorSet.Connection(ho_RegionOpening, out var connectedRegions);
            wd.SetColored(12);
            ViewImage(wd, ho_ImageMedian, connectedRegions);

            // 把确定字符区域进行从左到右顺序排序
            HOperatorSet.SortRegion(connectedRegions, out sortedRegions, "character", "true", "column");
            ViewImage(wd, ho_ImageMedian, sortedRegions);
        }

        #endregion

        #region 识别并显示结果
        private void button7_Click(object sender, EventArgs e)
        {
            // 读取字符库对象
            HOperatorSet.ReadOcrClassMlp("Industrial_0-9A-Z_NoRej.omc", out var hv_OCRHandle);
            // 使用字符库对象来做识别
            HOperatorSet.DoOcrMultiClassMlp(sortedRegions, imagePart, hv_OCRHandle, out var Class, out _);
            // 处理识别结果并显示到对应标签控件上面
            string result = string.Empty;
            for (int i = 0; i < Class.Length; i++)
            {
                result += Class[i].S + " ";
            }
            // 赋值给标签
            textBox1.Text = result;
            textBox1.ForeColor = Color.Teal;

            // 释放字符处理对象
            HOperatorSet.ClearOcrClassMlp(hv_OCRHandle);
            hv_OCRHandle.Dispose();
            hv_OCRHandle = null;
        }
        #endregion



    }
}

