using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace lifeplanner
{
    // 標準タブの選択・スクロール処理を維持し、外周と見出しのみ描画する。
    public class DarkTabControl : TabControl
    {
        private const int WM_PAINT = 0x000F;

        public DarkTabControl()
        {
            DrawMode = TabDrawMode.OwnerDrawFixed;
        }

        protected override void OnDrawItem(DrawItemEventArgs e)
        {
            if (e.Index >= 0 && e.Index < TabCount)
                DrawTab(e.Graphics, e.Index, GetTabRect(e.Index));
            base.OnDrawItem(e);
        }

        private void DrawTab(Graphics graphics, int index, Rectangle bounds)
        {
            if (bounds.Width <= 0 || bounds.Height <= 0) return;
            bool selected = index == SelectedIndex;
            using var brush = new SolidBrush(selected ? AppTheme.SelectionColor : AppTheme.PanelColor);
            graphics.FillRectangle(brush, bounds);
            TextRenderer.DrawText(graphics, TabPages[index].Text, Font, bounds,
                selected ? AppTheme.AccentColor : AppTheme.TextColor,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter |
                TextFormatFlags.SingleLine | TextFormatFlags.NoPrefix |
                TextFormatFlags.PreserveGraphicsClipping);
            if (selected)
            {
                using var accent = new SolidBrush(AppTheme.AccentColor);
                graphics.FillRectangle(accent, bounds.X, bounds.Bottom - 2, bounds.Width, 2);
            }
        }

        protected override void WndProc(ref Message m)
        {
            base.WndProc(ref m);
            if (m.Msg != WM_PAINT || !IsHandleCreated || IsDisposed ||
                ClientSize.Width <= 0 || ClientSize.Height <= 0) return;

            // ネイティブ描画の後、ページの中身とスクロールボタンを除外して塗る。
            using var graphics = Graphics.FromHwnd(Handle);
            using var region = new Region(ClientRectangle);
            if (SelectedTab is TabPage page)
                region.Exclude(page.Bounds);
            else
                region.Exclude(DisplayRectangle);

            IntPtr scroll = FindWindowEx(Handle, IntPtr.Zero, "msctls_updown32", null);
            if (scroll != IntPtr.Zero && IsWindowVisible(scroll) && GetWindowRect(scroll, out RECT rect))
            {
                Point topLeft = PointToClient(new Point(rect.Left, rect.Top));
                region.Exclude(new Rectangle(topLeft.X, topLeft.Y,
                    rect.Right - rect.Left, rect.Bottom - rect.Top));
            }

            graphics.SetClip(region, CombineMode.Replace);
            using var background = new SolidBrush(AppTheme.BackgroundColor);
            graphics.FillRectangle(background, ClientRectangle);
            for (int i = 0; i < TabCount; i++)
                if (i != SelectedIndex) DrawTab(graphics, i, GetTabRect(i));
            if (SelectedIndex >= 0 && SelectedIndex < TabCount)
                DrawTab(graphics, SelectedIndex, GetTabRect(SelectedIndex));
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct RECT { public int Left, Top, Right, Bottom; }

        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        private static extern IntPtr FindWindowEx(IntPtr parent, IntPtr after, string className, string? windowName);
        [DllImport("user32.dll")]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static extern bool IsWindowVisible(IntPtr hwnd);
        [DllImport("user32.dll")]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static extern bool GetWindowRect(IntPtr hwnd, out RECT rect);
    }
}
