using System.Drawing;
using System.Windows.Forms;

namespace LibraryManagementSystem.Helpers
{
    internal static class LibraryStyle
    {
        private static readonly Icon AppIcon = Icon.ExtractAssociatedIcon(typeof(LibraryStyle).Assembly.Location);
        public static readonly Color Ink = Color.FromArgb(13, 17, 22);
        public static readonly Color PanelColour = Color.FromArgb(23, 29, 36);
        public static readonly Color Paper = Color.FromArgb(248, 240, 224);
        public static readonly Color Gold = Color.FromArgb(244, 177, 90);
        public static readonly Color Muted = Color.FromArgb(187, 193, 201);
        public static readonly Color Red = Color.FromArgb(255, 159, 132);
        public static readonly Color Line = Color.FromArgb(54, 62, 71);
        public static readonly Color Focus = Color.FromArgb(97, 71, 40);

        public static void Apply(Form window)
        {
            window.Icon = AppIcon;
            window.BackColor = SystemInformation.HighContrast ? SystemColors.Window : Ink;
            window.ForeColor = SystemInformation.HighContrast ? SystemColors.WindowText : Paper;
            StyleControls(window);
        }

        private static void StyleControls(Control container)
        {
            foreach (Control control in container.Controls)
            {
                if (SystemInformation.HighContrast)
                {
                    control.BackColor = SystemColors.Window;
                    control.ForeColor = SystemColors.WindowText;
                    if (control is Button) ((Button)control).FlatStyle = FlatStyle.System;
                    LinkLabel link = control as LinkLabel;
                    if (link != null) link.LinkColor = SystemColors.HotTrack;
                }
                else if (control is Button)
                {
                    Button button = (Button)control;
                    button.FlatStyle = FlatStyle.Flat;
                    button.FlatAppearance.BorderColor = Color.FromArgb(120, 128, 138);
                    button.FlatAppearance.MouseOverBackColor = Color.FromArgb(52, 59, 68);
                    button.FlatAppearance.MouseDownBackColor = Focus;
                    button.BackColor = PanelColour;
                    button.Cursor = Cursors.Hand;
                    button.Paint += PaintDisabledButton;
                    button.ForeColor = button.ForeColor == Color.Firebrick ? Red : Paper;
                }
                else if (control is TextBox || control is NumericUpDown || control is ComboBox)
                {
                    control.ForeColor = Paper;
                    control.BackColor = Color.FromArgb(36, 44, 54);
                    if (control is TextBox) ((TextBox)control).BorderStyle = BorderStyle.FixedSingle;
                    if (control is NumericUpDown) ((NumericUpDown)control).BorderStyle = BorderStyle.FixedSingle;
                    if (control is ComboBox) ((ComboBox)control).FlatStyle = FlatStyle.Flat;
                    control.GotFocus += FieldFocusChanged;
                    control.LostFocus += FieldFocusChanged;
                }
                else if (control is DateTimePicker)
                {
                    // The Windows theme owns the date field's background.
                    control.ForeColor = SystemColors.WindowText;
                }
                if (control is Panel || control is GroupBox) StyleControls(control);
            }
        }

        // Flat buttons otherwise use black disabled text on a dark background.
        private static void PaintDisabledButton(object sender, PaintEventArgs e)
        {
            Button button = (Button)sender;
            if (button.Enabled) return;
            e.Graphics.Clear(Color.FromArgb(40, 47, 57));
            TextRenderer.DrawText(e.Graphics, button.Text, button.Font, button.ClientRectangle,
                Color.FromArgb(162, 169, 181), TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
        }

        private static void FieldFocusChanged(object sender, System.EventArgs e)
        {
            Control field = (Control)sender;
            field.BackColor = field.ContainsFocus ? Focus : Color.FromArgb(36, 44, 54);
            field.Parent.Invalidate();
        }

        public static void Action(Button button, bool enabled)
        {
            button.Enabled = enabled;
            if (SystemInformation.HighContrast) return;
            button.FlatAppearance.BorderSize = 0;
            button.BackColor = enabled ? Gold : Color.FromArgb(46, 53, 63);
            button.ForeColor = enabled ? Ink : Muted;
            button.FlatAppearance.MouseOverBackColor = Color.FromArgb(255, 201, 129);
            button.FlatAppearance.MouseDownBackColor = Color.FromArgb(219, 151, 75);
        }
    }

    // Keep the native menu, including its keyboard navigation, on a dark surface.
    internal class LibraryMenuRenderer : ToolStripSystemRenderer
    {
        protected override void OnRenderToolStripBackground(ToolStripRenderEventArgs e)
        {
            e.Graphics.Clear(LibraryStyle.Ink);
        }

        protected override void OnRenderMenuItemBackground(ToolStripItemRenderEventArgs e)
        {
            Rectangle area = new Rectangle(Point.Empty, e.Item.Size);
            if (e.Item.Selected || e.Item.Pressed)
            {
                using (Brush brush = new SolidBrush(LibraryStyle.Focus))
                    e.Graphics.FillRectangle(brush, area);
            }
            if (e.Item.Name == "mnuOverview")
            {
                using (Brush brush = new SolidBrush(LibraryStyle.Gold))
                    e.Graphics.FillRectangle(brush, 8, area.Height - 3, area.Width - 16, 2);
            }
        }

        protected override void OnRenderItemText(ToolStripItemTextRenderEventArgs e)
        {
            e.TextColor = e.Item.Selected ? LibraryStyle.Gold : LibraryStyle.Paper;
            base.OnRenderItemText(e);
        }

        protected override void OnRenderToolStripBorder(ToolStripRenderEventArgs e)
        {
            using (Pen line = new Pen(LibraryStyle.Line))
                e.Graphics.DrawLine(line, 0, e.ToolStrip.Height - 1, e.ToolStrip.Width, e.ToolStrip.Height - 1);
        }
    }
}
