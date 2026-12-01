using HotelReservation.Businesslogic.Controller;
using HotelReservation.Businesslogic.Repository;
using System.Data;

namespace HotelReservation.UI.Admin
{
    public partial class frmAdminDashboard : Form
    {
        public frmAdminDashboard()
        {
            InitializeComponent();
            ScreenFit.Apply(this);
        }
        private const string PesoFormat = "₱#,##0.00";
        private const string DateTimeFormat = "MM/dd/yyyy hh:mm tt";

        private void frmAdminDashboard_Load(object sender, EventArgs e)
        {
            LoadCards();
            LoadAvailableRooms();
            LoadRecentBooked();
            LoadTotalRooms();
            LoadTotalGuests();
        }

        // =====================================================
        //  CARDS: Total Rooms, Total Guest, Total Booked, Total Billed
        // =====================================================
        private void LoadCards()
        {
            RoomRepository roomRepo = new RoomRepository();
            GuestRepository guestRepo = new GuestRepository();
            ReservationController controller = new ReservationController();

            lblAvailable.Text = roomRepo.GetRooms().Rows.Count.ToString();
            lblTotalGuest.Text = guestRepo.GetGuests().Rows.Count.ToString();

            //booked
            DataTable reservations = controller.GetReservations();
            int CReserved = Convert.ToInt32(reservations.Select("Status = 'Reserved'").Length.ToString());
            int CCheckIn = Convert.ToInt32(reservations.Select("Status = 'Checked-In'").Length.ToString());
            int totalBooked = CReserved + CCheckIn;
            lblTotalReservation.Text = totalBooked.ToString();

            // Total checked-out guests
            DataTable billing = controller.GetBillingRecords();
            lblTotalRecords.Text = billing.Rows.Count.ToString();
        }

        // =====================================================
        //  AVAILABLE (rooms that are free today, from 1:00 PM)
        // =====================================================
        private void LoadAvailableRooms()
        {
            ReservationController controller = new ReservationController();
            DataTable dt = controller.GetAvailableRooms(DateTime.Today);

            dgvAvailable.DataSource = dt;

            dgvAvailable.ReadOnly = true;
            dgvAvailable.AllowUserToAddRows = false;
            dgvAvailable.AllowUserToDeleteRows = false;
            dgvAvailable.AllowUserToResizeRows = false;
            dgvAvailable.MultiSelect = false;
            dgvAvailable.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvAvailable.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            dgvAvailable.Columns["RoomID"].Visible = false;

            dgvAvailable.Columns["RoomNumber"].HeaderText = "Room No.";
            dgvAvailable.Columns["RoomTypeName"].HeaderText = "Room Type";
            dgvAvailable.Columns["NumberOfBeds"].HeaderText = "Beds";
            dgvAvailable.Columns["NumberOfPersons"].HeaderText = "Max Guests";
            dgvAvailable.Columns["PricePerNight"].HeaderText = "Price/Night";

            dgvAvailable.Columns["PricePerNight"].DefaultCellStyle.Format = PesoFormat;

            dgvAvailable.ClearSelection();

            lblAvailable.Text = dt.Rows.Count.ToString();
        }

        // =====================================================
        //  RECENTLY BOOKED (Reserved, Checked-In, Checked-Out)
        //  Shows ALL the rooms of the reservation (same as Check In / Check Out)
        // =====================================================
        private void LoadRecentBooked()
        {
            ReservationController controller = new ReservationController();
            DataTable dt = controller.GetRecentActivity();

            string[] allowed = { "Reserved", "Checked-In", "Checked-Out" };

            // Latest 10 only (always sorted, even when there are 10 or fewer rows)
            var latest = dt.AsEnumerable()
                           .Where(r => allowed.Contains(r.Field<string>("Status")))
                           .OrderByDescending(r => r.Field<DateTime>("ActivityDate"))
                           .Take(10)
                           .ToList();

            DataTable recent10 = dt.Clone();
            foreach (DataRow r in latest)
                recent10.ImportRow(r);

            // All rooms + room types of each reservation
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

            dgvRecentBooked.DataSource = recent10;

            dgvRecentBooked.ReadOnly = true;
            dgvRecentBooked.AllowUserToAddRows = false;
            dgvRecentBooked.AllowUserToDeleteRows = false;
            dgvRecentBooked.AllowUserToResizeRows = false;
            dgvRecentBooked.MultiSelect = false;
            dgvRecentBooked.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvRecentBooked.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            dgvRecentBooked.Columns["ReservationID"].Visible = false;

            dgvRecentBooked.Columns["GuestName"].HeaderText = "Guest Name";
            dgvRecentBooked.Columns["RoomNumber"].HeaderText = "Room No.";
            dgvRecentBooked.Columns["RoomTypeName"].HeaderText = "Room Type";
            dgvRecentBooked.Columns["Status"].HeaderText = "Status";
            dgvRecentBooked.Columns["ActivityDate"].HeaderText = "Date & Time";

            // Column widths so the longer texts are not cut off
            dgvRecentBooked.Columns["GuestName"].FillWeight = 100;
            dgvRecentBooked.Columns["RoomNumber"].FillWeight = 110;
            dgvRecentBooked.Columns["RoomTypeName"].FillWeight = 160;
            dgvRecentBooked.Columns["Status"].FillWeight = 90;
            dgvRecentBooked.Columns["ActivityDate"].FillWeight = 130;

            dgvRecentBooked.Columns["ActivityDate"].DefaultCellStyle.Format = DateTimeFormat;

            foreach (DataGridViewRow row in dgvRecentBooked.Rows)
            {
                string status = row.Cells["Status"].Value?.ToString();

                row.Cells["Status"].Style.ForeColor = status switch
                {
                    "Reserved" => Color.DarkOrange,
                    "Checked-In" => Color.Green,
                    "Checked-Out" => Color.SteelBlue,
                    _ => Color.Black
                };

                // Hover to see the full room list
                row.Cells["RoomNumber"].ToolTipText = row.Cells["RoomNumber"].Value?.ToString();
                row.Cells["RoomTypeName"].ToolTipText = row.Cells["RoomTypeName"].Value?.ToString();
            }

            dgvRecentBooked.ClearSelection();
        }

        private void btnRoom_Click(object sender, EventArgs e)
        {
            frmRoomManagement adminRoom = new frmRoomManagement();
            adminRoom.Show();
            this.Hide();
        }

        private void LoadTotalRooms()
        {
            RoomRepository repo = new RoomRepository();

            lblTotalRoom.Text = repo.GetTotalRooms().Rows.Count.ToString();
        }

        private void LoadTotalGuests()
        {
            GuestRepository guestrepos = new GuestRepository();
            lblTotalGuest.Text = guestrepos.GetGuests().Rows.Count.ToString();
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
        private void btnGuest_Click(object sender, EventArgs e)
        {
            frmAdminGuest adminGuest = new frmAdminGuest();
            adminGuest.Show();
            this.Hide();
        }

        private void btnRecords_Click(object sender, EventArgs e)
        {
            frmAdminBillingRecords adminBillingRecords = new frmAdminBillingRecords();
            adminBillingRecords.Show();
            this.Hide();
        }

        private void btnReserved_Click(object sender, EventArgs e)
        {
            frmAdminReserved adminReserved = new frmAdminReserved();
            adminReserved.Show();
            this.Hide();
        }
    }
}