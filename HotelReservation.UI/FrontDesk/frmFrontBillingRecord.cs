using HotelReservation.Businesslogic.Controller;
using HotelReservation.Model;
using System.Data;

namespace HotelReservation.UI.FrontDesk
{
    public partial class frmFrontBillingRecord : Form
    {
        public frmFrontBillingRecord()
        {
            InitializeComponent();
            ScreenFit.Apply(this);
        }
        private const string DateTimeFormat = "MM/dd/yyyy hh:mm tt";
        private const string StatusCheckedOut = "Checked-Out";

        private DataTable records;

        private void frmFrontBillingRecord_Load(object sender, EventArgs e)
        {
            LoadBillingRecords();
        }

        private void LoadBillingRecords()
        {
            ReservationController controller = new ReservationController();
            records = controller.GetBillingRecords();

            // The most recent check-outs are shown first
            records.DefaultView.Sort = "CheckedOutAt DESC";
            dgvCheckOut.DataSource = records.DefaultView;

            // Read-only grid
            dgvCheckOut.ReadOnly = true;
            dgvCheckOut.AllowUserToAddRows = false;
            dgvCheckOut.AllowUserToDeleteRows = false;
            dgvCheckOut.AllowUserToResizeRows = false;
            dgvCheckOut.MultiSelect = false;
            dgvCheckOut.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvCheckOut.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            // Only these 4 columns are shown. The others stay in the data for later.
            string[] shown = { "GuestName", "PhoneNumber", "CheckInDate", "CheckOutDate" };

            foreach (DataGridViewColumn column in dgvCheckOut.Columns)
                column.Visible = shown.Contains(column.Name);

            dgvCheckOut.Columns["GuestName"].HeaderText = "Guest Name";
            dgvCheckOut.Columns["PhoneNumber"].HeaderText = "Phone Number";
            dgvCheckOut.Columns["CheckInDate"].HeaderText = "Check-In Date";
            dgvCheckOut.Columns["CheckOutDate"].HeaderText = "Check-Out Date";

            dgvCheckOut.Columns["CheckInDate"].DefaultCellStyle.Format = DateTimeFormat;
            dgvCheckOut.Columns["CheckOutDate"].DefaultCellStyle.Format = DateTimeFormat;

            ApplyRecordFilter();
        }

        // Shows only Checked-Out, and also applies the search text
        private void ApplyRecordFilter()
        {
            if (records == null)
                return;

            string filter = $"Status = '{StatusCheckedOut}'";

            string search = EscapeFilter(txtSearch.Text);

            if (search.Length > 0)
            {
                filter += " AND (" +
                          $"GuestName LIKE '%{search}%' OR " +
                          $"PhoneNumber LIKE '%{search}%' OR " +
                          $"ReservationNumber LIKE '%{search}%')";
            }

            records.DefaultView.RowFilter = filter;

            // Count of all the guests who checked out
            lblTotalCheckOut.Text = records.Select($"Status = '{StatusCheckedOut}'").Length.ToString();
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            ApplyRecordFilter();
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
        //  PRINT RECEIPT
        // =====================================================
        private void btnPrint_Click(object sender, EventArgs e)
        {
            if (dgvCheckOut.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a guest first.", "Guest Required",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DataGridViewRow row = dgvCheckOut.SelectedRows[0];

            try
            {
                ReservationController controller = new ReservationController();

                int reservationId = Convert.ToInt32(row.Cells["ReservationID"].Value);
                string number = row.Cells["ReservationNumber"].Value.ToString();
                string guest = row.Cells["GuestName"].Value.ToString();
                string phone = row.Cells["PhoneNumber"].Value?.ToString() ?? "";

                DateTime checkIn = Convert.ToDateTime(row.Cells["CheckInDate"].Value);
                DateTime checkOut = Convert.ToDateTime(row.Cells["CheckOutDate"].Value);
                int nights = Convert.ToInt32(row.Cells["TotalNights"].Value);
                decimal roomTotal = Convert.ToDecimal(row.Cells["TotalPrice"].Value);
                decimal overdue = Convert.ToDecimal(row.Cells["Charges"].Value);

                List<ReservationRoomModel> rooms = controller.GetReservationRooms(reservationId);
                DataTable fees = controller.GetAdditionalFees(reservationId);
                decimal additional = fees.Rows.Cast<DataRow>().Sum(r => Convert.ToDecimal(r["Amount"]));

                // Room transfer text (old room -> new room)
                System.Text.StringBuilder transfer = new System.Text.StringBuilder();
                foreach (DataRow t in controller.GetRoomTransfers(reservationId).Rows)
                {
                    transfer.AppendLine(
                        $"Old room: {t["OldRooms"]}   New room: {t["NewRooms"]}\n" +
                        $"Reason: {t["Reason"]}");
                }

                // Payments: the downpayment, and the balance paid at billing
                decimal previouslyPaid = 0, paidNow = 0;
                foreach (DataRow p in controller.GetPayments(reservationId).Rows)
                {
                    decimal amount = Convert.ToDecimal(p["Amount"]);

                    if (p["PaymentType"].ToString() == "Full Payment")
                        paidNow += amount;
                    else
                        previouslyPaid += amount;
                }

                // The amount handed over and the change are not saved, so the exact payment is shown
                decimal received = paidNow;
                decimal change = 0;

                using (BillingReceiptForm receipt = new BillingReceiptForm(
                    number, guest, phone, rooms, fees, transfer.ToString().TrimEnd(),
                    checkIn, checkOut, nights, roomTotal, overdue, additional,
                    previouslyPaid, paidNow, received, change))
                {
                    receipt.ShowDialog(this);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Receipt Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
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
        private void btnCheckIn_Click(object sender, EventArgs e)
        {
            frmCheckIn formCheckIn = new frmCheckIn();
            formCheckIn.Show();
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
    }
}
