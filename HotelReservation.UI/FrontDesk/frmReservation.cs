using HotelReservation.Businesslogic.Controller;
using HotelReservation.Model;
using System.Data;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.RegularExpressions;

namespace HotelReservation.UI.FrontDesk
{
    public partial class frmReservation : Form
    {
        // ===== Constants =====
        private const int CheckInHour = 13;    // 1:00 PM
        private const int CheckOutHour = 12;   // 12:00 PM
        private const string DateTimeFormat = "MM/dd/yyyy hh:mm tt";
        private const string PesoFormat = "₱#,##0.00";
        private const decimal DownpaymentRate = 0.50m;   // downpayment = 50% of the total
        private int? editingReservationId; // ===== Edit mode =====

        // ===== Valid ID rules =====
        // Pattern = clean format (no dashes), Groups = where the dashes go,
        // Example = placeholder and hint, DigitsOnly = letters are blocked
        private static readonly Dictionary<string, (string Pattern, int[] Groups, string Example, bool DigitsOnly)> IdRules =
            new Dictionary<string, (string, int[], string, bool)>
            {
                ["PhilSys (National ID)"] = (@"^\d{16}$", new[] { 4, 4, 4, 4 }, "1234-5678-9012-3456", true),
                ["Driver's License"] = (@"^[A-Z]\d{2}\d{2}\d{6}$", new[] { 3, 2, 6 }, "N01-23-456789", false),
                ["Passport"] = (@"^[A-Z]\d{7}[A-Z]$", new[] { 9 }, "P1234567A", false),
                ["UMID"] = (@"^\d{12}$", new[] { 4, 7, 1 }, "1234-5678901-2", true),
                ["SSS ID"] = (@"^\d{10}$", new[] { 2, 7, 1 }, "12-3456789-0", true),
            };

        private bool formattingId;   // stops TextChanged from running itself

        // Placeholder (cue banner) for a TextBox
        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        private static extern IntPtr SendMessage(IntPtr hWnd, int msg, IntPtr wParam, string lParam);
        private const int EM_SETCUEBANNER = 0x1501;

        // ===== Selected values =====
        private int? selectedGuestId;
        private DateTime? checkInDate;
        private DateTime? checkOutDate;

        // ===== Selected rooms (one reservation can have many rooms) =====
        private readonly List<ReservationRoomModel> selectedRooms = new List<ReservationRoomModel>();

        private int SelectedCapacity => selectedRooms.Sum(r => r.MaxPersons);
        private decimal SelectedRatePerNight => selectedRooms.Sum(r => r.RatePerNight);

        private bool loadingRooms;   // true while the room list is being rebuilt

        // ===== Downpayment =====
        private int? downpaymentReservationId;
        private decimal downpaymentAmount;

        public frmReservation()
        {
            InitializeComponent();
            ScreenFit.Apply(this);
        }

        private void frmReservation_Load(object sender, EventArgs e)
        {
            LoadGuests();
            LoadReservations();

            pnlReservationDetails.Visible = false;
            pnlGuestList.Visible = false;
            pnlDownpayment.Visible = false;

            // Can only select today and future dates
            monthCalendarCheckIn.MinDate = DateTime.Today;
            monthCalendarCheckOut.MinDate = DateTime.Today.AddDays(1);

            // Number of guests cannot be 0
            numberOfGuest.Minimum = 1;
            numberOfGuest.Value = 1;

            // Room No. only displays the chosen rooms
            txtRoomNo.ReadOnly = true;

            // Room list is always visible under Room No.
            pnlRoomList.Visible = true;

            // Room Description panel: vertical scroll
            pnlInclusion.AutoScroll = true;
            BuildRoomDescriptionRows();

            SetupDownpaymentControls();
            SetupValidId();
        }

        // =====================================================
        //  VALID ID (confirms that the guest is the one reserving)
        //  cmbValidID = ID type, lblReference + txtReferenceNo = ID number
        // =====================================================
        private void SetupValidId()
        {
            cmbValidID.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbValidID.Items.Clear();
            cmbValidID.Items.AddRange(IdRules.Keys.Cast<object>().ToArray());
            cmbValidID.SelectedIndex = -1;

            txtReferenceNo.MaxLength = 20;   // the longest formatted ID is 19 characters

            // Hooked here, so nothing needs to be hooked in the designer
            cmbValidID.SelectedIndexChanged -= cmbValidID_SelectedIndexChanged;
            cmbValidID.SelectedIndexChanged += cmbValidID_SelectedIndexChanged;

            txtReferenceNo.KeyPress -= txtReferenceNo_KeyPress;
            txtReferenceNo.KeyPress += txtReferenceNo_KeyPress;

            txtReferenceNo.TextChanged -= txtReferenceNo_TextChanged;
            txtReferenceNo.TextChanged += txtReferenceNo_TextChanged;

            UpdateReferenceVisibility();
        }

        // The reference number appears only after an ID type is chosen
        private void cmbValidID_SelectedIndexChanged(object sender, EventArgs e)
        {
            txtReferenceNo.Clear();
            UpdateReferenceVisibility();

            if (cmbValidID.SelectedIndex >= 0)
            {
                SetReferencePlaceholder(IdRules[cmbValidID.Text].Example);
                txtReferenceNo.Focus();
            }
            else
            {
                SetReferencePlaceholder("");
            }
        }

