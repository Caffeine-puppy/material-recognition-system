using HalconDotNet;

namespace HalconSmartControlDemo
{
    public partial class HalconSmartConAtrol : Form
    {
        private HImage ho_Image;
        //创建ROI的绘制对象
        HDrawingObject drawingObject = new HDrawingObject();
        public HalconSmartConAtrol()
        {
            InitializeComponent();
            //绑定hsmart控件的鼠标滚轮事件
            hsmartControl.MouseWheel += HSmartWindowControl1_MouseWheel;

        }
        //开启hsmartcontrol控件的缩放功能
        private void HSmartWindowControl1_MouseWheel(object sender, MouseEventArgs e)
        {
            hsmartControl.HSmartWindowControl_MouseWheel(sender, e);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            //设置对话框打开支持的文件类型
            openFileDialog1.Filter = "图像类型 | *.png;*.jpg;*.bmp";
            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                //获取用户选择路径
                var imgUrl = openFileDialog1.FileName;
                //创建Halcon图像对象
                ho_Image = new HImage(imgUrl);
                //把图像显示到窗口上
                hsmartControl.HalconWindow.DispObj(ho_Image);
                //把显示的图像等比例缩放全图显示到窗口
                hsmartControl.SetFullImagePart();
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            //获取控件对象
            var control = sender as Control;
            //获取控件的名称
            var txt = control.Text;
            switch (txt)
            {
                case "禁止移动":
                    hsmartControl.HMoveContent = false;
                    control.Text = "允许移动";
                    break;
                case "允许移动":
                    hsmartControl.HMoveContent = true;
                    control.Text = "禁止移动";
                    break;
            }
        }
        //绘制非阻塞制ROI
        private void button3_Click(object sender, EventArgs e)
        {
            //绘制矩形ROI
            drawingObject.CreateDrawingObjectRectangle1(100, 100, 200, 300);
            //设置ROI对象显示的颜色
            drawingObject.SetDrawingObjectParams("color", "red");
            //把绘制ROI对象安装到控件的窗口对象上面
            hsmartControl.HalconWindow.AttachDrawingObjectToWindow(drawingObject);


        }
       
        private void button4_Click(object sender, EventArgs e)
        {
            var hw = hsmartControl.HalconWindow;
            hw.SetColor("red");
            hw.SetDraw("margin");
            Task.Run(() =>
            {
                //绘制阻塞制ROI
                HOperatorSet.DrawRectangle1(hsmartControl.HalconWindow, out var r1, out var c1, out var r2, out var c2);
                //显示绘制的ROI
                HOperatorSet.DispRectangle1(hsmartControl.HalconWindow, r1, c1, r2, c2);
            });
            
        }
    }
}
