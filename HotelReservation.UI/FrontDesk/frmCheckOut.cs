using HotelReservation.Businesslogic.Controller;
using HotelReservation.Model;
using System.Data;

namespace HotelReservation.UI.FrontDesk
{
    public partial class frmCheckOut : Form
    {
        public frmCheckOut()
        {
            InitializeComponent();
            ScreenFit.Apply(this);
        }

        private const string DateTimeFormat = "MM/dd/yyyy hh:mm tt";
        private const string PesoFormat = "₱#,##0.00";

        private DataTable checkOuts;

        // ===== Transfer room =====
        private int? transferReservationId;
        private DateTime transferCheckOut;
        private int transferGuests;
        private string transferOldRooms = "";
        private readonly List<ReservationRoomModel> newRooms = new List<ReservationRoomModel>();

        private void frmCheckOut_Load(object sender, EventArgs e)
        {
            LoadCheckOuts();
            SetupTransferControls();
            DueWarning.Show(this, checkOuts);   // popup for guests who must pay and leave
        }

        // =====================================================
        //  CHECK-OUT LIST
        // =====================================================
        private void LoadCheckOuts()
        {
            ReservationController controller = new ReservationController();
            checkOuts = controller.GetCheckOuts();

            // Grid look (set before the data so no empty row appears)
            dgvCheckOut.AllowUserToAddRows = false;
            dgvCheckOut.AllowUserToDeleteRows = false;
            dgvCheckOut.AllowUserToResizeRows = false;
            dgvCheckOut.ReadOnly = true;
            dgvCheckOut.MultiSelect = false;
            dgvCheckOut.RowHeadersVisible = false;
            dgvCheckOut.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvCheckOut.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvCheckOut.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvCheckOut.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;

            dgvCheckOut.DataSource = null;
            dgvCheckOut.AutoGenerateColumns = true;
            dgvCheckOut.DataSource = checkOuts.DefaultView;

            // Hidden columns (the data is still there for the menu)
            dgvCheckOut.Columns["ReservationID"].Visible = false;
            dgvCheckOut.Columns["TotalPrice"].Visible = false;
            dgvCheckOut.Columns["CheckedInAt"].Visible = false;
            dgvCheckOut.Columns["PaymentDueDate"].Visible = false;
            dgvCheckOut.Columns["MustLeave"].Visible = false;
            dgvCheckOut.Columns["NextCheckInDate"].Visible = false;


            dgvCheckOut.Columns["ReservationNumber"].HeaderText = "Reservation Number";
            dgvCheckOut.Columns["GuestName"].HeaderText = "Guest Name";
            dgvCheckOut.Columns["PhoneNumber"].HeaderText = "Phone Number";
            dgvCheckOut.Columns["RoomNumber"].HeaderText = "Room Number";
            dgvCheckOut.Columns["RoomTypeName"].HeaderText = "Room Type";
            dgvCheckOut.Columns["NumberOfGuests"].HeaderText = "No. of Guest(s)";
            dgvCheckOut.Columns["AdditionalCharge"].HeaderText = "Additional Fee";
            dgvCheckOut.Columns["CheckInDate"].HeaderText = "Check-In Date";
            dgvCheckOut.Columns["CheckOutDate"].HeaderText = "Check-Out Date";
            dgvCheckOut.Columns["TotalNights"].HeaderText = "Total Night(s)";
            dgvCheckOut.Columns["Charges"].HeaderText = "Overdue Charge";
            dgvCheckOut.Columns["Paid"].HeaderText = "Paid";
            dgvCheckOut.Columns["Balance"].HeaderText = "Balance";
            dgvCheckOut.Columns["Status"].HeaderText = "Status";

            dgvCheckOut.Columns["AdditionalCharge"].DefaultCellStyle.Format = PesoFormat;
            dgvCheckOut.Columns["CheckInDate"].DefaultCellStyle.Format = DateTimeFormat;
            dgvCheckOut.Columns["CheckOutDate"].DefaultCellStyle.Format = DateTimeFormat;
            dgvCheckOut.Columns["Charges"].DefaultCellStyle.Format = PesoFormat;
            dgvCheckOut.Columns["Paid"].DefaultCellStyle.Format = PesoFormat;
            dgvCheckOut.Columns["Balance"].DefaultCellStyle.Format = PesoFormat;

            ApplyCheckOutFilter();

            // Red rows = must pay and leave now
            foreach (DataGridViewRow gridRow in dgvCheckOut.Rows)
            {
                if (Convert.ToInt32(gridRow.Cells["MustLeave"].Value) == 1)
                    gridRow.DefaultCellStyle.BackColor = Color.MistyRose;
            }

            dgvCheckOut.ClearSelection();
        }

