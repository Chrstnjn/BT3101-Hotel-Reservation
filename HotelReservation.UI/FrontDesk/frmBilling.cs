using HotelReservation.Businesslogic.Controller;
using HotelReservation.Model;
using System.Data;

namespace HotelReservation.UI.FrontDesk
{
    public partial class frmBilling : Form
    {
        public frmBilling()
        {
            InitializeComponent();
            ScreenFit.Apply(this);
        }

        private const string DateTimeFormat = "MM/dd/yyyy hh:mm tt";
        private const string ShortDateFormat = "MM/dd hh:mm tt";
        private const string PesoFormat = "₱#,##0.00";
        private const string NegaPesoFormat = "-₱#,##0.00";

        private static readonly Color Blue = Color.FromArgb(0, 70, 150);

        private DataTable billings;
        private decimal currentBalance;
        private int? currentReservationId;

        private void frmBilling_Load(object sender, EventArgs e)
        {
            SetupPaymentControls();
            SetupFeeControls();
            LoadBillings();
        }

        private void SetupPaymentControls()
        {
            // Cash is the only payment method
            txtPaymentMethod.Text = "Cash";
            txtPaymentMethod.ReadOnly = true;

            numPaymentReceived.DecimalPlaces = 2;
            numPaymentReceived.Minimum = 0;
            numPaymentReceived.Maximum = 10000000;

            pnlDescription.AutoScroll = true;
            pnlFeeList.AutoScroll = true;
        }

        // =====================================================
        //  RESERVATION LIST (Checked-In guests)
        // =====================================================
        private void LoadBillings(int? reselectReservationId = null)
        {

            ReservationController controller = new ReservationController();
            billings = controller.GetCheckOuts();

            dgvReservationList.AllowUserToAddRows = false;
            dgvReservationList.AllowUserToDeleteRows = false;
            dgvReservationList.AllowUserToResizeRows = false;
            dgvReservationList.ReadOnly = true;
            dgvReservationList.MultiSelect = false;
            dgvReservationList.RowHeadersVisible = false;
            dgvReservationList.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvReservationList.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            dgvReservationList.DataSource = null;
            dgvReservationList.AutoGenerateColumns = true;
            dgvReservationList.DataSource = billings.DefaultView;

            string[] hiddenColumns =
            {
                "ReservationID", "ReservationNumber", "RoomTypeName", "TotalNights",
                "TotalPrice", "Paid", "Balance", "Status", "CheckedInAt",
               "Charges", "AdditionalCharge", "NumberOfGuests", "PaymentDueDate", "MustLeave", "NextCheckInDate"
            };

            foreach (string column in hiddenColumns)
            {
                if (dgvReservationList.Columns.Contains(column))
                    dgvReservationList.Columns[column].Visible = false;
            }

            dgvReservationList.Columns["GuestName"].HeaderText = "Guest Name";
            dgvReservationList.Columns["PhoneNumber"].HeaderText = "Phone Number";
            dgvReservationList.Columns["RoomNumber"].HeaderText = "Room No.";
            dgvReservationList.Columns["CheckInDate"].HeaderText = "Check-In";
            dgvReservationList.Columns["CheckOutDate"].HeaderText = "Check-Out";

            dgvReservationList.Columns["CheckInDate"].DefaultCellStyle.Format = DateTimeFormat;
            dgvReservationList.Columns["CheckOutDate"].DefaultCellStyle.Format = DateTimeFormat;

            ApplyBillingFilter();

            dgvReservationList.ClearSelection();
            dgvReservationList.CurrentCell = null;
            ClearDetails();

            if (reselectReservationId != null)
            {
                foreach (DataGridViewRow row in dgvReservationList.Rows)
                {
                    if (Convert.ToInt32(row.Cells["ReservationID"].Value) == reselectReservationId.Value)
                    {
                        row.Selected = true;
                        dgvReservationList.CurrentCell = row.Cells["GuestName"];
                        break;
                    }
                }
            }
        }

        private void ApplyBillingFilter()
        {
            if (billings == null)
                return;

            string search = EscapeFilter(txtSearch.Text);

            billings.DefaultView.RowFilter = string.IsNullOrWhiteSpace(txtSearch.Text)
                ? ""
                : $"ReservationNumber LIKE '%{search}%' OR " +
                  $"GuestName LIKE '%{search}%' OR " +
                  $"PhoneNumber LIKE '%{search}%' OR " +
                  $"Convert(RoomNumber, 'System.String') LIKE '%{search}%'";
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            ApplyBillingFilter();
        }

