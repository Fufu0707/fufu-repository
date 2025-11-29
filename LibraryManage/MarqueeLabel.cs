using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.Windows.Forms;

namespace TextScrollerControl
{
    public partial class TextScroller : UserControl
    {
        // 属性
        [Category("Appearance")]
        [Description("滚动文本内容")]
        public List<string> Texts { get; set; } = new List<string>();

        [Category("Appearance")]
        [Description("文本字体")]
        public Font TextFont { get; set; } = new Font("Microsoft YaHei UI", 10);

        [Category("Appearance")]
        [Description("文本颜色")]
        public Color TextColor { get; set; } = Color.Black;

        [Category("Appearance")]
        [Description("背景颜色")]
        public Color BackColor1 { get; set; } = Color.Transparent;

        [Category("Appearance")]
        [Description("渐变背景结束颜色")]
        public Color BackColor2 { get; set; } = Color.LightSteelBlue;

        [Category("Behavior")]
        [Description("滚动速度 (像素/帧)")]
        public int ScrollSpeed { get; set; } = 1;

        [Category("Behavior")]
        [Description("文本切换间隔 (毫秒)")]
        public int TextInterval { get; set; } = 5000;

        [Category("Behavior")]
        [Description("滚动方向")]
        public ScrollDirection Direction { get; set; } = ScrollDirection.Left;

        [Category("Behavior")]
        [Description("是否显示滚动条")]
        public bool ShowProgressBar { get; set; } = true;

        // 内部变量
        private int currentIndex = 0;
        private int offset = 0;
        private int progress = 0;
        private Timer scrollTimer = new Timer();
        private Timer textTimer = new Timer();
        private bool isHovered = false;
        private SizeF lastTextSize = SizeF.Empty;

        public enum ScrollDirection
        {
            Left,
            Right,
            Up,
            Down
        }

        public TextScroller()
        {
            InitializeComponent();
            SetStyle(ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.UserPaint |
                     ControlStyles.ResizeRedraw, true);

            // 设置最小尺寸防止0宽高
            this.MinimumSize = new Size(50, 20);
            this.Size = new Size(300, 30);

            // 初始化文本
            Texts.Add("如果您没有注册借阅证，请点击此处，注册借阅证哦");
            Texts.Add("有了借阅证才可以借书哦");
            Texts.Add("借阅证免费办理ദ്ദി(˵•`ᴗ ✘˵)✧");
            Texts.Add("欢迎使用东油图书馆借阅系统，祝您阅读愉快！");

            // 设置定时器
            scrollTimer.Interval = 30;
            scrollTimer.Tick += ScrollTimer_Tick;

            textTimer.Interval = TextInterval;
            textTimer.Tick += TextTimer_Tick;

            // 事件
            this.MouseEnter += (s, e) => { isHovered = true; Invalidate(); };
            this.MouseLeave += (s, e) => { isHovered = false; Invalidate(); };
            this.Click += (s, e) => PauseOrResume();
            this.Resize += (s, e) => Invalidate();

            // 确保控件有有效尺寸后才启动定时器
            this.HandleCreated += (s, e) =>
            {
                if (this.Width > 0 && this.Height > 0)
                {
                    scrollTimer.Start();
                    textTimer.Start();
                }
            };
        }

        private void ScrollTimer_Tick(object sender, EventArgs e)
        {
            // 只有控件可见时才更新
            if (this.Visible && this.Width > 0 && this.Height > 0)
            {
                offset += ScrollSpeed;
                progress = (progress + 1) % 100;
                Invalidate();
            }
        }

        private void TextTimer_Tick(object sender, EventArgs e)
        {
            // 只有控件可见时才更新
            if (this.Visible && this.Width > 0 && this.Height > 0 && Texts.Count > 0)
            {
                currentIndex = (currentIndex + 1) % Texts.Count;
                offset = 0;
                progress = 0;
                Invalidate();
            }
        }

