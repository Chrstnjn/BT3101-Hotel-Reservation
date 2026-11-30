using System.Drawing.Printing;
using HotelReservation.Model;

namespace HotelReservation.UI.FrontDesk
{
    // The form the guest shows at check-in
    public class ReservationFormReceiptForm : Form
    {
        private const string Peso = "₱#,##0.00";
        private const string DateFmt = "MM/dd/yyyy hh:mm tt";

        private static readonly Color Blue = Color.FromArgb(0, 70, 150);
        private static readonly Color Navy = Color.FromArgb(10, 45, 125);
        private static readonly Color Gray = Color.FromArgb(60, 60, 60);
        private static readonly Color Light = Color.FromArgb(232, 238, 248);

        private readonly string reservationNumber, guestName, phone;
        private readonly List<ReservationRoomModel> rooms;
        private readonly DateTime checkIn, checkOut;
        private readonly int nights, guests;
        private readonly decimal totalPrice, downpayment;

        public ReservationFormReceiptForm(
            string reservationNumber, string guestName, string phone,
            List<ReservationRoomModel> rooms, DateTime checkIn, DateTime checkOut,
            int nights, int guests, decimal totalPrice, decimal downpayment)
        {
            this.reservationNumber = reservationNumber;
            this.guestName = guestName;
            this.phone = phone;
            this.rooms = rooms;
            this.checkIn = checkIn;
            this.checkOut = checkOut;
            this.nights = nights;
            this.guests = guests;
            this.totalPrice = totalPrice;
            this.downpayment = downpayment;

            Text = "Reservation Form";
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            ShowInTaskbar = false;
            BackColor = Color.FromArgb(235, 235, 235);
            ClientSize = new Size(520, 700);

            Panel paper = new Panel
            {
                Location = new Point(10, 10),
                Size = new Size(500, 630),
                BackColor = Color.White,
                AutoScroll = true,
                BorderStyle = BorderStyle.FixedSingle
            };

            Panel content = new DoubleBufferedPanel
            {
                Location = new Point(0, 0),
                Size = new Size(480, ContentHeight()),
                BackColor = Color.White
            };
            content.Paint += (s, e) => Draw(e.Graphics, 480);
            paper.Controls.Add(content);

            Button btnPrint = new Button
            {
                Text = "Print",
                Size = new Size(110, 36),
                Location = new Point(290, 652),
                BackColor = Color.FromArgb(0, 100, 0),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnPrint.Click += (s, e) => PrintForm();

            Button btnClose = new Button
            {
                Text = "Close",
                Size = new Size(110, 36),
                Location = new Point(400, 652),
                DialogResult = DialogResult.OK,
                BackColor = Color.Firebrick,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };

            Controls.Add(paper);
            Controls.Add(btnPrint);
            Controls.Add(btnClose);
            AcceptButton = btnClose;
            CancelButton = btnClose;
        }

        private class DoubleBufferedPanel : Panel
        {
            public DoubleBufferedPanel() { DoubleBuffered = true; ResizeRedraw = true; }
        }

        private int ContentHeight() => 700 + rooms.Count * 22;

        private void PrintForm()
        {
            PrintDocument doc = new PrintDocument();

            doc.PrintPage += (s, e) =>
            {
                float scale = Math.Min(
                    e.MarginBounds.Width / 480f,
                    e.MarginBounds.Height / (float)ContentHeight());

                e.Graphics.TranslateTransform(e.MarginBounds.Left, e.MarginBounds.Top);
                e.Graphics.ScaleTransform(scale, scale);
                Draw(e.Graphics, 480);
                e.HasMorePages = false;
            };

            using (PrintDialog dlg = new PrintDialog { Document = doc })
            {
                if (dlg.ShowDialog(this) == DialogResult.OK)
                    doc.Print();
            }
        }

        private void Draw(Graphics g, int width)
        {
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

            float left = 20, right = width - 20, w = right - left, y = 20;

            using Font title = new Font("Segoe UI Light", 22F);
            using Font small = new Font("Segoe UI", 7.5F);
            using Font body = new Font("Segoe UI", 8.5F);
            using Font bold = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            using Font big = new Font("Segoe UI", 15F, FontStyle.Bold);
            using Font resNo = new Font("Segoe UI", 16F, FontStyle.Bold);
            using Brush blue = new SolidBrush(Blue);
            using Brush navy = new SolidBrush(Navy);
            using Brush gray = new SolidBrush(Gray);

            StringFormat center = new StringFormat { Alignment = StringAlignment.Center };
            StringFormat far = new StringFormat { Alignment = StringAlignment.Far };

            // ===== Header =====
            g.DrawString("Highlands Hotel", title, blue, new RectangleF(left, y, w, 38), center);
            y += 40;
            g.DrawString("168 A. Martinez St, Balayan, Batangas", small, gray, new RectangleF(left, y, w, 14), center);
            y += 14;
            g.DrawString("(+63) 9757-860-560     highlandshotel@gmail.com", small, gray, new RectangleF(left, y, w, 14), center);
            y += 22;

            using (Pen rule = new Pen(Color.FromArgb(165, 180, 198), 2.5f))
                g.DrawLine(rule, left, y, right, y);
            y += 14;

            g.DrawString("RESERVATION FORM", big, navy, new RectangleF(left, y, w, 28), center);
            y += 30;
            g.DrawString("Please present this form at the front desk upon check-in.",
                small, gray, new RectangleF(left, y, w, 14), center);
            y += 24;

            // ===== Reservation number box =====
            using (Brush light = new SolidBrush(Light))
                g.FillRectangle(light, left, y, w, 46);
            using (Pen border = new Pen(Navy, 1.5f))
                g.DrawRectangle(border, left, y, w, 46);

            g.DrawString("Reservation Number", small, gray, new RectangleF(left, y + 4, w, 14), center);
            g.DrawString(reservationNumber, resNo, navy, new RectangleF(left, y + 17, w, 28), center);
            y += 62;

            // ===== Guest + stay =====
            float colX = left + w * 0.50f;
            float colW = right - colX;

            g.DrawString("Guest", bold, blue, left, y);
            g.DrawString("Check-In", bold, blue, colX, y);
            g.DrawString(checkIn.ToString(DateFmt), body, gray, new RectangleF(colX, y, colW, 16), far);
            y += 19;

            g.DrawString(guestName, body, gray, left, y);
            g.DrawString("Check-Out", bold, blue, colX, y);
            g.DrawString(checkOut.ToString(DateFmt), body, gray, new RectangleF(colX, y, colW, 16), far);
            y += 16;

            g.DrawString(phone, body, gray, left, y);
            g.DrawString("No. of Guests", bold, blue, colX, y);
            g.DrawString(guests.ToString(), body, gray, new RectangleF(colX, y, colW, 16), far);
            y += 16;

            g.DrawString("Status", bold, blue, colX, y);
            g.DrawString("Reserved", body, gray, new RectangleF(colX, y, colW, 16), far);
            y += 28;

            // ===== Rooms table =====
            float headerH = 28;
            float rowH = 28;
            float tableTop = y;

            // Column positions
            float nightsX = left + 14;                 // Nights (left)
            float roomX = left + 84;                   // Room (left)
            float rateRight = right - 14;              // Rate Per Night (right-aligned)

            // Header
            g.FillRectangle(navy, left, y, w, headerH);
            StringFormat vMid = new StringFormat { LineAlignment = StringAlignment.Center };
            StringFormat vMidFar = new StringFormat { LineAlignment = StringAlignment.Center, Alignment = StringAlignment.Far };
            StringFormat vMidCenter = new StringFormat { LineAlignment = StringAlignment.Center, Alignment = StringAlignment.Center };

            g.DrawString("Nights", bold, Brushes.White, new RectangleF(left, y, 84, headerH), vMidCenter);
            g.DrawString("Room", bold, Brushes.White, new RectangleF(roomX, y, 200, headerH), vMid);
            g.DrawString("Rate Per Night", bold, Brushes.White, new RectangleF(left, y, rateRight - left, headerH), vMidFar);
            y += headerH;

            // Rows
            bool alternate = false;

            foreach (ReservationRoomModel room in rooms)
            {
                if (alternate)
                {
                    using (Brush stripe = new SolidBrush(Color.FromArgb(245, 247, 252)))
                        g.FillRectangle(stripe, left, y, w, rowH);
                }

                g.DrawString(nights.ToString(), body, gray,
                    new RectangleF(left, y, 84, rowH), vMidCenter);

                g.DrawString($"Room {room.RoomNumber} - {room.RoomTypeName}", body, gray,
                    new RectangleF(roomX, y, rateRight - roomX - 110, rowH), vMid);

                g.DrawString(room.RatePerNight.ToString(Peso), body, gray,
                    new RectangleF(left, y, rateRight - left, rowH), vMidFar);

                y += rowH;

                // Thin line between rooms
                using (Pen sep = new Pen(Color.FromArgb(210, 218, 232), 1))
                    g.DrawLine(sep, left, y, right, y);

                alternate = !alternate;
            }

            // Vertical divider after the Nights column
            using (Pen divider = new Pen(Color.FromArgb(210, 218, 232), 1))
                g.DrawLine(divider, left + 84, tableTop + headerH, left + 84, y);

            // Outer border
            using (Pen border = new Pen(Navy, 1.5f))
                g.DrawRectangle(border, left, tableTop, w, y - tableTop);

            y += 24;

            // ===== Hotel rules =====
            g.DrawString("Hotel Rules", bold, blue, left, y);
            y += 20;

            string[] rules =
            {
                "Check-in starts at 1:00 PM. Check-out is until 12:00 PM.",
                "Please bring a valid ID together with this form.",
                "Smoking is not allowed inside the rooms.",
                "Quiet hours are from 10:00 PM to 6:00 AM.",
                "The hotel is not responsible for lost valuables.",
            };

            foreach (string rule in rules)
            {
                g.DrawString("•  " + rule, small, gray, left + 2, y);
                y += 16;
            }

            y += 30;

            // ===== Signature =====
            using (Pen line = new Pen(Gray, 1))
                g.DrawLine(line, left, y, left + 190, y);
            g.DrawString("Guest Signature", small, gray, left, y + 3);

            using (Pen line = new Pen(Gray, 1))
                g.DrawLine(line, right - 190, y, right, y);
            g.DrawString("Front Desk Staff", small, gray, right - 190, y + 3);

            y += 34;
            g.DrawString("Thank you for choosing Highlands Hotel!", bold, blue, left, y);
        }
    }
}