using HotelReservation.Businesslogic.Controller;
using HotelReservation.Model;
using System.Data;
using System.Text.RegularExpressions;

namespace HotelReservation.UI.FrontDesk
{
    public partial class frmCheckIn : Form
    {
        public frmCheckIn()
        {
            InitializeComponent();
            ScreenFit.Apply(this);
        }

        private const string DateTimeFormat = "MM/dd/yyyy hh:mm tt";
        private const string PesoFormat = "₱#,##0.00";
        private const string StatusAwaiting = "Reserved";

        private DataTable reservations;

        // ===== Transfer room =====
        private int? transferReservationId;
        private DateTime transferCheckIn, transferCheckOut;
        private int transferGuests;
        private string transferOldRooms = "";
        private readonly List<ReservationRoomModel> newRooms = new List<ReservationRoomModel>();

        // ID type -> (clean format, where the dashes go, example)
        private static readonly Dictionary<string, (string Pattern, int[] Groups, string Example)> IdFormats =
            new Dictionary<string, (string, int[], string)>
            {
                ["PhilSys (National ID)"] = (@"^\d{16}$", new[] { 4, 4, 4, 4 }, "1234-5678-9012-3456"),
                ["Driver's License"] = (@"^[A-Z]\d{2}\d{2}\d{6}$", new[] { 3, 2, 6 }, "N01-23-456789"),
                ["Passport"] = (@"^[A-Z]\d{7}[A-Z]$", new[] { 9 }, "P1234567A"),
                ["UMID"] = (@"^\d{12}$", new[] { 4, 7, 1 }, "1234-5678901-2"),
                ["SSS ID"] = (@"^\d{10}$", new[] { 2, 7, 1 }, "12-3456789-0"),
            };

        // Puts the dashes in the saved number (same format as the reservation form)
        private static string FormatId(string idType, string clean)
        {
            if (!IdFormats.TryGetValue(idType, out var rule))
                return clean;

            // Only format a number that has the right length, so a wrong one is shown as it is
            if (clean.Length != rule.Groups.Sum())
                return clean;

            var parts = new List<string>();
            int index = 0;

            foreach (int size in rule.Groups)
            {
                parts.Add(clean.Substring(index, size));
                index += size;
            }

            return string.Join("-", parts);
        }

        private void frmCheckIn_Load(object sender, EventArgs e)
        {
            LoadAwaitingCheckIns();
            SetupTransferControls();
            SetupViewDetails();
        }

        // =====================================================
        //  CHECK-IN LIST
        // =====================================================
        private void LoadAwaitingCheckIns()
        {
            ReservationController controller = new ReservationController();
            reservations = controller.GetReservations();

            // The guests who arrive first are shown first
            reservations.DefaultView.Sort = "CheckInDate ASC";

            // Grid look (set before the data so no empty row appears)
            dgvCheckIn.AllowUserToAddRows = false;
            dgvCheckIn.AllowUserToDeleteRows = false;
            dgvCheckIn.AllowUserToResizeRows = false;
            dgvCheckIn.ReadOnly = true;
            dgvCheckIn.MultiSelect = false;
            dgvCheckIn.RowHeadersVisible = false;
            dgvCheckIn.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvCheckIn.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvCheckIn.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvCheckIn.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;

            dgvCheckIn.DataSource = null;
            dgvCheckIn.AutoGenerateColumns = true;
            dgvCheckIn.DataSource = reservations.DefaultView;

            // Hidden columns (the data is still there for the menu and the details)
            string[] hiddenColumns =
            {
                "ReservationID", "GuestID", "RoomID", "RatePerNight",
                "Status", "TotalPrice", "ValidIDType", "ValidIDNumber"
            };

            foreach (string column in hiddenColumns)
            {
                if (dgvCheckIn.Columns.Contains(column))
                    dgvCheckIn.Columns[column].Visible = false;
            }

            dgvCheckIn.Columns["ReservationNumber"].HeaderText = "Reservation Number";
            dgvCheckIn.Columns["GuestName"].HeaderText = "Guest Name";
            dgvCheckIn.Columns["PhoneNumber"].HeaderText = "Phone Number";
            dgvCheckIn.Columns["PhoneNumber"].DisplayIndex = dgvCheckIn.Columns["GuestName"].DisplayIndex + 1;
            dgvCheckIn.Columns["RoomNumber"].HeaderText = "Room Number";
            dgvCheckIn.Columns["RoomTypeName"].HeaderText = "Room Type";
            dgvCheckIn.Columns["NumberOfGuests"].HeaderText = "No. of Guest(s)";
            dgvCheckIn.Columns["NumberOfGuests"].DisplayIndex = dgvCheckIn.Columns["RoomTypeName"].DisplayIndex + 1;
            dgvCheckIn.Columns["CheckInDate"].HeaderText = "Check-In Date";
            dgvCheckIn.Columns["CheckOutDate"].HeaderText = "Check-Out Date";
            dgvCheckIn.Columns["TotalNights"].HeaderText = "Total Night(s)";

            dgvCheckIn.Columns["CheckInDate"].DefaultCellStyle.Format = DateTimeFormat;
            dgvCheckIn.Columns["CheckOutDate"].DefaultCellStyle.Format = DateTimeFormat;

            ApplyCheckInFilter();

            dgvCheckIn.ClearSelection();
        }