        public void PauseOrResume()
        {
            if (this.Width <= 0 || this.Height <= 0) return;

            if (scrollTimer.Enabled)
            {
                scrollTimer.Stop();
                textTimer.Stop();
            }
            else
            {
                scrollTimer.Start();
                textTimer.Start();
            }
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            // 如果控件不可见或尺寸无效，直接返回
            if (!this.Visible || this.Width <= 0 || this.Height <= 0)
                return;

            base.OnPaint(e);
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            e.Graphics.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;

            // 绘制背景
            using (var brush = new LinearGradientBrush(ClientRectangle,
                   BackColor1, BackColor2, LinearGradientMode.Vertical))
            {
                e.Graphics.FillRectangle(brush, ClientRectangle);
            }

            // 绘制边框
            using (var pen = new Pen(isHovered ? Color.DodgerBlue : Color.SteelBlue, 1))
            {
                e.Graphics.DrawRectangle(pen, 0, 0, Width - 1, Height - 1);
            }

            if (Texts == null || Texts.Count == 0) return;

            string text = Texts[currentIndex];
            if (string.IsNullOrEmpty(text)) return;

            // 测量文本尺寸
            SizeF textSize = e.Graphics.MeasureString(text, TextFont);
            lastTextSize = textSize;

            // 如果文本宽度为0，则不绘制
            if (textSize.Width <= 0 || textSize.Height <= 0)
                return;

            // 计算位置
            PointF textLocation = PointF.Empty;
            RectangleF textRect = RectangleF.Empty;

            switch (Direction)
            {
                case ScrollDirection.Left:
                    textRect = new RectangleF(-offset, (Height - textSize.Height) / 2,
                                              textSize.Width * 2, textSize.Height);
                    break;
                case ScrollDirection.Right:
                    textRect = new RectangleF(Width + offset - textSize.Width, (Height - textSize.Height) / 2,
                                              textSize.Width * 2, textSize.Height);
                    break;
                case ScrollDirection.Up:
                    textRect = new RectangleF((Width - textSize.Width) / 2, -offset,
                                              textSize.Width, textSize.Height * 2);
                    break;
                case ScrollDirection.Down:
                    textRect = new RectangleF((Width - textSize.Width) / 2, Height + offset - textSize.Height,
                                              textSize.Width, textSize.Height * 2);
                    break;
            }

            // 绘制文本
            using (var textBrush = new SolidBrush(TextColor))
            {
                // 绘制主文本
                e.Graphics.DrawString(text, TextFont, textBrush, textRect);

                // 绘制副本实现循环滚动
                switch (Direction)
                {
                    case ScrollDirection.Left:
                        e.Graphics.DrawString(text, TextFont, textBrush,
                            textRect.X + textSize.Width, textRect.Y);
                        break;
                    case ScrollDirection.Right:
                        e.Graphics.DrawString(text, TextFont, textBrush,
                            textRect.X - textSize.Width, textRect.Y);
                        break;
                    case ScrollDirection.Up:
                        e.Graphics.DrawString(text, TextFont, textBrush,
                            textRect.X, textRect.Y + textSize.Height);
                        break;
                    case ScrollDirection.Down:
                        e.Graphics.DrawString(text, TextFont, textBrush,
                            textRect.X, textRect.Y - textSize.Height);
                        break;
                }
            }

            // 绘制进度条
            if (ShowProgressBar && Height > 10 && Width > 50)
            {
                int barHeight = Math.Max(2, Height / 15); // 动态高度
                int barWidth = Math.Min(Width - 20, (int)(Width * 0.7));
                int barX = (Width - barWidth) / 2;
                int barY = Height - barHeight - 2;

                // 背景条
                e.Graphics.FillRectangle(Brushes.LightGray, barX, barY, barWidth, barHeight);

                // 进度条
                int progressWidth = (int)(barWidth * progress / 100.0);
                if (progressWidth > 0)
                {
                    using (var progressBrush = new LinearGradientBrush(
                        new Rectangle(barX, barY, progressWidth, barHeight),
                        Color.DodgerBlue, Color.RoyalBlue, LinearGradientMode.Horizontal))
                    {
                        e.Graphics.FillRectangle(progressBrush, barX, barY, progressWidth, barHeight);
                    }
                }
            }

            // 绘制暂停/播放图标
            if (isHovered && Width > 30 && Height > 20)
            {
                int iconSize = Math.Min(16, Height - 4);
                int iconX = Width - iconSize - 5;
                int iconY = (Height - iconSize) / 2;

                if (scrollTimer.Enabled)
                {
                    // 暂停图标 (两个竖条)
                    int barWidth = Math.Max(2, iconSize / 8);
                    e.Graphics.FillRectangle(Brushes.Black, iconX, iconY, barWidth, iconSize);
                    e.Graphics.FillRectangle(Brushes.Black, iconX + iconSize / 2, iconY, barWidth, iconSize);
                }
                else
                {
                    // 播放图标 (三角形)
                    Point[] playIcon = {
                        new Point(iconX, iconY),
                        new Point(iconX, iconY + iconSize),
                        new Point(iconX + iconSize, iconY + iconSize / 2)
                    };
                    e.Graphics.FillPolygon(Brushes.Black, playIcon);
                }
            }
        }

    }
}