        private void dgvReservationList_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (dgvReservationList.Columns[e.ColumnIndex].Name == "PhoneNumber"
                && e.Value != null)
            {
                e.Value = "(+63) " + e.Value.ToString();
                e.FormattingApplied = true;
            }
        }

        // =====================================================
        //  CLICK A RESERVATION -> FILL THE DETAILS
        // =====================================================
        private void dgvReservationList_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvReservationList.SelectedRows.Count == 0)
            {
                ClearDetails();
                return;
            }

            DataGridViewRow row = dgvReservationList.SelectedRows[0];

            int reservationId = Convert.ToInt32(row.Cells["ReservationID"].Value);
            int nights = Convert.ToInt32(row.Cells["TotalNights"].Value);
            decimal roomTotal = Convert.ToDecimal(row.Cells["TotalPrice"].Value);
            decimal overdue = Convert.ToDecimal(row.Cells["Charges"].Value);
            decimal additional = Convert.ToDecimal(row.Cells["AdditionalCharge"].Value);
            decimal totalPaid = Convert.ToDecimal(row.Cells["Paid"].Value);
            decimal rate = nights > 0 ? roomTotal / nights : 0;

            currentReservationId = reservationId;
            currentBalance = Convert.ToDecimal(row.Cells["Balance"].Value);

            lblGuest.Text = row.Cells["GuestName"].Value.ToString();
            lblCheckInDate.Text = Convert.ToDateTime(row.Cells["CheckInDate"].Value).ToString(DateTimeFormat);
            lblCheckOutDate.Text = Convert.ToDateTime(row.Cells["CheckOutDate"].Value).ToString(DateTimeFormat);

            lblPdRate.Text = rate.ToString(PesoFormat);
            lblPdTotalNights.Text = nights.ToString();

            lblSTotalCharge.Text = roomTotal.ToString(PesoFormat);
            lblFeeAmount.Text = additional.ToString(PesoFormat);
            lblFeeAmount.ForeColor = additional > 0 ? Color.Crimson : Color.Green;
            lblSOverdue.Text = overdue.ToString(PesoFormat);
            lblSOverdue.ForeColor = overdue > 0 ? Color.Crimson : Color.Green;
            lblSTotalPaid.Text = totalPaid.ToString(NegaPesoFormat);
            lblBalance.Text = currentBalance.ToString(PesoFormat);

            ReservationController controller = new ReservationController();
            BuildDescriptionRows(
                controller.GetReservationRooms(reservationId),
                controller.GetRoomTransfers(reservationId));
            BuildAdditionalFeeList(controller.GetAdditionalFees(reservationId));

            ResetPaymentInput();
        }

        private void ClearDetails()
        {
            currentBalance = 0;
            currentReservationId = null;

            lblGuest.Text = "-";
            lblCheckInDate.Text = "-";
            lblCheckOutDate.Text = "-";

            lblPdRate.Text = "-";
            lblPdTotalNights.Text = "-";

            lblSTotalCharge.Text = "-";
            lblFeeAmount.Text = "-";
            lblFeeAmount.ForeColor = Color.Green;
            lblSOverdue.Text = "-";
            lblSOverdue.ForeColor = Color.Green;
            lblSTotalPaid.Text = "-";
            lblBalance.Text = "-";

            BuildDescriptionRows(new List<ReservationRoomModel>(), null);
            BuildAdditionalFeeList(null);

            ResetPaymentInput();
        }

        // =====================================================
        //  ROOM DESCRIPTION (current rooms + old/new rooms of a transfer)
        // =====================================================
        private void BuildDescriptionRows(List<ReservationRoomModel> rooms, DataTable transfers)
        {
            pnlDescription.SuspendLayout();
            pnlDescription.AutoScrollPosition = new Point(0, 0);
            pnlDescription.Controls.Clear();

            Font font = new Font("Calibri", 12F);
            Font small = new Font("Calibri", 11F);
            Font bold = new Font("Calibri", 12F, FontStyle.Bold);

            const int pad = 10;
            const int priceWidth = 150;

            if (rooms.Count == 0)
            {
                pnlDescription.Controls.Add(new Label
                {
                    AutoSize = true,
                    Text = "-",
                    Font = font,
                    Location = new Point(pad, pad)
                });
                pnlDescription.ResumeLayout();
                return;
            }

            int usableWidth = pnlDescription.ClientSize.Width - SystemInformation.VerticalScrollBarWidth;
            int priceLeft = CenterUnderHeader(pnlDescription, lblPaymentPriceHeader, priceWidth, usableWidth - priceWidth - pad);

            int textWidth = priceLeft - pad * 2;
            int y = pad;

            bool transferred = transfers != null && transfers.Rows.Count > 0;

            if (transferred)
            {
                pnlDescription.Controls.Add(new Label
                {
                    AutoSize = true,
                    Font = bold,
                    ForeColor = Blue,
                    Text = "Current room(s)",
                    Location = new Point(pad, y)
                });
                y += 26;
            }

            foreach (ReservationRoomModel room in rooms)
            {
                pnlDescription.Controls.Add(new Label
                {
                    AutoSize = false,
                    Font = bold,
                    Width = textWidth,
                    Height = 26,
                    TextAlign = ContentAlignment.MiddleLeft,
                    Location = new Point(pad, y),
                    Text = $"Room {room.RoomNumber} ({room.RoomTypeName})"
                });

                pnlDescription.Controls.Add(new Label
                {
                    AutoSize = false,
                    Font = bold,
                    Width = priceWidth,
                    Height = 26,
                    TextAlign = ContentAlignment.MiddleCenter,
                    Location = new Point(priceLeft, y),
                    Text = room.RatePerNight.ToString(PesoFormat)
                });

                y += 28;
            }

            if (transferred)
            {
                y += 6;
                pnlDescription.Controls.Add(new Label
                {
                    AutoSize = false,
                    BorderStyle = BorderStyle.Fixed3D,
                    Height = 2,
                    Width = usableWidth - pad * 2,
                    Location = new Point(pad, y)
                });
                y += 10;

                pnlDescription.Controls.Add(new Label
                {
                    AutoSize = true,
                    Font = bold,
                    ForeColor = Blue,
                    Text = "Room transfer",
                    Location = new Point(pad, y)
                });
                y += 26;

                foreach (DataRow t in transfers.Rows)
                {
                    string text =
                        $"Old room: {t["OldRooms"]}\n" +
                        $"New room: {t["NewRooms"]}\n" +
                        $"Reason: {t["Reason"]}  ({Convert.ToDateTime(t["TransferredAt"]).ToString(ShortDateFormat)})";

                    Label lbl = new Label
                    {
                        AutoSize = true,
                        Font = small,
                        MaximumSize = new Size(usableWidth - pad * 2, 0),
                        Location = new Point(pad, y),
                        Text = text
                    };
                    pnlDescription.Controls.Add(lbl);

                    y += lbl.GetPreferredSize(new Size(usableWidth - pad * 2, 0)).Height + 10;
                }
            }

            pnlDescription.ResumeLayout();
        }

        private static int CenterUnderHeader(Panel panel, Control header, int columnWidth, int maxLeft)
        {
            if (header == null)
                return maxLeft;

            Point onScreen = header.PointToScreen(Point.Empty);
            int center = panel.PointToClient(onScreen).X + header.Width / 2;

            return Math.Min(center - columnWidth / 2, maxLeft);
        }

        // =====================================================
        //  ADDITIONAL CHARGE LIST (right side, under the summary)
        // =====================================================
        private void BuildAdditionalFeeList(DataTable fees)
        {
            foreach (Control c in pnlFeeList.Controls.Cast<Control>().ToList())
            {
                if (c.Tag as string == "row")
                {
                    pnlFeeList.Controls.Remove(c);
                    c.Dispose();
                }
            }

            pnlFeeList.AutoScrollPosition = new Point(0, 0);

            if (fees == null || fees.Rows.Count == 0)
            {
                lblAdditionalList.Text = "-";
                lblAdditionalList.Location = new Point(10, 10);
                lblAdditionalList.Visible = true;
                return;
            }

            lblAdditionalList.Visible = false;

            BuildFeeRows(pnlFeeList, fees, lblAmountHeader, "row");
        }

        private void BuildFeeRows(Panel panel, DataTable fees, Control amountHeader, string tag)
        {
            Font font = new Font("Calibri", 12F);
            Font bold = new Font("Calibri", 12F, FontStyle.Bold);

            const int pad = 10;
            const int amountWidth = 130;

            int usableWidth = panel.ClientSize.Width - SystemInformation.VerticalScrollBarWidth;
            int amountLeft = CenterUnderHeader(panel, amountHeader, amountWidth, usableWidth - amountWidth - pad);
            int descWidth = amountLeft - pad * 2;
            int y = pad;

            foreach (DataRow fee in fees.Rows)
            {
                Label desc = new Label
                {
                    Tag = tag,
                    AutoSize = true,
                    Font = font,
                    MaximumSize = new Size(descWidth, 0),
                    Location = new Point(pad, y),
                    Text = fee["Description"].ToString()
                };

                Label amount = new Label
                {
                    Tag = tag,
                    AutoSize = false,
                    Font = bold,
                    Width = amountWidth,
                    Height = 24,
                    TextAlign = ContentAlignment.MiddleCenter,
                    Location = new Point(amountLeft, y),
                    Text = Convert.ToDecimal(fee["Amount"]).ToString(PesoFormat)
                };

                panel.Controls.Add(desc);
                panel.Controls.Add(amount);

                y += Math.Max(desc.GetPreferredSize(new Size(descWidth, 0)).Height, 24) + 8;
            }
        }

        // =====================================================
        //  PAYMENT
        // =====================================================
        private decimal GetPaymentReceived()
        {
            return decimal.TryParse(numPaymentReceived.Text, out decimal value) ? value : 0;
        }

        private void UpdateChange()
        {
            decimal received = GetPaymentReceived();

            if (currentBalance <= 0 || received <= 0)
            {
                lblChange.Text = "-";
                return;
            }

            if (received < currentBalance)
            {
                lblChange.Text = "Insufficient";
                lblChange.ForeColor = Color.Crimson;
                return;
            }

            lblChange.Text = (received - currentBalance).ToString(PesoFormat);
            lblChange.ForeColor = Color.Green;
        }

        private void numPaymentReceived_ValueChanged(object sender, EventArgs e)
        {
            UpdateChange();
        }

        private void ResetPaymentInput()
        {
            numPaymentReceived.Value = 0;
            numPaymentReceived.Text = "0.00";

            txtPaymentMethod.Text = "Cash";

            lblChange.Text = "-";
            lblChange.ForeColor = Color.Green;
        }

        // =====================================================
        //  PROCESS BILLING
        // =====================================================
        private void btnDpProcess_Click(object sender, EventArgs e)
        {
            if (currentReservationId == null || dgvReservationList.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a reservation first.", "Reservation Required",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int reservationId = currentReservationId.Value;

            if (currentBalance <= 0)
            {
                MessageBox.Show("This reservation has no balance. You can check out the guest.", "No Balance",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                GoToCheckOut();
                return;
            }

            // ===== NEW: the overdue charge grows every hour, so get the latest balance first =====
            DataRow[] latest = new ReservationController().GetCheckOuts()
                .Select($"ReservationID = {reservationId}");

            if (latest.Length == 0)
            {
                MessageBox.Show("This reservation is no longer in the list.", "Not Found",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                LoadBillings();
                return;
            }

            decimal latestBalance = Convert.ToDecimal(latest[0]["Balance"]);

            if (latestBalance != currentBalance)
            {
                MessageBox.Show(
                    $"The balance changed (the overdue charge keeps growing).\n\n" +
                    $"Old balance: {currentBalance.ToString(PesoFormat)}\n" +
                    $"New balance: {latestBalance.ToString(PesoFormat)}\n\n" +
                    "Please check the new amount, then process the payment again.",
                    "Balance Updated", MessageBoxButtons.OK, MessageBoxIcon.Information);

                LoadBillings(reservationId);   // shows the new numbers
                return;
            }
            // ===== end of new code =====

            decimal received = GetPaymentReceived();

            if (received < currentBalance)
            {
                MessageBox.Show(
                    $"The payment is not enough.\n\n" +
                    $"Balance: {currentBalance.ToString(PesoFormat)}\n" +
                    $"Received: {received.ToString(PesoFormat)}\n" +
                    $"Short by: {(currentBalance - received).ToString(PesoFormat)}",
                    "Insufficient Payment", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // ===== Copy everything the receipt needs BEFORE paying =====
            DataGridViewRow row = dgvReservationList.SelectedRows[0];
            ReservationController controller = new ReservationController();

            string reservationNumber = row.Cells["ReservationNumber"].Value.ToString();
            string guestName = row.Cells["GuestName"].Value.ToString();
            string phone = row.Cells["PhoneNumber"].Value?.ToString() ?? "";
            DateTime checkIn = Convert.ToDateTime(row.Cells["CheckInDate"].Value);
            DateTime checkOut = Convert.ToDateTime(row.Cells["CheckOutDate"].Value);
            int nights = Convert.ToInt32(row.Cells["TotalNights"].Value);
            decimal roomTotal = Convert.ToDecimal(row.Cells["TotalPrice"].Value);
            decimal overdue = Convert.ToDecimal(row.Cells["Charges"].Value);
            decimal additional = Convert.ToDecimal(row.Cells["AdditionalCharge"].Value);
            decimal previouslyPaid = Convert.ToDecimal(row.Cells["Paid"].Value);
            decimal paidNow = currentBalance;
            decimal change = received - paidNow;

            List<ReservationRoomModel> rooms = controller.GetReservationRooms(reservationId);
            DataTable fees = controller.GetAdditionalFees(reservationId);
            DataTable transfers = controller.GetRoomTransfers(reservationId);

            string transferText = "";
            foreach (DataRow t in transfers.Rows)
            {
                transferText += $"Old room: {t["OldRooms"]}   New room: {t["NewRooms"]}\n" +
                                $"Reason: {t["Reason"]}\n";
            }

            try
            {
                controller.ProcessBilling(reservationId, received, "Cash");

                MessageBox.Show(
                    $"Payment successful.\n\n" +
                    $"Paid: {paidNow.ToString(PesoFormat)}\n" +
                    $"Change: {change.ToString(PesoFormat)}",
                    "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                using (BillingReceiptForm receipt = new BillingReceiptForm(
                    reservationNumber, guestName, phone, rooms, fees, transferText.TrimEnd(),
                    checkIn, checkOut, nights, roomTotal, overdue, additional,
                    previouslyPaid, paidNow, received, change))
                {
                    receipt.ShowDialog(this);
                }

                GoToCheckOut();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Clear: removes the chosen guest, the details and the payment input
        private void btnClear_Click(object sender, EventArgs e)
        {
            dgvReservationList.ClearSelection();
            dgvReservationList.CurrentCell = null;
            ClearDetails();
        }

        private void GoToCheckOut()
        {
            new frmCheckOut().Show();
            Hide();
        }

        // =====================================================
        //  ADD SERVICE (additional fee for damaged / lost items)
        //  pnlTransfer = the whole Additional Fee popup
        //  pnlPayment  = the payment panel (hidden while the popup is open)
        // =====================================================
        private void SetupFeeControls()
        {
            pnlFeeAdd.Visible = false;
            pnlPayment.Visible = true;

            txtReservationID.ReadOnly = true;
            txtFullName.ReadOnly = true;

            cmbReasons.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbReasons.Items.Clear();
            cmbReasons.Items.AddRange(new object[]
            {
            "Damaged item",
            "Lost item",
            "Missing key card",
            "Stained linen / towel",
            "Other"
            });

            txtAdditionReason.Multiline = true;

            numFeeAmount.DecimalPlaces = 2;
            numFeeAmount.Minimum = 0;
            numFeeAmount.Maximum = 10000000;
        }

        private void btnAddService_Click(object sender, EventArgs e)
        {
            if (currentReservationId == null || dgvReservationList.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a guest first.", "Guest Required",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DataGridViewRow row = dgvReservationList.SelectedRows[0];

            txtReservationID.Text = row.Cells["ReservationNumber"].Value.ToString();
            txtFullName.Text = row.Cells["GuestName"].Value.ToString();
            txtNoOfGuest.Text = row.Cells["NumberOfGuests"].Value.ToString();

            cmbReasons.SelectedIndex = -1;
            txtAdditionReason.Clear();
            numFeeAmount.Value = 0;
            numFeeAmount.Text = "0.00";

            pnlPayment.Visible = false;
            pnlFeeAdd.Visible = true;
            pnlFeeAdd.BringToFront();
        }

        private void ShowFeeList()
        {
            if (currentReservationId == null)
                return;

            DataTable fees = new ReservationController().GetAdditionalFees(currentReservationId.Value);

            pnlFeeList.SuspendLayout();
            pnlFeeList.AutoScrollPosition = new Point(0, 0);
            pnlFeeList.Controls.Clear();

            if (fees.Rows.Count == 0)
            {
                pnlFeeList.Controls.Add(new Label
                {
                    AutoSize = true,
                    Text = "-",
                    Font = new Font("Calibri", 12F),
                    Location = new Point(10, 10)
                });
            }
            else
            {
                BuildFeeRows(pnlFeeList, fees, null, "row");
            }

            pnlFeeList.ResumeLayout();
        }

        // Add button of the popup
        private void btnFeeProcess_Click(object sender, EventArgs e)
        {
            if (currentReservationId == null)
                return;

            if (cmbReasons.SelectedIndex < 0)
            {
                MessageBox.Show("Please select a reason.", "Reason Required",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbReasons.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtAdditionReason.Text))
            {
                MessageBox.Show("Please type the item or the details.", "Details Required",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtAdditionReason.Focus();
                return;
            }

            decimal amount = decimal.TryParse(numFeeAmount.Text, out decimal value) ? value : 0;

            if (amount <= 0)
            {
                MessageBox.Show("The amount must be greater than 0.", "Amount Required",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                numFeeAmount.Focus();
                return;
            }

            string description = $"{cmbReasons.Text}: {txtAdditionReason.Text.Trim()}";

            DialogResult confirm = MessageBox.Show(
                $"Add this fee to {txtFullName.Text}?\n\n{description}\nAmount: {amount.ToString(PesoFormat)}",
                "Confirm Additional Fee", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (confirm != DialogResult.Yes)
                return;

            try
            {
                int reservationId = currentReservationId.Value;

                new ReservationController().AddAdditionalFee(reservationId, description, amount);

                MessageBox.Show("The additional fee was added.", "Added",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                CloseFeePanel();
                LoadBillings(reservationId);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Cancel button of the popup
        private void btnFeeCancel_Click(object sender, EventArgs e)
        {
            CloseFeePanel();
        }

        private void CloseFeePanel()
        {
            pnlFeeAdd.Visible = false;
            pnlPayment.Visible = true;

            txtNoOfGuest.Clear();
            txtReservationID.Clear();
            txtFullName.Clear();
            cmbReasons.SelectedIndex = -1;
            txtAdditionReason.Clear();
            numFeeAmount.Value = 0;
            numFeeAmount.Text = "0.00";
        }

        // =====================================================
        //  HELPERS
        // =====================================================
        private static string EscapeFilter(string text)
        {
            System.Text.StringBuilder sb = new System.Text.StringBuilder();

            foreach (char c in text.Trim())
            {
                switch (c)
                {
                    case '\'':
                        sb.Append("''");
                        break;
                    case '[':
                    case ']':
                    case '%':
                    case '*':
                        sb.Append('[').Append(c).Append(']');
                        break;
                    default:
                        sb.Append(c);
                        break;
                }
            }

            return sb.ToString();
        }

        // =====================================================
        //  NAVIGATION
        // =====================================================
        private void btnLogout_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                "Are you sure you want to log out?",
                "Log Out",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                Hide();
                new frmLogin().Show();
            }
        }

        private void btnDashboard_Click(object sender, EventArgs e)
        {
            new frmFrontDashboard().Show();
            Hide();
        }

        private void btnRoom_Click(object sender, EventArgs e)
        {
            new frmRooms().Show();
            Hide();
        }

        private void btnGuestManagement_Click(object sender, EventArgs e)
        {
            new frmGuestManagement().Show();
            Hide();
        }

        private void btnReservation_Click(object sender, EventArgs e)
        {
            new frmReservation().Show();
            Hide();
        }

        private void btnCheckIn_Click(object sender, EventArgs e)
        {
            new frmCheckIn().Show();
            Hide();
        }

        private void btnCheckOut_Click(object sender, EventArgs e)
        {
            new frmCheckOut().Show();
            Hide();
        }

        private void btnBRecords_Click(object sender, EventArgs e)
        {
            new frmFrontBillingRecord().Show();
            Hide();
        }
    }
}