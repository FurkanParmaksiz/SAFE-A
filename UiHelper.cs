using System.Runtime.InteropServices;

namespace SafeA
{
    // Renkler ve küçük yardımcı metotlar tek yerde
    public static class UiHelper
    {
        public static Color Background = ColorTranslator.FromHtml("#F4F7FA");
        public static Color Sidebar    = ColorTranslator.FromHtml("#1E293B");
        public static Color SidebarHover = ColorTranslator.FromHtml("#334155");
        public static Color Primary    = ColorTranslator.FromHtml("#0D9488");
        public static Color PrimaryHover = ColorTranslator.FromHtml("#0F766E");
        public static Color Danger     = ColorTranslator.FromHtml("#EF4444");
        public static Color Card       = Color.White;
        public static Color Border     = ColorTranslator.FromHtml("#E2E8F0");
        public static Color TextDark   = ColorTranslator.FromHtml("#1E293B");
        public static Color TextMuted  = ColorTranslator.FromHtml("#64748B");

        // Düz (flat) buton stili + hover rengi
        public static void StyleButton(Button btn, Color back, Color hover, Color fore)
        {
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.BackColor = back;
            btn.FlatAppearance.MouseOverBackColor = hover;
            btn.FlatAppearance.MouseDownBackColor = hover;
            btn.ForeColor = fore;
            btn.Cursor = Cursors.Hand;
        }

        // Beyaz kart panellere ince gri kenarlık çizer
        public static void AddBorder(Panel panel)
        {
            panel.Paint += (s, e) =>
            {
                using (Pen pen = new Pen(Border))
                    e.Graphics.DrawRectangle(pen, 0, 0, panel.Width - 1, panel.Height - 1);
            };
        }

        // Çerçevesiz formu fare ile sürükleme
        [DllImport("user32.dll")] private static extern bool ReleaseCapture();
        [DllImport("user32.dll")] private static extern int SendMessage(IntPtr hWnd, int msg, int wParam, int lParam);

        public static void MakeDraggable(Control control, Form form)
        {
            control.MouseDown += (s, e) =>
            {
                if (e.Button == MouseButtons.Left)
                {
                    ReleaseCapture();
                    SendMessage(form.Handle, 0xA1, 0x2, 0); // WM_NCLBUTTONDOWN, HTCAPTION
                }
            };
        }
    }
}