        // Phone number format
        private void dgvCheckIn_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (dgvCheckIn.Columns[e.ColumnIndex].Name == "PhoneNumber"
                && e.Value != null)
            {
                e.Value = "(+63) " + e.Value.ToString();
                e.FormattingApplied = true;
            }
        }

        // Shows only Reserved, and also applies the search text
        private void ApplyCheckInFilter()
        {
            if (reservations == null)
                return;

            string filter = $"Status = '{StatusAwaiting}'";

            string search = EscapeFilter(txtSearch.Text);

            if (!string.IsNullOrWhiteSpace(txtSearch.Text))
            {
                filter += " AND (" +
                          $"ReservationNumber LIKE '%{search}%' OR " +
                          $"GuestName LIKE '%{search}%' OR " +
                          $"PhoneNumber LIKE '%{search}%' OR " +
                          $"Convert(RoomNumber, 'System.String') LIKE '%{search}%' OR " +
                          $"Convert(NumberOfGuests, 'System.String') LIKE '%{search}%' OR " +
                          $"RoomTypeName LIKE '%{search}%')";
            }

            reservations.DefaultView.RowFilter = filter;

            int total = reservations.Select($"Status = '{StatusAwaiting}'").Length;
            lblAwaitingCount.Text = total.ToString();
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            ApplyCheckInFilter();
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
        private void dgvCheckIn_CellMouseDown(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (e.Button != MouseButtons.Right || e.RowIndex < 0)
                return;

            dgvCheckIn.ClearSelection();
            dgvCheckIn.Rows[e.RowIndex].Selected = true;

            if (e.ColumnIndex >= 0)
                dgvCheckIn.CurrentCell = dgvCheckIn.Rows[e.RowIndex].Cells[e.ColumnIndex];

            contextMenuStrip1.Show(Cursor.Position);
        }

        // =====================================================
        //  VIEW DETAILS (shows the valid ID and checks its format)
        //  pnlViewDetails = the "Reservation Detail" panel
        // =====================================================
        private void SetupViewDetails()
        {
            pnlViewDetails.Visible = false;

            txtVdReservationID.ReadOnly = true;
            txtVdFullName.ReadOnly = true;
            txtVdNumberOfGuest.ReadOnly = true;
            txtVdValidID.ReadOnly = true;
            txtVdReferenceNo.ReadOnly = true;
            txtVdReferenceNo.Enabled = true;

            lblVdIdStatus.Text = "";
            pnlVdRooms.AutoScroll = true;
        }

        private void viewDetailsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (dgvCheckIn.CurrentRow == null)
                return;

            DataGridViewRow row = dgvCheckIn.CurrentRow;
            int reservationId = Convert.ToInt32(row.Cells["ReservationID"].Value);

            txtVdReservationID.Text = row.Cells["ReservationNumber"].Value.ToString();
            txtVdFullName.Text = row.Cells["GuestName"].Value.ToString();
            txtVdNumberOfGuest.Text = row.Cells["NumberOfGuests"].Value.ToString();

            string idType = row.Cells["ValidIDType"].Value?.ToString() ?? "";
            string idNumber = (row.Cells["ValidIDNumber"].Value?.ToString() ?? "")
                .Replace("-", "").Replace(" ", "").ToUpperInvariant();

            txtVdValidID.Text = idType == "" ? "-" : idType;
            txtVdReferenceNo.Text = idNumber == "" ? "-" : FormatId(idType, idNumber);

            ShowIdFormatResult(idType, idNumber);

            BuildRoomRows(pnlVdRooms, new ReservationController().GetReservationRooms(reservationId));

            pnlViewDetails.Visible = true;
            pnlViewDetails.BringToFront();
        }