        private void SetReferencePlaceholder(string example)
        {
            if (!txtReferenceNo.IsHandleCreated)
                txtReferenceNo.CreateControl();

            SendMessage(txtReferenceNo.Handle, EM_SETCUEBANNER, IntPtr.Zero,
                string.IsNullOrEmpty(example) ? "" : "e.g. " + example);
        }

        private void UpdateReferenceVisibility()
        {
            bool chosen = cmbValidID.SelectedIndex >= 0;
            lblReference.Visible = chosen;
            txtReferenceNo.Visible = chosen;
        }

        // Blocks characters that the chosen ID can never have
        private void txtReferenceNo_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (char.IsControl(e.KeyChar) || cmbValidID.SelectedIndex < 0)
                return;

            bool digitsOnly = IdRules[cmbValidID.Text].DigitsOnly;

            bool allowed = char.IsDigit(e.KeyChar)
                           || e.KeyChar == '-'
                           || (!digitsOnly && char.IsLetter(e.KeyChar) && e.KeyChar < 128);

            if (!allowed)
                e.Handled = true;
        }

        // Uppercases and puts the dashes in the right places
        private void txtReferenceNo_TextChanged(object sender, EventArgs e)
        {
            if (formattingId || cmbValidID.SelectedIndex < 0)
                return;

            var rule = IdRules[cmbValidID.Text];
            string raw = CleanIdNumber(txtReferenceNo.Text);

            // Cut what is more than the ID can hold
            int max = rule.Groups.Sum();
            if (raw.Length > max)
                raw = raw.Substring(0, max);

            StringBuilder sb = new StringBuilder();
            int index = 0;

            foreach (int size in rule.Groups)
            {
                if (index >= raw.Length)
                    break;

                int take = Math.Min(size, raw.Length - index);

                if (sb.Length > 0)
                    sb.Append('-');

                sb.Append(raw, index, take);
                index += take;
            }

            string formatted = sb.ToString();

            if (formatted == txtReferenceNo.Text)
                return;

            formattingId = true;
            try
            {
                txtReferenceNo.Text = formatted;
                txtReferenceNo.SelectionStart = formatted.Length;   // cursor stays at the end
            }
            finally
            {
                formattingId = false;
            }
        }

        // Returns null when valid, otherwise the error message
        private string ValidateValidId()
        {
            if (cmbValidID.SelectedIndex < 0)
                return "Please select the valid ID presented by the guest.";

            string type = cmbValidID.Text;
            string number = txtReferenceNo.Text.Trim();

            if (number.Length == 0)
                return "Please enter the ID reference number.";

            string cleaned = CleanIdNumber(number);

            if (!Regex.IsMatch(cleaned, IdRules[type].Pattern))
                return $"The {type} number is not valid.\nFormat: {IdRules[type].Example}";

            return null;
        }

        // Dashes and spaces are allowed when typing, but they are not saved
        private static string CleanIdNumber(string text)
        {
            return text.Replace("-", "").Replace(" ", "").ToUpperInvariant();
        }

        private void ClearValidId()
        {
            cmbValidID.SelectedIndex = -1;   // also hides the reference number
            txtReferenceNo.Clear();
            UpdateReferenceVisibility();
        }

        // =====================================================
        //  RIGHT-CLICK MENU (reservation list)
        // =====================================================
        private void dgvReservationList_CellMouseDown(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (e.Button != MouseButtons.Right || e.RowIndex < 0)
                return;

            // Select the row that was clicked
            dgvReservationList.ClearSelection();
            dgvReservationList.Rows[e.RowIndex].Selected = true;

            if (e.ColumnIndex >= 0)
                dgvReservationList.CurrentCell = dgvReservationList.Rows[e.RowIndex].Cells[e.ColumnIndex];

            string status = dgvReservationList.Rows[e.RowIndex].Cells["Status"].Value.ToString();

            bool isPending = status == "Pending Downpayment";
            bool isReserved = status == "Reserved";

            // Checked-In, Checked-Out and Cancelled have no actions
            if (!isPending && !isReserved)
                return;

            // Pending: Edit, Process Payment, Cancel
            EditToolStripMenuItem.Visible = isPending;
            processPaymentToolStripMenuItem.Visible = isPending;

            // Reserved: Reservation Form, Check-In, Cancel
            printFormToolStripMenuItem.Visible = isReserved;
            awaitCheckInToolStripMenuItem.Visible = isReserved;

            viewDetailsToolStripMenuItem.Visible = false;
            cancelToolStripMenuItem.Visible = true;

            contextMenuStrip1.Show(Cursor.Position);
        }

        // =====================================================
        //  DOWNPAYMENT
        // =====================================================
        private void SetupDownpaymentControls()
        {
            // Cash is the only payment method
            txtPaymentMethod.Text = "Cash";
            txtPaymentMethod.ReadOnly = true;

            txtDpReservationID.ReadOnly = true;
            txtDpFullName.ReadOnly = true;

            pnlInclusionPayment.AutoScroll = true;

            // The default maximum of a NumericUpDown is 100, which is too small for money
            numPaymentReceived.DecimalPlaces = 2;
            numPaymentReceived.Minimum = 0;
            numPaymentReceived.Maximum = 10000000;
        }

