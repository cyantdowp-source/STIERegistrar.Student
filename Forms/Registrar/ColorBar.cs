using System.ComponentModel;
using System.Drawing.Drawing2D;
using STIERegistrar.Helpers;

namespace STIERegistrar.Forms
{
    public class ColorBar : Control
    {
        private int _maximum = 100;
        private int _value;
        private Color _barColor = UiHelper.Blue;

        public ColorBar()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint
                   | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            Height = 8;
            TabStop = false;
        }

        [DefaultValue(100)]
        public int Maximum
        {
            get { return _maximum; }
            set { _maximum = Math.Max(1, value); Invalidate(); }
        }

        [DefaultValue(0)]
        public int Value
        {
            get { return _value; }
            set { _value = Math.Max(0, value); Invalidate(); }
        }

        public Color BarColor
        {
            get { return _barColor; }
            set { _barColor = value; Invalidate(); }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(BackColor);

            float height = Height - 1;
            float width = Width - 1;
            if (width <= 0 || height <= 0) return;

            using (var path = Rounded(0, 0, width, height))
            using (var brush = new SolidBrush(UiHelper.LightLine))
                g.FillPath(brush, path);

            if (_value <= 0) return;

            float fill = Math.Max(height, width * Math.Min(_value, _maximum) / _maximum);
            using (var path = Rounded(0, 0, fill, height))
            using (var brush = new SolidBrush(_barColor))
                g.FillPath(brush, path);
        }

        private static GraphicsPath Rounded(float x, float y, float w, float h)
        {
            float d = h;
            var path = new GraphicsPath();
            path.AddArc(x, y, d, d, 90, 180);
            path.AddArc(x + w - d, y, d, d, 270, 180);
            path.CloseFigure();
            return path;
        }
    }
}