        // Format check of the saved ID
        private void ShowIdFormatResult(string idType, string idNumber)
        {
            if (idType == "" || idNumber == "")
            {
                lblVdIdStatus.ForeColor = Color.DimGray;
                lblVdIdStatus.Text = "No ID on file.";
                return;
            }

            if (!IdFormats.TryGetValue(idType, out var rule))
            {
                lblVdIdStatus.ForeColor = Color.DimGray;
                lblVdIdStatus.Text = "Format not checked for this ID type.";
                return;
            }

            if (Regex.IsMatch(idNumber, rule.Pattern))
            {
                lblVdIdStatus.ForeColor = Color.Green;
                lblVdIdStatus.Text = "Valid format";
            }
            else
            {
                lblVdIdStatus.ForeColor = Color.Crimson;
                lblVdIdStatus.Text = "Invalid format. Expected: " + rule.Example;
            }
        }

        private void btnViewCancel_Click(object sender, EventArgs e)
        {
            CloseViewDetails();
        }

        private void CloseViewDetails()
        {
            pnlViewDetails.Visible = false;

            txtVdReservationID.Clear();
            txtVdFullName.Clear();
            txtVdNumberOfGuest.Clear();
            txtVdValidID.Clear();
            txtVdReferenceNo.Clear();
            lblVdIdStatus.Text = "";
            pnlVdRooms.Controls.Clear();
        }

        // =====================================================
        //  PROCESS CHECK-IN
        // =====================================================
        private void processCheckInToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (dgvCheckIn.CurrentRow == null)
                return;

            DataGridViewRow row = dgvCheckIn.CurrentRow;

            int reservationId = Convert.ToInt32(row.Cells["ReservationID"].Value);
            string number = row.Cells["ReservationNumber"].Value.ToString();
            string guest = row.Cells["GuestName"].Value.ToString();
            string room = row.Cells["RoomNumber"].Value.ToString();
            string guests = row.Cells["NumberOfGuests"].Value.ToString();
            DateTime arrival = Convert.ToDateTime(row.Cells["CheckInDate"].Value);