        private void processPaymentToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (dgvReservationList.CurrentRow == null)
                return;

            DataGridViewRow row = dgvReservationList.CurrentRow;

            int reservationId = Convert.ToInt32(row.Cells["ReservationID"].Value);
            downpaymentReservationId = reservationId;

            int nights = Convert.ToInt32(row.Cells["TotalNights"].Value);
            decimal totalPrice = Convert.ToDecimal(row.Cells["TotalPrice"].Value);
            decimal ratePerNight = Convert.ToDecimal(row.Cells["RatePerNight"].Value);   // combined rate of all rooms

            // Summary
            txtDpReservationID.Text = row.Cells["ReservationNumber"].Value.ToString();
            txtDpFullName.Text = row.Cells["GuestName"].Value.ToString();
            lblDpRate.Text = ratePerNight.ToString(PesoFormat);
            lblDpTotalNights.Text = nights.ToString();
            lblDpTotalPrice.Text = totalPrice.ToString(PesoFormat);

            // Downpayment = 50% of the total
            downpaymentAmount = Math.Round(totalPrice * DownpaymentRate, 2);
            lblAmountToPay.Text = downpaymentAmount.ToString(PesoFormat);

            // Payment
            txtPaymentMethod.Text = "Cash";
            numPaymentReceived.Value = 0;
            lblChange.Text = "-";

            // Show the panel first so the price column can line up with its header
            pnlDownpayment.Visible = true;
            pnlDownpayment.BringToFront();

            // Rooms of this reservation with their descriptions and prices
            ReservationController controller = new ReservationController();
            List<ReservationRoomModel> rooms = controller.GetReservationRooms(reservationId);
            BuildRoomRows(pnlInclusionPayment, rooms, lblPaymentPriceHeader);

