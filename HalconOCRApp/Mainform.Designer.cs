namespace HalconOCRApp
{
    partial class Form1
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
            zhaoxiGroupBox1 = new Zhaoxi.Halcon.ZhaoxiGroupBox();
            hSmartWindowControl1 = new HalconDotNet.HSmartWindowControl();
            zhaoxiGroupBox2 = new Zhaoxi.Halcon.ZhaoxiGroupBox();
            button3 = new Button();
            button2 = new Button();
            button8 = new Button();
            button7 = new Button();
            button6 = new Button();
            button5 = new Button();
            button9 = new Button();
            button4 = new Button();
            button1 = new Button();
            zhaoxiGroupBox3 = new Zhaoxi.Halcon.ZhaoxiGroupBox();
            textBox1 = new TextBox();
            label1 = new Label();
            zhaoxiGroupBox1.SuspendLayout();
            zhaoxiGroupBox2.SuspendLayout();
            zhaoxiGroupBox3.SuspendLayout();
            SuspendLayout();
            // 
            // zhaoxiGroupBox1
            // 
            zhaoxiGroupBox1.BackgroundColor = Color.FromArgb(0, 108, 190);
            zhaoxiGroupBox1.Controls.Add(hSmartWindowControl1);
            zhaoxiGroupBox1.CustomTitle = "可视化视图";
            zhaoxiGroupBox1.Location = new Point(1, 2);
            zhaoxiGroupBox1.Name = "zhaoxiGroupBox1";
            zhaoxiGroupBox1.Size = new Size(726, 614);
            zhaoxiGroupBox1.TabIndex = 0;
            zhaoxiGroupBox1.TabStop = false;
            zhaoxiGroupBox1.TitleAlignment = ContentAlignment.TopLeft;
            zhaoxiGroupBox1.Enter += zhaoxiGroupBox1_Enter;
            // 
            // hSmartWindowControl1
            // 
            hSmartWindowControl1.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            hSmartWindowControl1.AutoValidate = AutoValidate.EnableAllowFocusChange;
            hSmartWindowControl1.Dock = DockStyle.Bottom;
            hSmartWindowControl1.HDoubleClickToFitContent = true;
            hSmartWindowControl1.HDrawingObjectsModifier = HalconDotNet.HSmartWindowControl.DrawingObjectsModifier.None;
            hSmartWindowControl1.HImagePart = new Rectangle(-129, -28, 898, 536);
            hSmartWindowControl1.HKeepAspectRatio = true;
            hSmartWindowControl1.HMoveContent = true;
            hSmartWindowControl1.HZoomContent = HalconDotNet.HSmartWindowControl.ZoomContent.WheelForwardZoomsIn;
            hSmartWindowControl1.Location = new Point(3, 38);
            hSmartWindowControl1.Margin = new Padding(0);
            hSmartWindowControl1.Name = "hSmartWindowControl1";
            hSmartWindowControl1.Size = new Size(720, 573);
            hSmartWindowControl1.TabIndex = 0;
            hSmartWindowControl1.WindowSize = new Size(720, 573);
            // 
            // zhaoxiGroupBox2
            // 
            zhaoxiGroupBox2.BackgroundColor = Color.FromArgb(0, 108, 190);
            zhaoxiGroupBox2.Controls.Add(button3);
            zhaoxiGroupBox2.Controls.Add(button2);
            zhaoxiGroupBox2.Controls.Add(button8);
            zhaoxiGroupBox2.Controls.Add(button7);
            zhaoxiGroupBox2.Controls.Add(button6);
            zhaoxiGroupBox2.Controls.Add(button5);
            zhaoxiGroupBox2.Controls.Add(button9);
            zhaoxiGroupBox2.Controls.Add(button4);
            zhaoxiGroupBox2.Controls.Add(button1);
            zhaoxiGroupBox2.CustomTitle = "操作功能区";
            zhaoxiGroupBox2.Location = new Point(733, 2);
            zhaoxiGroupBox2.Name = "zhaoxiGroupBox2";
            zhaoxiGroupBox2.Size = new Size(393, 614);
            zhaoxiGroupBox2.TabIndex = 1;
            zhaoxiGroupBox2.TabStop = false;
            zhaoxiGroupBox2.TitleAlignment = ContentAlignment.TopLeft;
            // 
            // button3
            // 
            button3.BackColor = SystemColors.Highlight;
            button3.ForeColor = Color.White;
            button3.Location = new Point(219, 124);
            button3.Name = "button3";
            button3.Size = new Size(137, 55);
            button3.TabIndex = 0;
            button3.Text = "停止采集";
            button3.UseVisualStyleBackColor = false;
            button3.Click += button3_Click;
            // 
            // button2
            // 
            button2.BackColor = SystemColors.Highlight;
            button2.ForeColor = Color.White;
            button2.Location = new Point(44, 124);
            button2.Name = "button2";
            button2.Size = new Size(137, 55);
            button2.TabIndex = 0;
            button2.Text = "连续采集";
            button2.UseVisualStyleBackColor = false;
            button2.Click += button2_Click;
            // 
            // button8
            // 
            button8.BackColor = SystemColors.Highlight;
            button8.ForeColor = Color.White;
            button8.Location = new Point(44, 553);
            button8.Name = "button8";
            button8.Size = new Size(312, 55);
            button8.TabIndex = 0;
            button8.Text = "关闭相机";
            button8.UseVisualStyleBackColor = false;
            button8.Click += button8_Click;
            // 
            // button7
            // 
            button7.BackColor = SystemColors.Highlight;
            button7.ForeColor = Color.White;
            button7.Location = new Point(44, 483);
            button7.Name = "button7";
            button7.Size = new Size(312, 55);
            button7.TabIndex = 0;
            button7.Text = "识别并显示结果";
            button7.UseVisualStyleBackColor = false;
            button7.Click += button7_Click;
            // 
            // button6
            // 
            button6.BackColor = SystemColors.Highlight;
            button6.ForeColor = Color.White;
            button6.Location = new Point(44, 413);
            button6.Name = "button6";
            button6.Size = new Size(312, 55);
            button6.TabIndex = 0;
            button6.Text = "处理识别区域";
            button6.UseVisualStyleBackColor = false;
            button6.Click += button6_Click_1;
            // 
            // button5
            // 
            button5.BackColor = SystemColors.Highlight;
            button5.ForeColor = Color.White;
            button5.Location = new Point(44, 338);
            button5.Name = "button5";
            button5.Size = new Size(312, 55);
            button5.TabIndex = 0;
            button5.Text = "绘制ROI识别区";
            button5.UseVisualStyleBackColor = false;
            button5.Click += button5_Click;
            // 
            // button9
            // 
            button9.BackColor = SystemColors.Highlight;
            button9.ForeColor = Color.White;
            button9.Location = new Point(44, 268);
            button9.Name = "button9";
            button9.Size = new Size(312, 55);
            button9.TabIndex = 0;
            button9.Text = "加载本地采集的图像";
            button9.UseVisualStyleBackColor = false;
            button9.Click += button9_Click;
            // 
            // button4
            // 
            button4.BackColor = SystemColors.Highlight;
            button4.ForeColor = Color.White;
            button4.Location = new Point(44, 196);
            button4.Name = "button4";
            button4.Size = new Size(312, 55);
            button4.TabIndex = 0;
            button4.Text = "抓图拍照";
            button4.UseVisualStyleBackColor = false;
            button4.Click += button4_Click;
            // 
            // button1
            // 
            button1.BackColor = SystemColors.Highlight;
            button1.ForeColor = Color.White;
            button1.Location = new Point(44, 52);
            button1.Name = "button1";
            button1.Size = new Size(312, 55);
            button1.TabIndex = 0;
            button1.Text = "连接相机";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // zhaoxiGroupBox3
            // 
            zhaoxiGroupBox3.BackgroundColor = Color.FromArgb(0, 108, 190);
            zhaoxiGroupBox3.Controls.Add(textBox1);
            zhaoxiGroupBox3.Controls.Add(label1);
            zhaoxiGroupBox3.CustomTitle = "识别结果";
            zhaoxiGroupBox3.Location = new Point(4, 616);
            zhaoxiGroupBox3.Name = "zhaoxiGroupBox3";
            zhaoxiGroupBox3.Size = new Size(1123, 165);
            zhaoxiGroupBox3.TabIndex = 2;
            zhaoxiGroupBox3.TabStop = false;
            zhaoxiGroupBox3.TitleAlignment = ContentAlignment.TopLeft;
            // 
            // textBox1
            // 
            textBox1.Location = new Point(134, 54);
            textBox1.Multiline = true;
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(923, 98);
            textBox1.TabIndex = 1;
            // 
            // label1
            // 
            label1.BackColor = SystemColors.Control;
            label1.Font = new Font("Microsoft YaHei UI", 14F, FontStyle.Bold, GraphicsUnit.Point, 134);
            label1.Location = new Point(8, 53);
            label1.Name = "label1";
            label1.Size = new Size(110, 50);
            label1.TabIndex = 0;
            label1.Text = "结果:";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(11F, 24F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1128, 777);
            Controls.Add(zhaoxiGroupBox3);
            Controls.Add(zhaoxiGroupBox2);
            Controls.Add(zhaoxiGroupBox1);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Form1";
            zhaoxiGroupBox1.ResumeLayout(false);
            zhaoxiGroupBox2.ResumeLayout(false);
            zhaoxiGroupBox3.ResumeLayout(false);
            zhaoxiGroupBox3.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Zhaoxi.Halcon.ZhaoxiGroupBox zhaoxiGroupBox1;
        private Zhaoxi.Halcon.ZhaoxiGroupBox zhaoxiGroupBox2;
        private Button button3;
        private Button button2;
        private Button button8;
        private Button button7;
        private Button button6;
        private Button button5;
        private Button button4;
        private Button button1;
        private HalconDotNet.HSmartWindowControl hSmartWindowControl1;
        private Zhaoxi.Halcon.ZhaoxiGroupBox zhaoxiGroupBox3;
        private Label label1;
        private Button button9;
        private TextBox textBox1;
    }
}
