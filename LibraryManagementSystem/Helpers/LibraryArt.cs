using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace LibraryManagementSystem.Helpers
{
    // The same open book is printed on the sign-in page and the section headings.
    internal static class LibraryArt
    {
        public static void DrawBook(Graphics g, Color colour)
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;
            using (Pen pen = new Pen(colour, 1.8f))
            {
                pen.LineJoin = LineJoin.Round;
                g.DrawLines(pen, new Point[] {
                    new Point(20, 17), new Point(13, 13), new Point(5, 12), new Point(5, 29),
                    new Point(13, 30), new Point(20, 34), new Point(27, 30), new Point(35, 29),
                    new Point(35, 12), new Point(27, 13), new Point(20, 17), new Point(20, 34) });
                g.DrawLines(pen, new Point[] {
                    new Point(1, 16), new Point(1, 33), new Point(12, 34), new Point(20, 38),
                    new Point(28, 34), new Point(39, 33), new Point(39, 16) });
                g.DrawLine(pen, 20, 1, 20, 10);
                g.DrawLine(pen, 12, 5, 15, 11);
                g.DrawLine(pen, 28, 5, 25, 11);
            }
        }

        private static readonly Bitmap Room = new Bitmap(typeof(LibraryArt), "ReadingRoom.png");

        public static Bitmap MenuBook()
        {
            Bitmap mark = new Bitmap(44, 44);
            using (Graphics g = Graphics.FromImage(mark))
            {
                g.TranslateTransform(2, 2);
                DrawBook(g, LibraryStyle.Gold);
            }
            return mark;
        }

        public static void Divider(object sender, PaintEventArgs e)
        {
            Control panel = (Control)sender;
            using (Pen line = new Pen(LibraryStyle.Line))
                e.Graphics.DrawLine(line, 0, 14, 0, panel.Height - 14);
        }

        public static void ReadingRoom(object sender, PaintEventArgs e)
        {
            Control banner = (Control)sender;
            int width = Math.Min(banner.Width, banner.Height * 5);
            int height = width * Room.Height / Room.Width;
            e.Graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;
            e.Graphics.DrawImage(Room, banner.Width - width, (banner.Height - height) / 2, width, height);
        }

        public static void Header(object sender, PaintEventArgs e)
        {
            Control panel = (Control)sender;
            if (SystemInformation.HighContrast) return;
            float scale = e.Graphics.DpiX / 96f;
            e.Graphics.TranslateTransform(22 * scale, panel.Height / 2f - 17 * scale);
            e.Graphics.ScaleTransform(0.85f * scale, 0.85f * scale);
            DrawBook(e.Graphics, LibraryStyle.Gold);
        }

        public static void EmptyCover(object sender, PaintEventArgs e)
        {
            PictureBox cover = (PictureBox)sender;
            if (cover.Image != null || SystemInformation.HighContrast) return;
            e.Graphics.TranslateTransform(cover.Width / 2f - 20, cover.Height / 2f - 20);
            DrawBook(e.Graphics, LibraryStyle.Muted);
        }

        // Draw three arched bookcases in a fixed coordinate system. Resize the
        // illustration with its panel so the book spines stay in proportion.
        public static void Bookcases(object sender, PaintEventArgs e)
        {
            if (SystemInformation.HighContrast) return;
            Control panel = (Control)sender;
            Graphics g = e.Graphics;
            g.ScaleTransform(panel.Width / 300f, panel.Height / 444f);
            g.SmoothingMode = SmoothingMode.AntiAlias;
            using (Pen brass = new Pen(LibraryStyle.Gold, 1.4f))
            using (Pen fine = new Pen(Color.FromArgb(155, 174, 139), 0.9f))
            {
                g.DrawRectangle(fine, 13, 13, 274, 418);
                g.DrawLine(brass, 127, 67, 173, 67);
                for (int bay = 0; bay < 3; bay++)
                {
                    int x = 40 + 76 * bay;
                    int y = bay == 1 ? 245 : 262;
                    g.DrawArc(brass, x, y, 68, 68, 180, 180);
                    g.DrawArc(fine, x + 4, y + 4, 60, 60, 180, 180);
                    g.DrawLine(brass, x, y + 34, x, 402);
                    g.DrawLine(brass, x + 68, y + 34, x + 68, 402);
                    for (int angle = 0; angle <= 180; angle += 30)
                    {
                        double a = angle * Math.PI / 180;
                        g.DrawLine(fine, x + 34, y + 34, x + 34 + (float)Math.Cos(a) * 30,
                            y + 34 - (float)Math.Sin(a) * 30);
                    }
                    g.DrawLine(brass, x, y + 34, x + 68, y + 34);
                    for (int row = 0; row < 3; row++)
                    {
                        int shelf = 332 + 35 * row;
                        g.DrawLine(brass, x, shelf, x + 68, shelf);
                        for (int book = 0; book < 8; book++)
                        {
                            int height = 17 + (book * 7 + row * 5 + bay * 3) % 13;
                            int left = x + 4 + book * 8;
                            g.DrawRectangle(fine, left, shelf - height, 6, height);
                            if (book % 3 == row) g.DrawLine(brass, left, shelf - 6, left + 6, shelf - 6);
                        }
                    }
                }
                g.DrawLine(brass, 32, 406, 268, 406);
            }
        }
    }
}
