using HotelReservation.Businesslogic.Controller;
using HotelReservation.Businesslogic.Repository;
using System.Data;

namespace HotelReservation.UI.FrontDesk
{
    public partial class frmFrontDashboard : Form
    {
        private const string PesoFormat = "₱#,##0.00";
        private const string DateTimeFormat = "MM/dd/yyyy hh:mm tt";

        // Selected date range for available rooms
        private DateTime? dateFrom = null;
        private DateTime? dateTo = null;

        public frmFrontDashboard()
        {
            InitializeComponent();
            ScreenFit.Apply(this);
        }

        private void frmFrontDashboard_Load(object sender, EventArgs e)
        {
            LoadTotalGuests();
            LoadReservationCounts();
            LoadRecentActivity();

            pnlDateFrom.Visible = false;
            pnlDateTo.Visible = false;

            txtDateDisplayFrom.Clear();
            txtDateDisplayTo.Clear();
            txtDateDisplayFrom.ReadOnly = true;
            txtDateDisplayTo.ReadOnly = true;

            // Default view: tonight only
            LoadAvailableRooms(DateTime.Today, DateTime.Today.AddDays(1));
        }

        // =====================================================
        //  CARDS
        // =====================================================
        private void LoadTotalGuests()
        {
            GuestRepository repo = new GuestRepository();

            lblTotalGuest.Text = repo.GetGuests().Rows.Count.ToString();
        }

        // Cards: Reservation, Check In, Check Out
        private void LoadReservationCounts()
        {
            ReservationController controller = new ReservationController();
            DataTable dt = controller.GetReservations();

            // Reservation = paid reservations that are waiting to check in
            lblTotalReservation.Text = dt.Select("Status = 'Reserved'").Length.ToString();
            lblTotalCheckIn.Text = dt.Select("Status = 'Checked-In'").Length.ToString();
            lblTotalCheckOut.Text = dt.Select("Status = 'Checked-Out'").Length.ToString();
        }

        // =====================================================
        //  RECENTLY RESERVE PANEL
        // =====================================================
        private void LoadRecentActivity()
        {
            ReservationController controller = new ReservationController();
            DataTable dt = controller.GetRecentActivity();

            string[] allowed = { "Reserved", "Checked-In", "Checked-Out" };

            // latest 10 lang (always sorted, kahit 10 pababa ang rows)
            var latest = dt.AsEnumerable()
                           .Where(r => allowed.Contains(r.Field<string>("Status")))
                           .OrderByDescending(r => r.Field<DateTime>("ActivityDate"))
                           .Take(10)
                           .ToList();

            DataTable recent10 = dt.Clone();
            foreach (DataRow r in latest)
                recent10.ImportRow(r);

            // Ilagay ang LAHAT ng rooms ng reservation (kapareho ng Check In / Check Out)
            foreach (DataRow row in recent10.Rows)
            {
                int reservationId = Convert.ToInt32(row["ReservationID"]);
                var rooms = controller.GetReservationRooms(reservationId);

                if (rooms.Count > 0)
                {
                    row["RoomNumber"] = string.Join(", ", rooms.Select(x => x.RoomNumber));
                    row["RoomTypeName"] = string.Join(", ",
                        rooms.GroupBy(x => x.RoomTypeName)
                             .Select(g => $"({g.Count()}x) {g.Key}"));
                }
            }

            dgvRecentReserve.DataSource = recent10;

            dgvRecentReserve.ReadOnly = true;
            dgvRecentReserve.AllowUserToAddRows = false;
            dgvRecentReserve.AllowUserToDeleteRows = false;
            dgvRecentReserve.AllowUserToResizeRows = false;
            dgvRecentReserve.MultiSelect = false;
            dgvRecentReserve.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvRecentReserve.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            dgvRecentReserve.Columns["ReservationID"].Visible = false;

            dgvRecentReserve.Columns["GuestName"].HeaderText = "Guest Name";
            dgvRecentReserve.Columns["RoomNumber"].HeaderText = "Room No.";
            dgvRecentReserve.Columns["RoomTypeName"].HeaderText = "Room Type";
            dgvRecentReserve.Columns["Status"].HeaderText = "Status";
            dgvRecentReserve.Columns["ActivityDate"].HeaderText = "Date & Time";

            dgvRecentReserve.Columns["RoomNumber"].FillWeight = 80;
            dgvRecentReserve.Columns["RoomTypeName"].FillWeight = 150;
            dgvRecentReserve.Columns["ActivityDate"].DefaultCellStyle.Format = DateTimeFormat;

            foreach (DataGridViewRow row in dgvRecentReserve.Rows)
            {
                string status = row.Cells["Status"].Value?.ToString();

                row.Cells["Status"].Style.ForeColor = status switch
                {
                    "Reserved" => Color.DarkOrange,
                    "Checked-In" => Color.Green,
                    "Checked-Out" => Color.IndianRed,
                    _ => Color.Black
                };
            }

            dgvRecentReserve.ClearSelection();
        }

