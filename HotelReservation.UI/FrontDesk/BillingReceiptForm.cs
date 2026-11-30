using System.Drawing.Printing;
using System.Data;
using HotelReservation.Model;

namespace HotelReservation.UI.FrontDesk
{
    public class BillingReceiptForm : Form
    {
        private const string Peso = "₱#,##0.00";
        private const string DateFmt = "MM/dd/yyyy hh:mm tt";

        private static readonly Color Blue = Color.FromArgb(0, 70, 150);
        private static readonly Color Navy = Color.FromArgb(10, 45, 125);
        private static readonly Color Gray = Color.FromArgb(60, 60, 60);
        private static readonly Color Light = Color.FromArgb(232, 238, 248);

        private readonly string reservationNumber, guestName, phone;
        private readonly List<ReservationRoomModel> rooms;
        private readonly DataTable fees;
        private readonly string transferText;
        private readonly DateTime checkIn, checkOut;
        private readonly int nights;
        private readonly decimal roomTotal, overdue, additional, previouslyPaid, paidNow, received, change;

        public BillingReceiptForm(
            string reservationNumber, string guestName, string phone,
            List<ReservationRoomModel> rooms, DataTable fees, string transferText,
            DateTime checkIn, DateTime checkOut, int nights,
            decimal roomTotal, decimal overdue, decimal additional,
            decimal previouslyPaid, decimal paidNow, decimal received, decimal change)
        {
            this.reservationNumber = reservationNumber;
            this.guestName = guestName;
            this.phone = phone;
            this.rooms = rooms;
            this.fees = fees;
            this.transferText = transferText;
            this.checkIn = checkIn;
            this.checkOut = checkOut;
            this.nights = nights;
            this.roomTotal = roomTotal;
            this.overdue = overdue;
            this.additional = additional;
            this.previouslyPaid = previouslyPaid;
            this.paidNow = paidNow;
            this.received = received;
            this.change = change;

            Text = "Billing Receipt";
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

        private class DoubleBufferedPanel : Panel
        {
            public DoubleBufferedPanel() { DoubleBuffered = true; ResizeRedraw = true; }
        }

        private int ContentHeight()
        {
            int h = 640 + rooms.Count * 24;
            h += (fees?.Rows.Count ?? 0) * 24;
            if (!string.IsNullOrEmpty(transferText)) h += 80;

            h += 100;   // Hotel Rules (heading + 4 lines) and the thank-you line
            return h;
        }

        private void PrintReceipt()
        {
            PrintDocument doc = new PrintDocument();

            doc.PrintPage += (s, e) =>
            {
                float scale = Math.Min(e.MarginBounds.Width / 480f,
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

            // ===== Title =====
            g.DrawString("Reservation Details", bold, blue, left, y);
            g.DrawString("RECEIPT", big, navy, new RectangleF(left, y - 6, w, 30), far);
            g.DrawString("Billing Payment", small, gray, new RectangleF(left, y + 22, w, 14), far);
            y += 20;

            string roomNos = string.Join(", ", rooms.Select(r => r.RoomNumber));
            g.DrawString("Room No.", body, gray, left, y);
            g.DrawString(roomNos, body, gray, new RectangleF(left + 65, y, w * 0.55f, 16));
            y += 30;

            // ===== Guest + stay =====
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
            g.DrawString("Fully Paid", body, gray, new RectangleF(colX, y, colW, 16), far);
            y += 26;

            // ===== Rooms table =====
            float rowH = 22, tableTop = y;
            float rateRight = right - 95, amountRight = right - 8;

            g.FillRectangle(navy, left, y, w, rowH);
            g.DrawString("Nights", bold, Brushes.White, left + 8, y + 3);
            g.DrawString("Description", bold, Brushes.White, left + 58, y + 3);
            g.DrawString("Rate Per Night", bold, Brushes.White, new RectangleF(left, y + 3, rateRight - left, 16), far);
            g.DrawString("Amount", bold, Brushes.White, new RectangleF(left, y + 3, amountRight - left, 16), far);
            y += rowH;

            foreach (ReservationRoomModel room in rooms)
            {
                g.DrawString(nights.ToString(), body, gray, left + 8, y + 3);
                g.DrawString($"Room {room.RoomNumber} - {room.RoomTypeName}", body, gray, left + 58, y + 3);
                g.DrawString(room.RatePerNight.ToString(Peso), body, gray, new RectangleF(left, y + 3, rateRight - left, 16), far);
                g.DrawString((room.RatePerNight * nights).ToString(Peso), body, gray, new RectangleF(left, y + 3, amountRight - left, 16), far);
                y += rowH;
            }

            // Additional fees
            if (fees != null)
            {
                foreach (DataRow fee in fees.Rows)
                {
                    g.DrawString("-", body, gray, left + 8, y + 3);
                    g.DrawString(fee["Description"].ToString(), body, gray,
                        new RectangleF(left + 58, y + 3, rateRight - left - 70, 16));
                    g.DrawString(Convert.ToDecimal(fee["Amount"]).ToString(Peso), body, gray,
                        new RectangleF(left, y + 3, amountRight - left, 16), far);
                    y += rowH;
                }
            }

            using (Pen thin = new Pen(Color.FromArgb(120, 130, 150), 1))
                g.DrawLine(thin, left, y, right, y);

            float labelRight = left + w * 0.66f;

            void Row(string label, string value)
            {
                g.DrawString(label, body, gray, new RectangleF(left, y + 3, labelRight - left, 16), far);
                g.DrawString(value, body, gray, new RectangleF(left, y + 3, amountRight - left, 16), far);
                y += rowH;
            }

            Row("Room Total", roomTotal.ToString(Peso));
            if (overdue > 0) Row("Overdue Charge", overdue.ToString(Peso));
            if (additional > 0) Row("Additional Charges", additional.ToString(Peso));
            Row("Total Charges", (roomTotal + overdue + additional).ToString(Peso));
            Row("Previous Payments", "-" + previouslyPaid.ToString(Peso));
            Row("Paid Now (Cash)", paidNow.ToString(Peso));
            Row("Payment Received", received.ToString(Peso));
            Row("Change", change.ToString(Peso));

            using (Brush light = new SolidBrush(Light))
                g.FillRectangle(light, left, y, w, rowH);

            g.DrawString("Balance", bold, blue, new RectangleF(left, y + 3, labelRight - left, 16), far);
            g.DrawString(Peso.Length > 0 ? 0m.ToString(Peso) : "", bold, blue,
                new RectangleF(left, y + 3, amountRight - left, 16), far);
            y += rowH;

            using (Pen border = new Pen(Navy, 1.5f))
                g.DrawRectangle(border, left, tableTop, w, y - tableTop);

            y += 20;

            // ===== Room transfer =====
            if (!string.IsNullOrEmpty(transferText))
            {
                g.DrawString("Room Transfer", bold, blue, left, y);
                y += 18;
                g.DrawString(transferText, small, gray, new RectangleF(left, y, w, 70));
                y += 62;
            }

            //====== Rules =======
            y += 14;

            g.DrawString("Hotel Rules", bold, blue, left, y);
            y += 20;

            string[] rules =
            {
                "Check-in starts at 1:00 PM. Check-out is until 12:00 PM.",
                "Smoking is not allowed inside the rooms.",
                "Quiet hours are from 10:00 PM to 6:00 AM.",
                "The hotel is not responsible for lost valuables."
            };

            foreach (string rule in rules)
            {
                g.DrawString("•  " + rule, small, gray, left + 2, y);
                y += 16;
            }

            y += 10;

            // ===== Thank you =====
            y += 8;
            g.DrawString("Thank you for staying with us!", bold, blue, left, y);
            y += 20;
            g.DrawString("Please keep this receipt.", small, gray, left, y);
        }
    }
}