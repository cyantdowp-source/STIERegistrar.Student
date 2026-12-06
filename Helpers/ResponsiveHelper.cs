using STIERegistrar.Forms;
using System.Drawing.Imaging;

namespace STIERegistrar.Helpers
{

    public static class ResponsiveHelper
    {
        private enum Mode { Left, Right, Stretch }

        private class Item
        {
            public Control Control;
            public Mode Mode;
            public float LeftFraction;    // for Stretch: Left / design width
            public float WidthFraction;   // for Stretch: Width / design width
            public int RightMargin;       // for Right: gap to the right edge (design pixels)
            public bool StretchHeight;
            public int DesignHeight;
            public int BottomMargin;      // design pixels
        }

        public static void Apply(UserControl page)
        {

            int designWidth = page.Width;
            int designHeight = page.Height;

            var items = new List<Item>();
            var top = page.Controls.Cast<Control>().Where(c => c.Dock == DockStyle.None).ToList();
            if (top.Count == 0) return;

            int maxBottom = top.Max(c => c.Bottom);

            var tall = top.Where(c => IsBigDataBox(c) && c.Bottom >= maxBottom - 15).ToList();
            foreach (Control c in top)
            {
                bool sameRow = tall.Any(t => Math.Abs(t.Top - c.Top) <= 5)
                               && c is Panel && c.Bottom >= maxBottom - 15;

                var item = new Item { Control = c };
                item.StretchHeight = tall.Contains(c) || sameRow;
                item.DesignHeight = c.Height;
                item.BottomMargin = Math.Max(0, designHeight - c.Bottom);

                if (IsStretchType(c) && c.Width >= 150)
                {
                    item.Mode = Mode.Stretch;
                    item.LeftFraction = c.Left / (float)designWidth;
                    item.WidthFraction = c.Width / (float)designWidth;
                }
                else if (c.Left + c.Width / 2 > designWidth * 0.55)
                {
                    item.Mode = Mode.Right;
                    item.RightMargin = designWidth - c.Right;
                }
                else
                {
                    item.Mode = Mode.Left;
                }
                items.Add(item);
            }

            foreach (Control c in top) AnchorChildren(c);

            foreach (Item item in items) item.Control.Anchor = AnchorStyles.Top | AnchorStyles.Left;

            page.Resize += (s, e) => Relayout(page, items, designWidth);
            page.Load += (s, e) => Relayout(page, items, designWidth);
        }

        private static void Relayout(UserControl page, List<Item> items, int designWidth)
        {
            float dpi = page.DeviceDpi / 96f;
            int minWidth = (int)(designWidth * dpi);
            int w = Math.Max(page.ClientSize.Width, minWidth);
            int h = page.ClientSize.Height;
            int scrollX = page.AutoScrollPosition.X;
            int scrollY = page.AutoScrollPosition.Y;

            page.SuspendLayout();
            foreach (Item item in items)
            {
                Control c = item.Control;

                if (item.Mode == Mode.Stretch)
                {
                    c.Left = (int)(item.LeftFraction * w) + scrollX;
                    c.Width = Math.Max(1, (int)(item.WidthFraction * w));
                }
                else if (item.Mode == Mode.Right)
                {
                    c.Left = w - (int)(item.RightMargin * dpi) - c.Width + scrollX;
                }

                if (item.StretchHeight)
                {
                    int minHeight = (int)(item.DesignHeight * dpi);
                    int wanted = h - (c.Top - scrollY) - (int)(item.BottomMargin * dpi);
                    c.Height = Math.Max(minHeight, wanted);
                }
            }
            page.ResumeLayout(true);
        }

        private static bool IsStretchType(Control c)
        {
            return c is Panel || c is DataGridView || c is TextBox
                || c is ComboBox || c is ProgressBar || c is ColorBar || c is Button;
        }

        private static bool IsData(Control c)
        {
            return c is DataGridView;
        }

        private static bool IsBigDataBox(Control c)
        {
            if (c.Height < 150) return false;
            if (IsData(c)) return true;
            if (!(c is Panel)) return false;
            return c.Controls.Cast<Control>().Any(x => IsData(x) && x.Height >= c.Height * 0.5);
        }

        private static void AnchorChildren(Control parent)
        {
            if (!(parent is Panel)) return;
            int pw = parent.Width;
            int ph = parent.Height;

            foreach (Control c in parent.Controls)
            {
                if (c.Dock != DockStyle.None) continue;

                AnchorStyles anchor;

                if (IsStretchType(c) && c.Width >= pw * 0.55)
                    anchor = AnchorStyles.Left | AnchorStyles.Right;
                else if (c.Left + c.Width / 2 > pw * 0.6)
                    anchor = AnchorStyles.Right;
                else
                    anchor = AnchorStyles.Left;

                if (IsData(c) && c.Height >= ph * 0.5)
                    anchor |= AnchorStyles.Top | AnchorStyles.Bottom;
                else if (c.Top > ph * 0.82)
                    anchor |= AnchorStyles.Bottom;
                else
                    anchor |= AnchorStyles.Top;

                c.Anchor = anchor;
                AnchorChildren(c);
            }
        }
    }
}