        // =====================================================
        //  AVAILABLE ROOMS (for the chosen date range)
        // =====================================================
        private void LoadAvailableRooms(DateTime from, DateTime to)
        {
            ReservationController controller = new ReservationController();
            DataTable dt = controller.GetAvailableRooms(from, to);

            dgvAvailableRoom.DataSource = dt;

            dgvAvailableRoom.ReadOnly = true;
            dgvAvailableRoom.AllowUserToAddRows = false;
            dgvAvailableRoom.AllowUserToDeleteRows = false;
            dgvAvailableRoom.AllowUserToResizeRows = false;
            dgvAvailableRoom.MultiSelect = false;
            dgvAvailableRoom.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            dgvAvailableRoom.Columns["RoomID"].Visible = false;

            dgvAvailableRoom.Columns["RoomNumber"].HeaderText = "Room No.";
            dgvAvailableRoom.Columns["RoomTypeName"].HeaderText = "Room Type";
            dgvAvailableRoom.Columns["NumberOfBeds"].HeaderText = "No. of Beds";
            dgvAvailableRoom.Columns["NumberOfPersons"].HeaderText = "Max Guests";
            dgvAvailableRoom.Columns["PricePerNight"].HeaderText = "Price/Night";

            dgvAvailableRoom.Columns["PricePerNight"].DefaultCellStyle.Format = PesoFormat;

            lblAvailRoom.Text = dt.Rows.Count.ToString();
        }

        // =====================================================
        //  DATE RANGE: FROM
        // =====================================================
        private void btnDate_Click(object sender, EventArgs e)
        {
            pnlDateTo.Visible = false;
            pnlDateFrom.Visible = !pnlDateFrom.Visible;

            if (pnlDateFrom.Visible)
                pnlDateFrom.BringToFront();
        }

        private bool settingToCalendar;   // true while the To calendar is changed by code

        private void monthCalendarDate_DateSelected(object sender, DateRangeEventArgs e)
        {
            dateFrom = e.Start.Date;
            txtDateDisplayFrom.Text = dateFrom.Value.ToString("MM/dd/yyyy");
            pnlDateFrom.Visible = false;

            // To must be at least 1 day after From
            DateTime minTo = dateFrom.Value.AddDays(1);

            settingToCalendar = true;
            try
            {
                monthCalendarToDate.MinDate = minTo;
                monthCalendarToDate.SetDate(minTo);
            }
            finally
            {
                settingToCalendar = false;
            }

            // Clear To: the user must pick it again
            dateTo = null;
            txtDateDisplayTo.Clear();
            pnlDateTo.Visible = false;

            // One night until the user picks a To date
            LoadAvailableRooms(dateFrom.Value, minTo);
        }

        // =====================================================
        //  DATE RANGE: TO
        // =====================================================
        private void btnDateTo_Click(object sender, EventArgs e)
        {
            if (dateFrom == null)
            {
                MessageBox.Show("Please select the From date first.",
                    "Date Range",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            pnlDateFrom.Visible = false;
            pnlDateTo.Visible = !pnlDateTo.Visible;

            if (pnlDateTo.Visible)
                pnlDateTo.BringToFront();
        }

        private void monthCalendarToDate_DateSelected(object sender, DateRangeEventArgs e)
        {
            if (settingToCalendar || dateFrom == null)
                return;

            DateTime selected = e.Start.Date;

            // Safety net (MinDate already blocks this)
            if (selected <= dateFrom.Value)
            {
                MessageBox.Show("The To date must be after the From date.",
                    "Date Range",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            dateTo = selected;
            txtDateDisplayTo.Text = dateTo.Value.ToString("MM/dd/yyyy");
            pnlDateTo.Visible = false;

            LoadAvailableRooms(dateFrom.Value, dateTo.Value);
        }

        // =====================================================
        //  NAVIGATION
        // =====================================================
        private void btnGuestManagement_Click(object sender, EventArgs e)
        {
            frmGuestManagement frontDashboard = new frmGuestManagement();
            frontDashboard.Show();
            this.Hide();
        }

        private void btnRoom_Click(object sender, EventArgs e)
        {
            frmRooms frontRoom = new frmRooms();
            frontRoom.Show();
            this.Hide();
        }

        private void btnReservation_Click(object sender, EventArgs e)
        {
            frmReservation frontReservation = new frmReservation();
            frontReservation.Show();
            this.Hide();
        }

        private void btnCheckIn_Click(object sender, EventArgs e)
        {
            frmCheckIn frontCheckIn = new frmCheckIn();
            frontCheckIn.Show();
            this.Hide();
        }

        private void btnCheckOut_Click(object sender, EventArgs e)
        {
            frmCheckOut frontCheckOut = new frmCheckOut();
            frontCheckOut.Show();
            this.Hide();
        }

        private void btnBilling_Click(object sender, EventArgs e)
        {
            frmBilling frontBillingPayment = new frmBilling();
            frontBillingPayment.Show();
            this.Hide();
        }

        private void btnRecords_Click(object sender, EventArgs e)
        {
            frmFrontBillingRecord frontBillingRecord = new frmFrontBillingRecord();
            frontBillingRecord.Show();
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