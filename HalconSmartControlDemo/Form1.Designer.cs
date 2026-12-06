namespace HalconSmartControlDemo
{
    partial class HalconSmartConAtrol
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            hsmartControl = new HalconDotNet.HSmartWindowControl();
            button1 = new Button();
            openFileDialog1 = new OpenFileDialog();
            button2 = new Button();
            button3 = new Button();
            button4 = new Button();
            SuspendLayout();
            // 
            // hsmartControl
            // 
            hsmartControl.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            hsmartControl.AutoValidate = AutoValidate.EnableAllowFocusChange;
            hsmartControl.HDoubleClickToFitContent = true;
            hsmartControl.HDrawingObjectsModifier = HalconDotNet.HSmartWindowControl.DrawingObjectsModifier.None;
            hsmartControl.HImagePart = new Rectangle(-68, 1, 776, 477);
            hsmartControl.HKeepAspectRatio = true;
            hsmartControl.HMoveContent = true;
            hsmartControl.HZoomContent = HalconDotNet.HSmartWindowControl.ZoomContent.WheelForwardZoomsIn;
            hsmartControl.Location = new Point(30, 28);
            hsmartControl.Margin = new Padding(0);
            hsmartControl.Name = "hsmartControl";
            hsmartControl.Size = new Size(624, 585);
            hsmartControl.TabIndex = 0;
            hsmartControl.WindowSize = new Size(624, 585);
            // 
            // button1
            // 
            button1.Location = new Point(697, 49);
            button1.Name = "button1";
            button1.Size = new Size(214, 66);
            button1.TabIndex = 1;
            button1.Text = "加载图像";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // openFileDialog1
            // 
            openFileDialog1.FileName = "openFileDialog1";
            // 
            // button2
            // 
            button2.Location = new Point(697, 152);
            button2.Name = "button2";
            button2.Size = new Size(214, 68);
            button2.TabIndex = 2;
            button2.Text = "禁止移动";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // button3
            // 
            button3.Location = new Point(697, 249);
            button3.Name = "button3";
            button3.Size = new Size(214, 68);
            button3.TabIndex = 2;
            button3.Text = "绘制非阻塞制ROI";
            button3.UseVisualStyleBackColor = true;
            button3.Click += button3_Click;
            // 
            // button4
            // 
            button4.Location = new Point(697, 339);
            button4.Name = "button4";
            button4.Size = new Size(214, 68);
            button4.TabIndex = 2;
            button4.Text = "绘制阻塞制ROI";
            button4.UseVisualStyleBackColor = true;
            button4.Click += button4_Click;
            // 
            // HalconSmartConAtrol
            // 
            AutoScaleDimensions = new SizeF(11F, 24F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(961, 664);
            Controls.Add(button4);
            Controls.Add(button3);
            Controls.Add(button2);
            Controls.Add(button1);
            Controls.Add(hsmartControl);
            Name = "HalconSmartConAtrol";
            Text = "Form1";
            ResumeLayout(false);
        }

        #endregion

        private HalconDotNet.HSmartWindowControl hsmartControl;
        private Button button1;
        private OpenFileDialog openFileDialog1;
        private Button button2;
        private Button button3;
        private Button button4;
    }
}