        private void ApplyCheckOutFilter()
        {
            if (checkOuts == null)
                return;

            string search = EscapeFilter(txtSearch.Text);

            checkOuts.DefaultView.RowFilter = string.IsNullOrWhiteSpace(txtSearch.Text)
                ? ""
                : $"ReservationNumber LIKE '%{search}%' OR " +
                  $"GuestName LIKE '%{search}%' OR " +
                  $"PhoneNumber LIKE '%{search}%' OR " +
                  $"Convert(RoomNumber, 'System.String') LIKE '%{search}%' OR " +
                  $"RoomTypeName LIKE '%{search}%'";

            lblPendingCheckOut.Text = checkOuts.Rows.Count.ToString();
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            ApplyCheckOutFilter();
        }

        // Makes the search text safe for DataView.RowFilter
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
        //  RIGHT-CLICK MENU
        // =====================================================
        private void dgvCheckOut_CellMouseDown(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (e.Button != MouseButtons.Right || e.RowIndex < 0)
                return;

            dgvCheckOut.ClearSelection();
            dgvCheckOut.Rows[e.RowIndex].Selected = true;

            if (e.ColumnIndex >= 0)
                dgvCheckOut.CurrentCell = dgvCheckOut.Rows[e.RowIndex].Cells[e.ColumnIndex];

            decimal balance = Convert.ToDecimal(dgvCheckOut.Rows[e.RowIndex].Cells["Balance"].Value);

            // No balance = already paid, so no more room transfer
            transferRoomToolStripMenuItem.Visible = balance > 0;

            contextMenuStrip1.Show(Cursor.Position);
        }

        // =====================================================
        //  PROCESS CHECK-OUT
        // =====================================================
        private void processCheckOutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (dgvCheckOut.CurrentRow == null)
                return;

            DataGridViewRow row = dgvCheckOut.CurrentRow;

            int reservationId = Convert.ToInt32(row.Cells["ReservationID"].Value);
            string number = row.Cells["ReservationNumber"].Value.ToString();
            string guest = row.Cells["GuestName"].Value.ToString();
            string room = row.Cells["RoomNumber"].Value.ToString();
            decimal balance = Convert.ToDecimal(row.Cells["Balance"].Value);