            // Cannot check in before the reservation's check-in date
            if (arrival.Date > DateTime.Today)
            {
                MessageBox.Show(
                    $"{guest} cannot be checked in yet.\n\n" +
                    $"Check-in date: {arrival:MM/dd/yyyy}\n" +
                    $"Today: {DateTime.Today:MM/dd/yyyy}\n\n" +
                    "Check-in is only allowed on the check-in date.",
                    "Too Early", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string message =
                $"Check in {guest}?\n\n" +
                $"Reservation: {number}\n" +
                $"Room: {room}\n" +
                $"No. of Guest(s): {guests}\n" +
                $"Check-Out: {Convert.ToDateTime(row.Cells["CheckOutDate"].Value).ToString(DateTimeFormat)}";

            DialogResult confirm = MessageBox.Show(message, "Confirm Check-In",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (confirm != DialogResult.Yes)
                return;

            try
            {
                ReservationController controller = new ReservationController();
                controller.CheckInReservation(reservationId);

                MessageBox.Show($"{guest} is now checked in to room {room}.", "Check-In Successful",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                LoadAwaitingCheckIns();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // =====================================================
        //  CANCEL RESERVATION
        // =====================================================
        private void cancelToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (dgvCheckIn.CurrentRow == null)
                return;

            DataGridViewRow row = dgvCheckIn.CurrentRow;

            int reservationId = Convert.ToInt32(row.Cells["ReservationID"].Value);
            string number = row.Cells["ReservationNumber"].Value.ToString();
            string guest = row.Cells["GuestName"].Value.ToString();

            DialogResult confirm = MessageBox.Show(
                $"Cancel reservation {number} of {guest}?\n\nThe room will be available again.",
                "Cancel Reservation",
                MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (confirm != DialogResult.Yes)
                return;

            try
            {
                ReservationController controller = new ReservationController();
                controller.CancelReservation(reservationId);

                MessageBox.Show("The reservation was cancelled.", "Cancelled",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                LoadAwaitingCheckIns();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // =====================================================
        //  TRANSFER ROOM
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

            cboReason.DropDownStyle = ComboBoxStyle.DropDownList;
            cboReason.Items.Clear();
            cboReason.Items.AddRange(new object[]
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
            if (dgvCheckIn.CurrentRow == null)
                return;

            DataGridViewRow row = dgvCheckIn.CurrentRow;

            transferReservationId = Convert.ToInt32(row.Cells["ReservationID"].Value);
            transferCheckIn = Convert.ToDateTime(row.Cells["CheckInDate"].Value);
            transferCheckOut = Convert.ToDateTime(row.Cells["CheckOutDate"].Value);
            transferGuests = Convert.ToInt32(row.Cells["NumberOfGuests"].Value);
            transferOldRooms = row.Cells["RoomNumber"].Value.ToString();

            txtReservationID.Text = row.Cells["ReservationNumber"].Value.ToString();
            txtFullName.Text = row.Cells["GuestName"].Value.ToString();
            txtNumberOfGuest.Text = transferGuests.ToString();

            ResetTransferSelection();
            txtRoom.Text = transferOldRooms;      // show the old rooms before choosing new ones
            txtRoom.ForeColor = Color.Gray;

            cboReason.SelectedIndex = -1;
            txtOther.Clear();
            txtOther.Visible = false;

            pnlTransfer.Visible = true;
            pnlTransfer.BringToFront();
        }

        // "Other" shows the text box
        private void cmbReason_SelectedIndexChanged(object sender, EventArgs e)
        {
            bool other = cboReason.Text == "Other";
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

        // Opens the list of free rooms for the same dates
        private void btnRoomSelect_Click(object sender, EventArgs e)
        {
            if (transferReservationId == null)
                return;

            SetupRoomListGrid();   // before the data, so the rows get the right height

            ReservationController controller = new ReservationController();
            dgvRoomList.DataSource =
                controller.GetAvailableRoomsForStay(transferCheckIn, transferCheckOut);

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
                MessageBox.Show("No other room is available on those dates.",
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

            if (cboReason.SelectedIndex < 0)
            {
                MessageBox.Show("Please select a reason.", "Reason Required",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cboReason.Focus();
                return;
            }

            string reason = cboReason.Text;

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
                $"Reason: {reason}",
                "Confirm Transfer", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (confirm != DialogResult.Yes)
                return;

            try
            {
                ReservationController controller = new ReservationController();
                controller.TransferRooms(
                    transferReservationId.Value,
                    newRooms.Select(r => r.RoomID).ToList(),
                    reason);

                MessageBox.Show($"The guest was transferred to room {newNos}.", "Transfer Successful",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                CloseTransferPanel();
                LoadAwaitingCheckIns();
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
            cboReason.SelectedIndex = -1;
            txtOther.Clear();
            txtOther.Visible = false;

            ResetTransferSelection();
        }

        // One row per room: name + price, description below
        // (used by the transfer panel and by the view details panel)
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

        private void btnCheckOut_Click(object sender, EventArgs e)
        {
            frmCheckOut formCheckOut = new frmCheckOut();
            formCheckOut.Show();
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
    }
}