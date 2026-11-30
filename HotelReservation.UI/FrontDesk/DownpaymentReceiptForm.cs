using System.Drawing.Printing;
using HotelReservation.Model;

namespace HotelReservation.UI.FrontDesk
{
    public class DownpaymentReceiptForm : Form
    {
        private const string Peso = "₱#,##0.00";
        private const string DateFmt = "MM/dd/yyyy hh:mm tt";

        private static readonly Color Blue = Color.FromArgb(0, 70, 150);
        private static readonly Color Navy = Color.FromArgb(10, 45, 125);
        private static readonly Color Gray = Color.FromArgb(60, 60, 60);
        private static readonly Color Light = Color.FromArgb(232, 238, 248);

        private readonly string reservationNumber, guestName, phone, paymentMethod;
        private readonly List<ReservationRoomModel> rooms;
        private readonly DateTime checkIn, checkOut;
        private readonly int nights;
        private readonly decimal totalPrice, downpayment, received, change;

        private readonly Panel paper;

        public DownpaymentReceiptForm(
            string reservationNumber, string guestName, string phone,
            List<ReservationRoomModel> rooms, DateTime checkIn, DateTime checkOut,
            int nights, decimal totalPrice, decimal downpayment,
            decimal received, decimal change, string paymentMethod)
        {
            this.reservationNumber = reservationNumber;
            this.guestName = guestName;
            this.phone = phone;
            this.rooms = rooms;
            this.checkIn = checkIn;
            this.checkOut = checkOut;
            this.nights = nights;
            this.totalPrice = totalPrice;
            this.downpayment = downpayment;
            this.received = received;
            this.change = change;
            this.paymentMethod = paymentMethod;

            Text = "Downpayment Receipt";
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            ShowInTaskbar = false;
            BackColor = Color.FromArgb(235, 235, 235);
            ClientSize = new Size(520, 700);

            // White "paper" that scrolls if the receipt is longer than the window
            paper = new Panel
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
            content.Paint += (s, e) => DrawReceipt(e.Graphics, 480);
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
            btnPrint.Click += (s, e) => PrintReceipt();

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

        // Panel without flicker
        private class DoubleBufferedPanel : Panel
        {
            public DoubleBufferedPanel()
            {
                DoubleBuffered = true;
                ResizeRedraw = true;
            }
        }

        private int ContentHeight() => 560 + rooms.Count * 22;

        // ---------------------------------------------------
        //  Printing: same drawing, scaled to the page
        // ---------------------------------------------------
        private void PrintReceipt()
        {
            PrintDocument doc = new PrintDocument();

            doc.PrintPage += (s, e) =>
            {
                Graphics g = e.Graphics;
                int w = 480;
                float scale = Math.Min(
                    e.MarginBounds.Width / (float)w,
                    e.MarginBounds.Height / (float)ContentHeight());

                g.TranslateTransform(e.MarginBounds.Left, e.MarginBounds.Top);
                g.ScaleTransform(scale, scale);
                DrawReceipt(g, w);
                e.HasMorePages = false;
            };

            using (PrintDialog dlg = new PrintDialog { Document = doc })
            {
                if (dlg.ShowDialog(this) == DialogResult.OK)
                    doc.Print();
            }
        }

        // ---------------------------------------------------
        //  The receipt design (same look as the Check-Out receipt)
        // ---------------------------------------------------
        private void DrawReceipt(Graphics g, int width)
        {
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

            float left = 20;
            float right = width - 20;
            float w = right - left;
            float y = 20;

            using Font title = new Font("Segoe UI Light", 22F);
            using Font small = new Font("Segoe UI", 7.5F);
            using Font body = new Font("Segoe UI", 8.5F);
            using Font bold = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            using Font big = new Font("Segoe UI", 17F, FontStyle.Bold);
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

            // ===== Reservation details + RECEIPT =====
            g.DrawString("Reservation Details", bold, blue, left, y);
            g.DrawString("RECEIPT", big, navy, new RectangleF(left, y - 6, w, 30), far);
            g.DrawString("Downpayment", small, gray, new RectangleF(left, y + 22, w, 14), far);
            y += 20;

            string roomNos = string.Join(", ", rooms.Select(r => r.RoomNumber));
            string roomTypes = string.Join(", ", rooms
                .GroupBy(r => r.RoomTypeName)
                .Select(grp => $"({grp.Count()}x) {grp.Key}"));

            g.DrawString("Room No.", body, gray, left, y);
            g.DrawString(roomNos, body, gray, new RectangleF(left + 65, y, w * 0.55f, 16));
            y += 16;
            g.DrawString("Room Type", body, gray, left, y);
            g.DrawString(roomTypes, body, gray, new RectangleF(left + 65, y, w * 0.55f, 16));
            y += 28;

            // ===== Guest + reservation info =====
            float colX = left + w * 0.50f;
            float colW = right - colX;

            g.DrawString("Guest", bold, blue, left, y);
            g.DrawString("Reservation #", bold, blue, colX, y);
            g.DrawString(reservationNumber, body, gray, new RectangleF(colX, y, colW, 16), far);
            y += 19;

            g.DrawString(guestName, body, gray, left, y);
            g.DrawString("Checked In", bold, blue, colX, y);
            g.DrawString(checkIn.ToString(DateFmt), body, gray, new RectangleF(colX, y, colW, 16), far);
            y += 16;

            g.DrawString(phone, body, gray, left, y);
            g.DrawString("Checked Out", bold, blue, colX, y);
            g.DrawString(checkOut.ToString(DateFmt), body, gray, new RectangleF(colX, y, colW, 16), far);
            y += 16;

            g.DrawString("Status", bold, blue, colX, y);
            g.DrawString("Reserved", body, gray, new RectangleF(colX, y, colW, 16), far);
            y += 26;

            // ===== Table =====
            float rowH = 21;
            float tableTop = y;
            float rateRight = right - 95;
            float amountRight = right - 8;

            g.FillRectangle(navy, left, y, w, rowH);
            g.DrawString("Nights", bold, Brushes.White, left + 8, y + 3);
            g.DrawString("Description", bold, Brushes.White, left + 58, y + 3);
            g.DrawString("Rate Per Night", bold, Brushes.White,
                new RectangleF(left, y + 3, rateRight - left, 16), far);
            g.DrawString("Amount", bold, Brushes.White,
                new RectangleF(left, y + 3, amountRight - left, 16), far);
            y += rowH;

            foreach (ReservationRoomModel room in rooms)
            {
                g.DrawString(nights.ToString(), body, gray, left + 8, y + 3);
                g.DrawString($"Room {room.RoomNumber} - {room.RoomTypeName}", body, gray, left + 58, y + 3);
                g.DrawString(room.RatePerNight.ToString(Peso), body, gray,
                    new RectangleF(left, y + 3, rateRight - left, 16), far);
                g.DrawString((room.RatePerNight * nights).ToString(Peso), body, gray,
                    new RectangleF(left, y + 3, amountRight - left, 16), far);
                y += rowH;
            }

            using (Pen thin = new Pen(Color.FromArgb(120, 130, 150), 1))
                g.DrawLine(thin, left, y, right, y);

            float labelRight = left + w * 0.66f;

            void TotalRow(string label, string value)
            {
                g.DrawString(label, body, gray, new RectangleF(left, y + 3, labelRight - left, 16), far);
                g.DrawString(value, body, gray, new RectangleF(left, y + 3, amountRight - left, 16), far);
                y += rowH;
            }

            TotalRow("Total Price", totalPrice.ToString(Peso));
            TotalRow("Downpayment (50%)", downpayment.ToString(Peso));
            TotalRow($"Payment Received ({paymentMethod})", received.ToString(Peso));
            TotalRow("Change", change.ToString(Peso));

            using (Brush light = new SolidBrush(Light))
                g.FillRectangle(light, left, y, w, rowH);

            g.DrawString("Remaining Balance", bold, blue,
                new RectangleF(left, y + 3, labelRight - left, 16), far);
            g.DrawString((totalPrice - downpayment).ToString(Peso), bold, blue,
                new RectangleF(left, y + 3, amountRight - left, 16), far);
            y += rowH;

            using (Pen border = new Pen(Navy, 1.5f))
                g.DrawRectangle(border, left, tableTop, w, y - tableTop);

            y += 22;

            // ===== Hotel rules =====
            g.DrawString("Hotel Rules", bold, blue, left, y);
            y += 20;

            string[] rules =
            {
                "Check-in starts at 1:00 PM. Check-out is until 12:00 PM.",
                "Smoking is not allowed inside the rooms.",
                "Quiet hours are from 10:00 PM to 6:00 AM.",
                "The hotel is not responsible for lost valuables.",
                "The remaining balance is paid at check-out."
            };

            foreach (string rule in rules)
            {
                g.DrawString("•  " + rule, small, gray, left + 2, y);
                y += 16;
            }

            y += 10;
            g.DrawString("Thank you for choosing Highlands Hotel!", bold, blue, left, y);
        }
    }
}