            if (balance > 0)
            {
                MessageBox.Show(
                    $"{guest} still has a balance of {balance.ToString(PesoFormat)}.\n\n" +
                    "Please process the billing first.",
                    "Balance Not Paid", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult confirm = MessageBox.Show(
                $"Check out {guest}?\n\nReservation: {number}\nRoom: {room}",
                "Confirm Check-Out",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (confirm != DialogResult.Yes)
                return;

            try
            {
                new ReservationController().CheckOutReservation(reservationId);

                // The receipt was already shown at billing, so only a thank-you here
                MessageBox.Show(
                    $"Thank you, {guest}!\n\n" +
                    $"Room {room} is now checked out.\n" +
                    "We hope to see you again at Highlands Hotel. Come again!",
                    "Check-Out Successful", MessageBoxButtons.OK, MessageBoxIcon.Information);

                LoadCheckOuts();   // the guest leaves this list
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        // Phone number format
        private void dgvCheckIn_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (dgvCheckOut.Columns[e.ColumnIndex].Name == "PhoneNumber"
                && e.Value != null)
            {
                e.Value = "(+63) " + e.Value.ToString();
                e.FormattingApplied = true;
            }
        }

        // =====================================================
        //  TRANSFER ROOM (guest is already checked in)
        // =====================================================
        private void SetupTransferControls()
        {
            pnlTransfer.Visible = false;
            pnlTransferRoomList.Visible = false;

            txtReservationID.ReadOnly = true;
            txtFullName.ReadOnly = true;
            txtNumberOfGuest.ReadOnly = true;
            txtRoom.ReadOnly = true;     // old room(s), then the new room(s) after choosing

            txtOther.Visible = false;
            txtOther.Multiline = true;

            cmbReason.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbReason.Items.Clear();
            cmbReason.Items.AddRange(new object[]
            {
                "Guest request",
                "Room not clean",
                "Aircon / TV not working",
                "Noise complaint",
                "Room under maintenance",
                "Other"
            });

            pnlInclusionTransfer.AutoScroll = true;
        }

        private void transferRoomToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (dgvCheckOut.CurrentRow == null)
                return;

            DataGridViewRow row = dgvCheckOut.CurrentRow;

            int reservationId = Convert.ToInt32(row.Cells["ReservationID"].Value);
            transferReservationId = reservationId;
            transferCheckOut = Convert.ToDateTime(row.Cells["CheckOutDate"].Value);
            transferOldRooms = row.Cells["RoomNumber"].Value.ToString();

            // The number of guests is not in the check-out list, so read it from the reservations
            DataRow[] found = new ReservationController().GetReservations()
                .Select($"ReservationID = {reservationId}");
            transferGuests = found.Length > 0 ? Convert.ToInt32(found[0]["NumberOfGuests"]) : 1;

            txtReservationID.Text = row.Cells["ReservationNumber"].Value.ToString();
            txtFullName.Text = row.Cells["GuestName"].Value.ToString();
            txtNumberOfGuest.Text = transferGuests.ToString();

            ResetTransferSelection();
            txtRoom.Text = transferOldRooms;      // show the old rooms before choosing new ones
            txtRoom.ForeColor = Color.Gray;

            cmbReason.SelectedIndex = -1;
            txtOther.Clear();
            txtOther.Visible = false;

            pnlTransfer.Visible = true;
            pnlTransfer.BringToFront();
        }

        // "Other" shows the text box
        private void cmbReason_SelectedIndexChanged(object sender, EventArgs e)
        {
            bool other = cmbReason.Text == "Other";
            txtOther.Visible = other;

            if (other)
                txtOther.Focus();
            else
                txtOther.Clear();
        }

        // Same look for the room list everywhere (small font, fixed row height, no empty row)
        private void SetupRoomListGrid()
        {
            dgvRoomList.AllowUserToAddRows = false;
            dgvRoomList.AllowUserToDeleteRows = false;
            dgvRoomList.AllowUserToResizeRows = false;
            dgvRoomList.ReadOnly = true;
            dgvRoomList.MultiSelect = true;   // Ctrl+Click / Shift+Click
            dgvRoomList.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvRoomList.RowHeadersVisible = false;

            dgvRoomList.DefaultCellStyle.Font = new Font("Segoe UI", 9F);
            dgvRoomList.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            dgvRoomList.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvRoomList.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.None;
            dgvRoomList.RowTemplate.Height = 28;
            dgvRoomList.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        // Opens the list of rooms that are free from now until check-out
        private void btnRoomSelect_Click(object sender, EventArgs e)
        {
            if (transferReservationId == null)
                return;

            // An overdue guest is looked at until the end of today
            DateTime from = DateTime.Now;
            DateTime to = transferCheckOut > from ? transferCheckOut : from.Date.AddDays(1);

            SetupRoomListGrid();   // before the data, so the rows get the right height

            ReservationController controller = new ReservationController();
            dgvRoomList.DataSource = controller.GetAvailableRoomsForStay(from, to);

            dgvRoomList.Columns["RoomID"].Visible = false;
            dgvRoomList.Columns["Description"].Visible = false;
            dgvRoomList.Columns["Status"].Visible = false;

            dgvRoomList.Columns["RoomNumber"].HeaderText = "Room Number";
            dgvRoomList.Columns["RoomTypeName"].HeaderText = "Room Type";
            dgvRoomList.Columns["NumberOfBeds"].HeaderText = "No. of Beds";
            dgvRoomList.Columns["NumberOfPersons"].HeaderText = "Maximum Guest";
            dgvRoomList.Columns["PricePerNight"].HeaderText = "Price/Night";
            dgvRoomList.Columns["PricePerNight"].DefaultCellStyle.Format = PesoFormat;

            txtSearchRoom.Clear();

            if (dgvRoomList.Rows.Count == 0)
            {
                MessageBox.Show("No other room is available until the check-out date.",
                    "No Room Available", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            // Re-highlight what was chosen before
            dgvRoomList.ClearSelection();
            foreach (DataGridViewRow r in dgvRoomList.Rows)
            {
                int id = Convert.ToInt32(r.Cells["RoomID"].Value);
                if (newRooms.Any(n => n.RoomID == id))
                    r.Selected = true;
            }

            if (newRooms.Count == 0)
                dgvRoomList.CurrentCell = null;

            pnlTransferRoomList.Visible = true;
            pnlTransferRoomList.BringToFront();
        }

        private void txtSearchRoom_TextChanged(object sender, EventArgs e)
        {
            if (dgvRoomList.DataSource is not DataTable dt)
                return;

            string search = EscapeFilter(txtSearchRoom.Text);

            dt.DefaultView.RowFilter =
                $"Convert(RoomNumber, 'System.String') LIKE '%{search}%' OR " +
                $"RoomTypeName LIKE '%{search}%'";
        }

        // The highlighted rooms replace the old rooms in the text box and fill the description panel
        private void btnRoomListSelect_Click(object sender, EventArgs e)
        {
            if (dgvRoomList.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select at least one room.", "Room Required",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            List<ReservationRoomModel> picked = dgvRoomList.SelectedRows
                .Cast<DataGridViewRow>()
                .OrderBy(r => r.Index)
                .Select(r => new ReservationRoomModel
                {
                    RoomID = Convert.ToInt32(r.Cells["RoomID"].Value),
                    RoomNumber = r.Cells["RoomNumber"].Value.ToString(),
                    RoomTypeName = r.Cells["RoomTypeName"].Value.ToString(),
                    RatePerNight = Convert.ToDecimal(r.Cells["PricePerNight"].Value),
                    MaxPersons = Convert.ToInt32(r.Cells["NumberOfPersons"].Value),
                    Description = r.Cells["Description"].Value?.ToString() ?? ""
                })
                .ToList();

            int capacity = picked.Sum(r => r.MaxPersons);

            if (capacity < transferGuests)
            {
                MessageBox.Show(
                    $"The selected room(s) can only hold {capacity} guest(s), but there are {transferGuests} guests.\nPlease select more rooms.",
                    "Not Enough Capacity", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            newRooms.Clear();
            newRooms.AddRange(picked);

            txtRoom.Text = string.Join(", ", newRooms.Select(r => r.RoomNumber));
            txtRoom.ForeColor = Color.Black;
            BuildRoomRows(pnlInclusionTransfer, newRooms);
            pnlTransferRoomList.Visible = false;
        }

        private void btnTransfer_Click(object sender, EventArgs e)
        {
            if (transferReservationId == null)
                return;

            if (newRooms.Count == 0)
            {
                MessageBox.Show("Please select the new room.", "Room Required",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (cmbReason.SelectedIndex < 0)
            {
                MessageBox.Show("Please select a reason.", "Reason Required",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbReason.Focus();
                return;
            }

            string reason = cmbReason.Text;

            if (reason == "Other")
            {
                if (string.IsNullOrWhiteSpace(txtOther.Text))
                {
                    MessageBox.Show("Please type the reason.", "Reason Required",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtOther.Focus();
                    return;
                }

                reason = "Other: " + txtOther.Text.Trim();
            }

            string newNos = string.Join(", ", newRooms.Select(r => r.RoomNumber));

            DialogResult confirm = MessageBox.Show(
                $"Transfer {txtFullName.Text} ({txtReservationID.Text})?\n\n" +
                $"From: {transferOldRooms}\n" +
                $"To: {newNos}\n" +
                $"New rate per night: {newRooms.Sum(r => r.RatePerNight).ToString(PesoFormat)}\n" +
                $"Reason: {reason}\n\n" +
                "Nights already stayed stay at the old rate. The remaining nights use the new rate.",
                "Confirm Transfer", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (confirm != DialogResult.Yes)
                return;

            try
            {
                ReservationController controller = new ReservationController();
                controller.TransferCheckedInRooms(
                    transferReservationId.Value,
                    newRooms.Select(r => r.RoomID).ToList(),
                    reason);

                MessageBox.Show($"The guest was transferred to room {newNos}.", "Transfer Successful",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                CloseTransferPanel();
                LoadCheckOuts();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Cancel: clears everything and closes
        private void btnCancel_Click(object sender, EventArgs e)
        {
            CloseTransferPanel();
        }

        // Clears the chosen new rooms (the text box is set by the caller)
        private void ResetTransferSelection()
        {
            newRooms.Clear();
            BuildRoomRows(pnlInclusionTransfer, newRooms);
        }

        private void CloseTransferPanel()
        {
            pnlTransfer.Visible = false;
            pnlTransferRoomList.Visible = false;

            transferReservationId = null;
            transferOldRooms = "";

            txtReservationID.Clear();
            txtFullName.Clear();
            txtNumberOfGuest.Clear();
            txtRoom.Clear();
            txtSearchRoom.Clear();
            cmbReason.SelectedIndex = -1;
            txtOther.Clear();
            txtOther.Visible = false;

            ResetTransferSelection();
        }

        // One row per room: name + price, description below
        private void BuildRoomRows(Panel panel, List<ReservationRoomModel> rooms)
        {
            panel.SuspendLayout();
            panel.AutoScrollPosition = new Point(0, 0);
            panel.Controls.Clear();

            Font font = new Font("Calibri", 12F);
            Font boldFont = new Font("Calibri", 12F, FontStyle.Bold);

            const int pad = 10;
            const int priceWidth = 150;

            if (rooms.Count == 0)
            {
                panel.Controls.Add(new Label
                {
                    AutoSize = true,
                    Text = "-",
                    Font = font,
                    Location = new Point(pad, pad)
                });

                panel.ResumeLayout();
                return;
            }

            int usableWidth = panel.ClientSize.Width - SystemInformation.VerticalScrollBarWidth;
            int priceLeft = usableWidth - priceWidth - pad;
            int descWidth = priceLeft - pad * 2;
            int y = pad;

            foreach (ReservationRoomModel room in rooms)
            {
                string description = string.IsNullOrWhiteSpace(room.Description)
                    ? "No description."
                    : room.Description;

                Label lblTitle = new Label
                {
                    AutoSize = false,
                    Font = boldFont,
                    Width = descWidth,
                    Height = 26,
                    TextAlign = ContentAlignment.MiddleLeft,
                    Location = new Point(pad, y),
                    Text = $"Room {room.RoomNumber} ({room.RoomTypeName})"
                };

                Label lblPrice = new Label
                {
                    AutoSize = false,
                    Font = boldFont,
                    Width = priceWidth,
                    Height = 26,
                    TextAlign = ContentAlignment.MiddleCenter,
                    Location = new Point(priceLeft, y),
                    Text = room.RatePerNight.ToString(PesoFormat)
                };

                Label lblDesc = new Label
                {
                    AutoSize = true,
                    Font = font,
                    MaximumSize = new Size(descWidth, 0),
                    Location = new Point(pad, y + 28),
                    Text = description
                };

                panel.Controls.Add(lblTitle);
                panel.Controls.Add(lblPrice);
                panel.Controls.Add(lblDesc);

                y += 28 + lblDesc.GetPreferredSize(new Size(descWidth, 0)).Height + 8;

                panel.Controls.Add(new Label
                {
                    AutoSize = false,
                    BorderStyle = BorderStyle.Fixed3D,
                    Height = 2,
                    Width = usableWidth - pad * 2,
                    Location = new Point(pad, y)
                });

                y += 12;
            }

            panel.ResumeLayout();
        }

        // =====================================================
        //  NAVIGATION
        // =====================================================
        private void btnDashboard_Click(object sender, EventArgs e)
        {
            frmFrontDashboard formFrontDashboard = new frmFrontDashboard();
            formFrontDashboard.Show();
            this.Hide();
        }

        private void btnRoom_Click(object sender, EventArgs e)
        {
            frmRooms formRooms = new frmRooms();
            formRooms.Show();
            this.Hide();
        }

        private void btnReservation_Click(object sender, EventArgs e)
        {
            frmReservation formReservation = new frmReservation();
            formReservation.Show();
            this.Hide();
        }

        private void btnGuestManagement_Click(object sender, EventArgs e)
        {
            frmGuestManagement formGuestManagement = new frmGuestManagement();
            formGuestManagement.Show();
            this.Hide();
        }

        private void btnBilling_Click(object sender, EventArgs e)
        {
            frmBilling formBillingPayment = new frmBilling();
            formBillingPayment.Show();
            this.Hide();
        }

        private void btnRecords_Click(object sender, EventArgs e)
        {
            frmFrontBillingRecord formFrontBillingRecord = new frmFrontBillingRecord();
            formFrontBillingRecord.Show();
            this.Hide();
        }

        private void btnCheckIn_Click(object sender, EventArgs e)
        {
            frmCheckIn frontCheckIn = new frmCheckIn();
            frontCheckIn.Show();
            this.Hide();
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                "Are you sure you want to log out?",
                "Log Out",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                this.Hide();
                frmLogin login = new frmLogin();
                login.Show();
            }
        }
    }
}