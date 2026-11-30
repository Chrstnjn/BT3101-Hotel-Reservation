namespace HotelReservation.UI
{
    public static class ScreenFit
    {
        // Scale applied to the current form (1 = no change). Used by controls built in code.
        public static float Factor { get; private set; } = 1f;

        // Call once in the form constructor, right after InitializeComponent()
        public static void Apply(Form form)
        {
            Rectangle area = Screen.FromPoint(Cursor.Position).WorkingArea;

            float f = Math.Min((float)area.Width / form.Width,
                               (float)area.Height / form.Height);

            form.StartPosition = FormStartPosition.Manual;
            form.Location = area.Location;

            if (f >= 1f)
            {
                form.AutoScroll = true;   // big screen: no change needed
                return;
            }

            Factor = f;

            // Remember the original font sizes first, so inherited fonts are not scaled twice
            var fonts = new List<(Control c, FontFamily fam, float size, FontStyle style)>();
            Collect(form, fonts);

            // Scales the form, every control, and its position
            form.Scale(new SizeF(f, f));

            foreach (var (c, fam, size, style) in fonts)
                c.Font = new Font(fam, Math.Max(6f, size * f), style);

            form.Location = area.Location;
            form.AutoScroll = true;   // safety net: scrollbars instead of hidden buttons
        }

        private static void Collect(Control c, List<(Control, FontFamily, float, FontStyle)> list)
        {
            list.Add((c, c.Font.FontFamily, c.Font.Size, c.Font.Style));

            foreach (Control child in c.Controls)
                Collect(child, list);
        }
    }
}