            numPaymentReceived.Focus();
        }

        private void numPaymentReceived_ValueChanged(object sender, EventArgs e)
        {
            decimal change = numPaymentReceived.Value - downpaymentAmount;

            lblChange.Text = numPaymentReceived.Value > 0 && change >= 0
                ? change.ToString(PesoFormat)
                : "-";
        }

        private void btnDpCancel_Click(object sender, EventArgs e)
        {
            CloseDownpaymentPanel();
        }

        private void btnDpProcess_Click(object sender, EventArgs e)
        {
            if (downpaymentReservationId == null || dgvReservationList.CurrentRow == null)
                return;

            if (numPaymentReceived.Value < downpaymentAmount)
            {
                ShowWarning($"The payment received must be at least {downpaymentAmount.ToString(PesoFormat)}.",
                    "Payment Not Enough");
                numPaymentReceived.Focus();
                return;
            }

            decimal received = numPaymentReceived.Value;
            decimal change = received - downpaymentAmount;

            DialogResult confirm = MessageBox.Show(
                $"Receive {downpaymentAmount.ToString(PesoFormat)} (Cash) for {txtDpReservationID.Text}?\n" +
                $"Payment received: {received.ToString(PesoFormat)}\n" +
                $"Change: {change.ToString(PesoFormat)}",
                "Confirm Downpayment", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (confirm != DialogResult.Yes)
                return;

            // ===== Copy everything the receipt needs (before the panel and grid refresh) =====
            int reservationId = downpaymentReservationId.Value;
            decimal paid = downpaymentAmount;
            string reservationNumber = txtDpReservationID.Text;
            string guestName = txtDpFullName.Text;

            DataGridViewRow row = dgvReservationList.CurrentRow;
            int nights = Convert.ToInt32(row.Cells["TotalNights"].Value);
            decimal totalPrice = Convert.ToDecimal(row.Cells["TotalPrice"].Value);

            DateTime checkIn = Convert.ToDateTime(row.Cells["CheckInDate"].Value);
            DateTime checkOut = Convert.ToDateTime(row.Cells["CheckOutDate"].Value);
            string phone = row.Cells["PhoneNumber"].Value?.ToString() ?? "";

            try
            {
                ReservationController controller = new ReservationController();
                controller.ConfirmDownpayment(reservationId, paid, "Cash");

                List<ReservationRoomModel> rooms = controller.GetReservationRooms(reservationId);

                CloseDownpaymentPanel();
                LoadReservations();   // new status and counters

                using (DownpaymentReceiptForm receipt = new DownpaymentReceiptForm(
                    reservationNumber, guestName, phone, rooms, checkIn, checkOut,
                    nights, totalPrice, paid, received, change, "Cash"))
                {
                    receipt.ShowDialog(this);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CloseDownpaymentPanel()
        {
            pnlDownpayment.Visible = false;
            downpaymentReservationId = null;
            downpaymentAmount = 0;

            txtDpReservationID.Clear();
            txtDpFullName.Clear();
            lblDpRate.Text = "-";
            lblDpTotalNights.Text = "-";
            lblDpTotalPrice.Text = "-";
            lblAmountToPay.Text = "-";
            lblChange.Text = "-";
            numPaymentReceived.Value = 0;
            pnlInclusionPayment.Controls.Clear();
        }

        // =====================================================
        //  HELPERS
        // =====================================================
        private static void ShowWarning(string message, string title)
        {
            MessageBox.Show(message, title, MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        // Makes the search text safe for DataView.RowFilter
        // (a name like O'Brien would crash the filter without this)
        private static string EscapeFilter(string text)
        {
            StringBuilder sb = new StringBuilder();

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

        private static void SetupReadOnlyGrid(DataGridView grid)
        {
            grid.ReadOnly = true;
            grid.AllowUserToAddRows = false;
            grid.AllowUserToDeleteRows = false;
            grid.AllowUserToResizeRows = false;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        }

        private bool RequireGuest()
        {
            if (string.IsNullOrWhiteSpace(txtGuestName.Text))
            {
                ShowWarning("Please select a guest first.", "Guest Required");
                return false;
            }
            return true;
        }

        private bool RequireDates()
        {
            if (!checkInDate.HasValue)
            {
                ShowWarning("Please select a check-in date first.", "Check-In Required");
                return false;
            }

            if (!checkOutDate.HasValue)
            {
                ShowWarning("Please select a check-out date first.", "Check-Out Required");
                return false;
            }

            return true;
        }

        private int GetNights()
        {
            if (!checkInDate.HasValue || !checkOutDate.HasValue)
                return 0;

            // Use .Date so the check-in/check-out time does not change the count
            return (checkOutDate.Value.Date - checkInDate.Value.Date).Days;
        }

        // =====================================================
        //  LOAD DATA
        // =====================================================
        private void LoadGuests()
        {
            GuestController controller = new GuestController();
            dgvGuestList.DataSource = controller.GetGuests();

            string[] hiddenColumns =
            {
                "GuestID", "Gender", "StreetAddress", "City", "Province",
                "EmergencyContactName", "EmergencyContactNumber", "CreatedDate"
            };

            foreach (string column in hiddenColumns)
                dgvGuestList.Columns[column].Visible = false;
        }

        // Loads only the rooms that are free for the whole stay (check-in to check-out)
        private void LoadRoomsForStay()
        {
            // The rooms depend on the dates. Without dates there is nothing to load.
            if (!checkInDate.HasValue || !checkOutDate.HasValue)
                return;

            ReservationController controller = new ReservationController();

            dgvRoomList.DataSource =
                controller.GetAvailableRoomsForStay(
                    checkInDate.Value,
                    checkOutDate.Value);

            SetupReadOnlyGrid(dgvRoomList);
            dgvRoomList.MultiSelect = true;   // Ctrl+Click / Shift+Click for many rooms

            // Hidden: used by the code, not shown to the user
            dgvRoomList.Columns["RoomID"].Visible = false;
            dgvRoomList.Columns["Description"].Visible = false;
            dgvRoomList.Columns["Status"].Visible = false;   // every listed room is available

            dgvRoomList.Columns["RoomNumber"].HeaderText = "Room Number";
            dgvRoomList.Columns["RoomTypeName"].HeaderText = "Room Type";
            dgvRoomList.Columns["NumberOfBeds"].HeaderText = "No. of Beds";
            dgvRoomList.Columns["NumberOfPersons"].HeaderText = "Maximum Guest";
            dgvRoomList.Columns["PricePerNight"].HeaderText = "Price/Night";
            dgvRoomList.Columns["PricePerNight"].DefaultCellStyle.Format = PesoFormat;

            dgvRoomList.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvRoomList.RowHeadersVisible = false;
        }

        private void LoadReservations()
        {
            ReservationController controller = new ReservationController();
            DataTable dt = controller.GetReservations();

            dgvReservationList.DataSource = dt;
            UpdateCounters(dt);

            SetupReadOnlyGrid(dgvReservationList);

            dgvReservationList.Columns["ReservationID"].Visible = false;
            dgvReservationList.Columns["GuestID"].Visible = false;
            dgvReservationList.Columns["RoomID"].Visible = false;
            dgvReservationList.Columns["RatePerNight"].Visible = false;
            dgvReservationList.Columns["PhoneNumber"].Visible = false;

            // The ID details are never shown in the list (sensitive)
            foreach (string column in new[] { "ValidIDType", "ValidIDNumber" })
            {
                if (dgvReservationList.Columns.Contains(column))
                    dgvReservationList.Columns[column].Visible = false;
            }

            dgvReservationList.Columns["ReservationNumber"].HeaderText = "Reservation Number";
            dgvReservationList.Columns["GuestName"].HeaderText = "Guest Name";
            dgvReservationList.Columns["RoomNumber"].HeaderText = "Room Number";
            dgvReservationList.Columns["RoomTypeName"].HeaderText = "Room Type";
            dgvReservationList.Columns["CheckInDate"].HeaderText = "Check-In";
            dgvReservationList.Columns["CheckOutDate"].HeaderText = "Check-Out";
            dgvReservationList.Columns["NumberOfGuests"].HeaderText = "Number of Guest(s)";
            dgvReservationList.Columns["TotalNights"].HeaderText = "Total Night(s)";
            dgvReservationList.Columns["TotalPrice"].HeaderText = "Total Price";
            dgvReservationList.Columns["Status"].HeaderText = "Status";

            dgvReservationList.Columns["CheckInDate"].DefaultCellStyle.Format = DateTimeFormat;
            dgvReservationList.Columns["CheckOutDate"].DefaultCellStyle.Format = DateTimeFormat;
            dgvReservationList.Columns["TotalPrice"].DefaultCellStyle.Format = PesoFormat;

            ApplyReservationFilter();
        }

        private void UpdateCounters(DataTable dt)
        {
            lblTotalReservation.Text = dt.Select("Status <> 'Cancelled'").Length.ToString();
            lblTotalPending.Text = dt.Select("Status = 'Pending Downpayment'").Length.ToString();
            lblTotalAwaiting.Text = dt.Select("Status = 'Reserved'").Length.ToString();
            lblTotalCheckIn.Text = dt.Select("Status = 'Checked-In'").Length.ToString();
        }

        // =====================================================
        //  GUEST
        // =====================================================
        private void btnReserveGuest_Click(object sender, EventArgs e)
        {
            if (editingReservationId != null)
                ExitEditMode();

            pnlReservationDetails.Visible = true;
        }

        private void btnSelectG_Click(object sender, EventArgs e)
        {
            pnlGuestList.Visible = true;
        }

        private void txtSearchGuest_TextChanged(object sender, EventArgs e)
        {
            if (dgvGuestList.DataSource is not DataTable dt)
                return;

            string search = EscapeFilter(txtSearchGuest.Text);

            dt.DefaultView.RowFilter =
                $"FirstName LIKE '%{search}%' OR " +
                $"LastName LIKE '%{search}%' OR " +
                $"PhoneNumber LIKE '%{search}%'";
        }

        private void btnSelectGuest_Click(object sender, EventArgs e)
        {
            if (dgvGuestList.CurrentRow == null)
                return;

            DataGridViewRow row = dgvGuestList.CurrentRow;

            int guestId = Convert.ToInt32(row.Cells["GuestID"].Value);
            string firstName = row.Cells["FirstName"].Value.ToString();
            string lastName = row.Cells["LastName"].Value.ToString();

            // Start a new form only when a different guest is picked
            if (selectedGuestId != guestId)
            {
                ResetReservationDetails();
                selectedGuestId = guestId;
            }

            txtGuestName.Text = firstName + " " + lastName;
            pnlGuestList.Visible = false;
        }

        private void btnCancelGuest_Click(object sender, EventArgs e)
        {
            pnlGuestList.Visible = false;
            txtGuestName.Clear();
            selectedGuestId = null;
        }

        // =====================================================
        //  DATES
        // =====================================================
        private void btnCheckInDate_Click(object sender, EventArgs e)
        {
            if (!RequireGuest())
                return;

            pnlCheckOutDate.Visible = false;
            pnlCheckInDate.Visible = !pnlCheckInDate.Visible;

            monthCalendarCheckIn.MinDate = DateTime.Today;
        }

        private void btnCheckOutDate_Click(object sender, EventArgs e)
        {
            if (!RequireGuest())
                return;

            if (!checkInDate.HasValue)
            {
                ShowWarning("Please select a check-in date first.", "Check-In Required");
                return;
            }

            pnlCheckInDate.Visible = false;
            pnlCheckOutDate.Visible = !pnlCheckOutDate.Visible;
        }

        private void monthCalendarCheckIn_DateSelected(object sender, DateRangeEventArgs e)
        {
            checkInDate = e.Start.Date.AddHours(CheckInHour);
            txtCheckInDate.Text = checkInDate.Value.ToString(DateTimeFormat);

            // Check-out must be after check-in
            monthCalendarCheckOut.MinDate = e.Start.Date.AddDays(1);

            // If the old check-out is not valid anymore, clear it
            if (checkOutDate.HasValue && checkOutDate.Value.Date <= e.Start.Date)
            {
                checkOutDate = null;
                txtCheckOutDate.Clear();
            }

            pnlCheckInDate.Visible = false;
            ClearRoomSelection();      // new dates = pick the rooms again
            RefreshRoomList();
            UpdateTotalNights();
        }

        private void monthCalendarCheckOut_DateSelected(object sender, DateRangeEventArgs e)
        {
            checkOutDate = e.Start.Date.AddHours(CheckOutHour);
            txtCheckOutDate.Text = checkOutDate.Value.ToString(DateTimeFormat);

            pnlCheckOutDate.Visible = false;
            ClearRoomSelection();      // new dates = pick the rooms again
            RefreshRoomList();
            UpdateTotalNights();
        }

        // =====================================================
        //  ROOM (multiple rooms per reservation)
        // =====================================================

        // Loads the available rooms once both dates are known
        private void RefreshRoomList()
        {
            loadingRooms = true;
            try
            {
                if (!checkInDate.HasValue || !checkOutDate.HasValue || GetNights() <= 0)
                {
                    dgvRoomList.DataSource = null;
                    return;
                }

                LoadRoomsForStay();
                FilterRooms();
                HighlightSelectedRooms();
            }
            finally
            {
                loadingRooms = false;
            }
        }

        // Re-select the rooms that were already chosen
        private void HighlightSelectedRooms()
        {
            dgvRoomList.ClearSelection();

            foreach (DataGridViewRow row in dgvRoomList.Rows)
            {
                int roomId = Convert.ToInt32(row.Cells["RoomID"].Value);

                if (selectedRooms.Any(r => r.RoomID == roomId))
                    row.Selected = true;
            }
        }

        private void FilterRooms()
        {
            if (dgvRoomList.DataSource is not DataTable dt)
                return;

            string search = EscapeFilter(txtSearchRoom.Text);

            // The guests can be split across rooms.
            // The capacity is checked when the rooms are selected.
            dt.DefaultView.RowFilter =
                $"Status = 'Available' " +
                $"AND (" +
                $"Convert(RoomNumber, 'System.String') LIKE '%{search}%' OR " +
                $"RoomTypeName LIKE '%{search}%')";
        }

        private void txtSearchRoom_TextChanged(object sender, EventArgs e)
        {
            loadingRooms = true;
            try
            {
                FilterRooms();
                HighlightSelectedRooms();
            }
            finally
            {
                loadingRooms = false;
            }
        }

        private void numberOfGuest_ValueChanged(object sender, EventArgs e)
        {
            // Capacity is checked when the rooms are selected and when the reservation is saved
        }

        // The highlighted rows go into Room No., Room Description, rate and total
        private void btnSelectRoom_Click(object sender, EventArgs e)
        {
            if (dgvRoomList.SelectedRows.Count == 0)
            {
                ShowWarning("Please select at least one room.", "Room Required");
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

            int guests = (int)numberOfGuest.Value;
            int capacity = picked.Sum(r => r.MaxPersons);

            if (capacity < guests)
            {
                ShowWarning(
                    $"The selected room(s) can only hold {capacity} guest(s), but there are {guests} guests.\nPlease select more rooms.",
                    "Not Enough Capacity");
                return;
            }

            selectedRooms.Clear();
            selectedRooms.AddRange(picked);

            RefreshRoomSummary();
        }

        private void ClearRoomSelection()
        {
            selectedRooms.Clear();
            RefreshRoomSummary();
        }

        // Reservation form: description rows of the selected rooms
        private void BuildRoomDescriptionRows()
        {
            BuildRoomRows(pnlInclusion, selectedRooms, lblPriceHeader);
        }

        // One row per room: name + price on one line, description below
        // (used by the reservation form and by the downpayment panel)
        private void BuildRoomRows(Panel panel, List<ReservationRoomModel> rooms, Control priceHeader)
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

            // Center the price under its header
            int priceLeft = usableWidth - priceWidth - pad;

            if (priceHeader != null)
            {
                Point headerOnScreen = priceHeader.PointToScreen(Point.Empty);
                int headerCenterX = panel.PointToClient(headerOnScreen).X + priceHeader.Width / 2;
                priceLeft = Math.Min(headerCenterX - priceWidth / 2, priceLeft);
            }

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

                // Thin separator between rooms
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

        // Room No., combined rate, room description rows and total
        private void RefreshRoomSummary()
        {
            if (selectedRooms.Count == 0)
            {
                txtRoomNo.Clear();
                lblRate.Text = "-";
            }
            else
            {
                txtRoomNo.Text = string.Join(", ", selectedRooms.Select(r => r.RoomNumber));
                lblRate.Text = SelectedRatePerNight.ToString(PesoFormat);   // combined rate
            }

            BuildRoomDescriptionRows();
            UpdateTotalPrice();
        }

        // =====================================================
        //  SUMMARY (nights and total price)
        // =====================================================
        private void UpdateTotalNights()
        {
            int nights = GetNights();

            lblTotalNight.Text = nights > 0
                ? $"{nights} {(nights == 1 ? "night" : "nights")}"
                : "-";

            UpdateTotalPrice();
        }

        private void UpdateTotalPrice()
        {
            int nights = GetNights();

            lblTotalPrice.Text = nights > 0 && selectedRooms.Count > 0
                ? (nights * SelectedRatePerNight).ToString(PesoFormat)
                : "-";
        }

        private void ResetReservationDetails()
        {
            // Valid ID
            ClearValidId();

            // Dates
            checkInDate = null;
            checkOutDate = null;
            txtCheckInDate.Clear();
            txtCheckOutDate.Clear();
            pnlCheckInDate.Visible = false;
            pnlCheckOutDate.Visible = false;
            monthCalendarCheckIn.MinDate = DateTime.Today;
            monthCalendarCheckOut.MinDate = DateTime.Today.AddDays(1);

            // Guests and rooms
            numberOfGuest.Value = 1;
            ClearRoomSelection();
            RefreshRoomList();   // empties the list because the dates are cleared

            // Summary
            UpdateTotalNights();
        }

        // =====================================================
        //  RESERVE
        // =====================================================
        private void btnReserve_Click(object sender, EventArgs e)
        {
            // 1. Everything must be filled in
            if (selectedGuestId == null || string.IsNullOrWhiteSpace(txtGuestName.Text))
            {
                ShowWarning("Please select a guest.", "Guest Required");
                return;
            }

            // The guest must show a valid ID (confirms that he/she is the one reserving)
            string idError = ValidateValidId();

            if (idError != null)
            {
                ShowWarning(idError, "Valid ID Required");

                if (cmbValidID.SelectedIndex < 0)
                    cmbValidID.Focus();
                else
                    txtReferenceNo.Focus();

                return;
            }

            if (!RequireDates())
                return;

            if (selectedRooms.Count == 0)
            {
                ShowWarning("Please select at least one room.", "Room Required");
                return;
            }

            int guests = (int)numberOfGuest.Value;

            if (SelectedCapacity < guests)
            {
                ShowWarning($"The selected room(s) can only hold {SelectedCapacity} guest(s), but there are {guests} guests.\nPlease select more rooms.",
                    "Not Enough Capacity");
                return;
            }

            // 2. Dates must be valid
            int nights = GetNights();

            if (nights <= 0)
            {
                ShowWarning("Check-out date must be after the check-in date.", "Invalid Dates");
                return;
            }

            // 3. Save
            ReservationModel reservation = new ReservationModel
            {
                GuestID = selectedGuestId.Value,
                RoomID = selectedRooms[0].RoomID,          // primary room
                ValidIDType = cmbValidID.Text,
                ValidIDNumber = CleanIdNumber(txtReferenceNo.Text),
                CheckInDate = checkInDate.Value,
                CheckOutDate = checkOutDate.Value,
                NumberOfGuests = guests,
                TotalNights = nights,
                RatePerNight = SelectedRatePerNight,       // combined rate of all rooms
                TotalPrice = nights * SelectedRatePerNight,
                Rooms = selectedRooms.ToList()
            };

            try
            {
                ReservationController controller = new ReservationController();

                if (editingReservationId != null)
                {
                    controller.UpdateReservation(editingReservationId.Value, reservation);

                    MessageBox.Show("Reservation updated.", "Success",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);

                    ExitEditMode();
                }
                else
                {
                    controller.AddReservation(reservation);

                    MessageBox.Show("Reservation saved. Proceed to downpayment.", "Success",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);

                    ResetReservationDetails();
                    txtGuestName.Clear();
                    selectedGuestId = null;
                }

                pnlReservationDetails.Visible = false;
                LoadReservations();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Cancel: clears all the information and closes the form
        private void btnReserveCancel_Click(object sender, EventArgs e)
        {
            // Leave edit mode if the user was editing (this also resets the form)
            if (editingReservationId != null)
            {
                ExitEditMode();
            }
            else
            {
                ResetReservationDetails();
            }

            // Clear the guest and the search boxes
            txtGuestName.Clear();
            selectedGuestId = null;
            txtSearchRoom.Clear();
            txtSearchGuest.Clear();

            // Close the popups and the form
            pnlGuestList.Visible = false;
            pnlCheckInDate.Visible = false;
            pnlCheckOutDate.Visible = false;
            pnlReservationDetails.Visible = false;
        }

        // =====================================================
        //  SEARCH RESERVATIONS
        // =====================================================
        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            ApplyReservationFilter();
        }

        private void ApplyReservationFilter()
        {
            if (dgvReservationList.DataSource is not DataTable dt)
                return;

            string search = EscapeFilter(txtSearch.Text);

            dt.DefaultView.RowFilter =
                $"ReservationNumber LIKE '%{search}%' OR " +
                $"GuestName LIKE '%{search}%' OR " +
                $"Convert(RoomNumber, 'System.String') LIKE '%{search}%' OR " +
                $"RoomTypeName LIKE '%{search}%' OR " +
                $"Status LIKE '%{search}%'";
        }

        // =====================================================
        //  EDIT RESERVATION
        // =====================================================
        private void EditToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (dgvReservationList.CurrentRow == null)
                return;

            DataGridViewRow row = dgvReservationList.CurrentRow;

            editingReservationId = Convert.ToInt32(row.Cells["ReservationID"].Value);

            // Guest (cannot be changed)
            selectedGuestId = Convert.ToInt32(row.Cells["GuestID"].Value);
            txtGuestName.Text = row.Cells["GuestName"].Value.ToString();

            // Valid ID: choose the type first (it clears the number), then the number
            ClearValidId();

            if (dgvReservationList.Columns.Contains("ValidIDType"))
            {
                string idType = row.Cells["ValidIDType"].Value?.ToString();

                // Only the 5 accepted IDs can be restored. An older ID type must be chosen again.
                if (!string.IsNullOrEmpty(idType) && cmbValidID.Items.Contains(idType))
                {
                    cmbValidID.SelectedItem = idType;
                    txtReferenceNo.Text = row.Cells["ValidIDNumber"].Value?.ToString() ?? "";   // dashes are added automatically
                }
            }

            selectedRooms.Clear();
            numberOfGuest.Value = Convert.ToInt32(row.Cells["NumberOfGuests"].Value);

            // Dates
            checkInDate = Convert.ToDateTime(row.Cells["CheckInDate"].Value);
            checkOutDate = Convert.ToDateTime(row.Cells["CheckOutDate"].Value);
            txtCheckInDate.Text = checkInDate.Value.ToString(DateTimeFormat);
            txtCheckOutDate.Text = checkOutDate.Value.ToString(DateTimeFormat);
            monthCalendarCheckOut.MinDate = checkInDate.Value.Date.AddDays(1);

            // Rooms (many), loaded from the database
            ReservationController controller = new ReservationController();
            selectedRooms.AddRange(controller.GetReservationRooms(editingReservationId.Value));

            RefreshRoomList();      // available rooms, with the saved ones highlighted
            UpdateTotalNights();
            RefreshRoomSummary();   // also updates the total price

            // Edit mode: the guest cannot be changed
            btnSelectG.Enabled = false;
            btnReserve.Text = "Save Changes";
            pnlReservationDetails.Visible = true;
        }

        private void ExitEditMode()
        {
            editingReservationId = null;

            btnSelectG.Enabled = true;
            btnReserve.Text = "Reserve";

            ResetReservationDetails();
            txtGuestName.Clear();
            selectedGuestId = null;
        }

        // =====================================================
        //  CANCEL RESERVATION (right-click > Cancel)
        // =====================================================
        private void cancelToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (dgvReservationList.CurrentRow == null)
                return;

            DataGridViewRow row = dgvReservationList.CurrentRow;

            int reservationId = Convert.ToInt32(row.Cells["ReservationID"].Value);
            string number = row.Cells["ReservationNumber"].Value.ToString();
            string guest = row.Cells["GuestName"].Value.ToString();
            string status = row.Cells["Status"].Value.ToString();

            string message = $"Cancel reservation {number} of {guest}?";

            if (status == "Reserved")
                message += "\n\nThe rooms will be available again.";

            DialogResult confirm = MessageBox.Show(message, "Cancel Reservation",
                MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (confirm != DialogResult.Yes)
                return;

            try
            {
                ReservationController controller = new ReservationController();
                controller.CancelReservation(reservationId);

                MessageBox.Show("The reservation was cancelled.", "Cancelled",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                LoadReservations();   // new status and counters
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // =====================================================
        //  NAVIGATION
        // =====================================================
        private void awaitCheckInToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmCheckIn frmCheckInGo = new frmCheckIn();
            frmCheckInGo.Show();
            this.Hide();
        }

        private void btnDashboard_Click(object sender, EventArgs e)
        {
            frmFrontDashboard frontDashboard = new frmFrontDashboard();
            frontDashboard.Show();
            this.Hide();
        }

        private void btnCheckIn_Click(object sender, EventArgs e)
        {
            frmCheckIn frontCheckIn = new frmCheckIn();
            frontCheckIn.Show();
            this.Hide();
        }

        private void btnGuestManagement_Click(object sender, EventArgs e)
        {
            new frmGuestManagement().Show();
            Hide();
        }

        private void btnRoom_Click(object sender, EventArgs e)
        {
            new frmRooms().Show();
            Hide();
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

        // ===== Receipts for a saved (Reserved) reservation =====
        private bool TryGetReceiptData(out DataGridViewRow row, out List<ReservationRoomModel> rooms)
        {
            row = dgvReservationList.CurrentRow;
            rooms = null;

            if (row == null)
                return false;

            string status = row.Cells["Status"].Value.ToString();

            if (status != "Reserved" && status != "Checked-In")
            {
                ShowWarning("A receipt is only available after the downpayment is paid.", "No Receipt");
                return false;
            }

            int reservationId = Convert.ToInt32(row.Cells["ReservationID"].Value);
            rooms = new ReservationController().GetReservationRooms(reservationId);
            return true;
        }

        private void printFormToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (!TryGetReceiptData(out DataGridViewRow row, out List<ReservationRoomModel> rooms))
                return;

            decimal totalPrice = Convert.ToDecimal(row.Cells["TotalPrice"].Value);
            decimal paid = Math.Round(totalPrice * DownpaymentRate, 2);

            using (ReservationFormReceiptForm form = new ReservationFormReceiptForm(
                row.Cells["ReservationNumber"].Value.ToString(),
                row.Cells["GuestName"].Value.ToString(),
                row.Cells["PhoneNumber"].Value?.ToString() ?? "",
                rooms,
                Convert.ToDateTime(row.Cells["CheckInDate"].Value),
                Convert.ToDateTime(row.Cells["CheckOutDate"].Value),
                Convert.ToInt32(row.Cells["TotalNights"].Value),
                Convert.ToInt32(row.Cells["NumberOfGuests"].Value),
                totalPrice, paid))
            {
                form.ShowDialog(this);
            }
        }

        private void btnDpReceipt_Click(object sender, EventArgs e)
        {
            if (!TryGetReceiptData(out DataGridViewRow row, out List<ReservationRoomModel> rooms))
                return;

            decimal totalPrice = Convert.ToDecimal(row.Cells["TotalPrice"].Value);
            decimal paid = Math.Round(totalPrice * DownpaymentRate, 2);

            using (DownpaymentReceiptForm receipt = new DownpaymentReceiptForm(
                row.Cells["ReservationNumber"].Value.ToString(),
                row.Cells["GuestName"].Value.ToString(),
                row.Cells["PhoneNumber"].Value?.ToString() ?? "",
                rooms,
                Convert.ToDateTime(row.Cells["CheckInDate"].Value),
                Convert.ToDateTime(row.Cells["CheckOutDate"].Value),
                Convert.ToInt32(row.Cells["TotalNights"].Value),
                totalPrice, paid, paid, 0m, "Cash"))
            {
                receipt.ShowDialog(this);
            }
        }
    }
}