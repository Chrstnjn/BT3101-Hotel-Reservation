namespace HotelReservation.UI.FrontDesk
{
    partial class frmFrontDashboard
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmFrontDashboard));
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle5 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle6 = new DataGridViewCellStyle();
            btnDashboard = new Button();
            btnRoom = new Button();
            btnGuestManagement = new Button();
            btnReservation = new Button();
            btnCheckIn = new Button();
            btnCheckOut = new Button();
            btnBilling = new Button();
            panel5 = new Panel();
            btnDateTo = new Button();
            pnlDateTo = new Panel();
            monthCalendarToDate = new MonthCalendar();
            txtDateDisplayTo = new TextBox();
            label7 = new Label();
            label5 = new Label();
            pnlDateFrom = new Panel();
            monthCalendarFromDate = new MonthCalendar();
            btnDate = new Button();
            txtDateDisplayFrom = new TextBox();
            dgvAvailableRoom = new DataGridView();
            label12 = new Label();
            lblAvailRoom = new Label();
            label10 = new Label();
            panel7 = new Panel();
            label9 = new Label();
            dgvRecentReserve = new DataGridView();
            panel3 = new Panel();
            pictureBox5 = new PictureBox();
            lblTotalCheckOut = new Label();
            label6 = new Label();
            panel4 = new Panel();
            pictureBox4 = new PictureBox();
            lblTotalCheckIn = new Label();
            label8 = new Label();
            panel2 = new Panel();
            pictureBox3 = new PictureBox();
            lblTotalReservation = new Label();
            label4 = new Label();
            panel1 = new Panel();
            pictureBox2 = new PictureBox();
            lblTotalGuest = new Label();
            label1 = new Label();
            panel6 = new Panel();
            label3 = new Label();
            panel8 = new Panel();
            btnRecords = new Button();
            btnLogout = new Button();
            label2 = new Label();
            pictureBox1 = new PictureBox();
            panel5.SuspendLayout();
            pnlDateTo.SuspendLayout();
            pnlDateFrom.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvAvailableRoom).BeginInit();
            panel7.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvRecentReserve).BeginInit();
            panel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox5).BeginInit();
            panel4.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox4).BeginInit();
            panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).BeginInit();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            panel6.SuspendLayout();
            panel8.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // btnDashboard
            // 
            btnDashboard.BackColor = Color.FromArgb(48, 91, 171);
            btnDashboard.FlatStyle = FlatStyle.Popup;
            btnDashboard.Font = new Font("Constantia", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnDashboard.ForeColor = SystemColors.ButtonHighlight;
            btnDashboard.Location = new Point(35, 181);
            btnDashboard.Name = "btnDashboard";
            btnDashboard.Size = new Size(263, 43);
            btnDashboard.TabIndex = 0;
            btnDashboard.Text = "DASHBOARD";
            btnDashboard.UseVisualStyleBackColor = false;
            // 
            // btnRoom
            // 
            btnRoom.BackColor = Color.FromArgb(48, 91, 171);
            btnRoom.FlatStyle = FlatStyle.Popup;
            btnRoom.Font = new Font("Constantia", 9.75F, FontStyle.Bold);
            btnRoom.ForeColor = SystemColors.ButtonHighlight;
            btnRoom.Location = new Point(35, 237);
            btnRoom.Name = "btnRoom";
            btnRoom.Size = new Size(263, 43);
            btnRoom.TabIndex = 1;
            btnRoom.Text = "ROOM";
            btnRoom.UseVisualStyleBackColor = false;
            btnRoom.Click += btnRoom_Click;
            // 
            // btnGuestManagement
            // 
            btnGuestManagement.BackColor = Color.FromArgb(48, 91, 171);
            btnGuestManagement.FlatStyle = FlatStyle.Popup;
            btnGuestManagement.Font = new Font("Constantia", 9.75F, FontStyle.Bold);
            btnGuestManagement.ForeColor = SystemColors.ButtonHighlight;
            btnGuestManagement.Location = new Point(35, 293);
            btnGuestManagement.Name = "btnGuestManagement";
            btnGuestManagement.Size = new Size(263, 43);
            btnGuestManagement.TabIndex = 2;
            btnGuestManagement.Text = "GUEST";
            btnGuestManagement.UseVisualStyleBackColor = false;
            btnGuestManagement.Click += btnGuestManagement_Click;
            // 
            // btnReservation
            // 
            btnReservation.BackColor = Color.FromArgb(48, 91, 171);
            btnReservation.FlatStyle = FlatStyle.Popup;
            btnReservation.Font = new Font("Constantia", 9.75F, FontStyle.Bold);
            btnReservation.ForeColor = SystemColors.ButtonHighlight;
            btnReservation.Location = new Point(35, 348);
            btnReservation.Name = "btnReservation";
            btnReservation.Size = new Size(263, 43);
            btnReservation.TabIndex = 3;
            btnReservation.Text = "RESERVATION";
            btnReservation.UseVisualStyleBackColor = false;
            btnReservation.Click += btnReservation_Click;
            // 
            // btnCheckIn
            // 
            btnCheckIn.BackColor = Color.FromArgb(48, 91, 171);
            btnCheckIn.FlatStyle = FlatStyle.Popup;
            btnCheckIn.Font = new Font("Constantia", 9.75F, FontStyle.Bold);
            btnCheckIn.ForeColor = SystemColors.ButtonHighlight;
            btnCheckIn.Location = new Point(35, 405);
            btnCheckIn.Name = "btnCheckIn";
            btnCheckIn.Size = new Size(263, 43);
            btnCheckIn.TabIndex = 4;
            btnCheckIn.Text = "CHECK IN";
            btnCheckIn.UseVisualStyleBackColor = false;
            btnCheckIn.Click += btnCheckIn_Click;
            // 
            // btnCheckOut
            // 
            btnCheckOut.BackColor = Color.FromArgb(48, 91, 171);
            btnCheckOut.FlatStyle = FlatStyle.Popup;
            btnCheckOut.Font = new Font("Constantia", 9.75F, FontStyle.Bold);
            btnCheckOut.ForeColor = SystemColors.ButtonHighlight;
            btnCheckOut.Location = new Point(35, 463);
            btnCheckOut.Name = "btnCheckOut";
            btnCheckOut.Size = new Size(263, 43);
            btnCheckOut.TabIndex = 5;
            btnCheckOut.Text = "CHECK OUT";
            btnCheckOut.UseVisualStyleBackColor = false;
            btnCheckOut.Click += btnCheckOut_Click;
            // 
            // btnBilling
            // 
            btnBilling.BackColor = Color.FromArgb(48, 91, 171);
            btnBilling.FlatStyle = FlatStyle.Popup;
            btnBilling.Font = new Font("Constantia", 9.75F, FontStyle.Bold);
            btnBilling.ForeColor = SystemColors.ButtonHighlight;
            btnBilling.Location = new Point(35, 521);
            btnBilling.Name = "btnBilling";
            btnBilling.Size = new Size(263, 43);
            btnBilling.TabIndex = 6;
            btnBilling.Text = "BILLING PAYMENT";
            btnBilling.UseVisualStyleBackColor = false;
            btnBilling.Click += btnBilling_Click;
            // 
            // panel5
            // 
            panel5.BackColor = Color.FromArgb(19, 52, 113);
            panel5.Controls.Add(btnDateTo);
            panel5.Controls.Add(pnlDateTo);
            panel5.Controls.Add(txtDateDisplayTo);
            panel5.Controls.Add(label7);
            panel5.Controls.Add(label5);
            panel5.Controls.Add(pnlDateFrom);
            panel5.Controls.Add(btnDate);
            panel5.Controls.Add(txtDateDisplayFrom);
            panel5.Controls.Add(dgvAvailableRoom);
            panel5.Controls.Add(label12);
            panel5.Controls.Add(lblAvailRoom);
            panel5.Controls.Add(label10);
            panel5.Location = new Point(360, 420);
            panel5.Name = "panel5";
            panel5.Size = new Size(753, 598);
            panel5.TabIndex = 11;
            // 
            // btnDateTo
            // 
            btnDateTo.BackColor = Color.White;
            btnDateTo.BackgroundImage = (Image)resources.GetObject("btnDateTo.BackgroundImage");
            btnDateTo.BackgroundImageLayout = ImageLayout.Stretch;
            btnDateTo.FlatStyle = FlatStyle.Flat;
            btnDateTo.ForeColor = Color.Transparent;
            btnDateTo.Image = (Image)resources.GetObject("btnDateTo.Image");
            btnDateTo.Location = new Point(615, 9);
            btnDateTo.Name = "btnDateTo";
            btnDateTo.Size = new Size(21, 21);
            btnDateTo.TabIndex = 42;
            btnDateTo.UseVisualStyleBackColor = false;
            btnDateTo.Click += btnDateTo_Click;
            // 
            // pnlDateTo
            // 
            pnlDateTo.BackColor = SystemColors.ActiveCaption;
            pnlDateTo.Controls.Add(monthCalendarToDate);
            pnlDateTo.Location = new Point(396, 37);
            pnlDateTo.Name = "pnlDateTo";
            pnlDateTo.Size = new Size(243, 178);
            pnlDateTo.TabIndex = 41;
            // 
            // monthCalendarToDate
            // 
            monthCalendarToDate.Location = new Point(9, 9);
            monthCalendarToDate.Name = "monthCalendarToDate";
            monthCalendarToDate.TabIndex = 0;
            monthCalendarToDate.DateSelected += monthCalendarToDate_DateSelected;
            // 
            // txtDateDisplayTo
            // 
            txtDateDisplayTo.Location = new Point(453, 8);
            txtDateDisplayTo.Name = "txtDateDisplayTo";
            txtDateDisplayTo.ReadOnly = true;
            txtDateDisplayTo.Size = new Size(183, 23);
            txtDateDisplayTo.TabIndex = 40;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label7.ForeColor = SystemColors.Control;
            label7.Location = new Point(400, 11);
            label7.Name = "label7";
            label7.Size = new Size(28, 21);
            label7.TabIndex = 38;
            label7.Text = "To";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label5.ForeColor = SystemColors.Control;
            label5.Location = new Point(366, 10);
            label5.Name = "label5";
            label5.Size = new Size(14, 21);
            label5.TabIndex = 37;
            label5.Text = ":";
            // 
            // pnlDateFrom
            // 
            pnlDateFrom.BackColor = SystemColors.ActiveCaption;
            pnlDateFrom.Controls.Add(monthCalendarFromDate);
            pnlDateFrom.Location = new Point(101, 34);
            pnlDateFrom.Name = "pnlDateFrom";
            pnlDateFrom.Size = new Size(243, 178);
            pnlDateFrom.TabIndex = 36;
            // 
            // monthCalendarFromDate
            // 
            monthCalendarFromDate.Location = new Point(9, 9);
            monthCalendarFromDate.Name = "monthCalendarFromDate";
            monthCalendarFromDate.TabIndex = 0;
            monthCalendarFromDate.DateSelected += monthCalendarDate_DateSelected;
            // 
            // btnDate
            // 
            btnDate.BackColor = Color.White;
            btnDate.BackgroundImage = (Image)resources.GetObject("btnDate.BackgroundImage");
            btnDate.BackgroundImageLayout = ImageLayout.Stretch;
            btnDate.FlatStyle = FlatStyle.Flat;
            btnDate.ForeColor = Color.Transparent;
            btnDate.Image = (Image)resources.GetObject("btnDate.Image");
            btnDate.Location = new Point(321, 10);
            btnDate.Name = "btnDate";
            btnDate.Size = new Size(21, 21);
            btnDate.TabIndex = 5;
            btnDate.UseVisualStyleBackColor = false;
            btnDate.Click += btnDate_Click;
            // 
            // txtDateDisplayFrom
            // 
            txtDateDisplayFrom.Location = new Point(159, 9);
            txtDateDisplayFrom.Name = "txtDateDisplayFrom";
            txtDateDisplayFrom.ReadOnly = true;
            txtDateDisplayFrom.Size = new Size(183, 23);
            txtDateDisplayFrom.TabIndex = 6;
            // 
            // dgvAvailableRoom
            // 
            dgvAvailableRoom.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvAvailableRoom.BackgroundColor = SystemColors.ControlLight;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = SystemColors.Control;
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle1.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dgvAvailableRoom.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvAvailableRoom.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = SystemColors.Window;
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dataGridViewCellStyle2.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle2.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            dgvAvailableRoom.DefaultCellStyle = dataGridViewCellStyle2;
            dgvAvailableRoom.Location = new Point(13, 75);
            dgvAvailableRoom.Name = "dgvAvailableRoom";
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = SystemColors.Control;
            dataGridViewCellStyle3.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dataGridViewCellStyle3.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle3.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle3.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.True;
            dgvAvailableRoom.RowHeadersDefaultCellStyle = dataGridViewCellStyle3;
            dgvAvailableRoom.Size = new Size(728, 511);
            dgvAvailableRoom.TabIndex = 4;
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label12.ForeColor = SystemColors.Control;
            label12.Location = new Point(90, 10);
            label12.Name = "label12";
            label12.Size = new Size(49, 21);
            label12.TabIndex = 2;
            label12.Text = "From";
            // 
            // lblAvailRoom
            // 
            lblAvailRoom.AutoSize = true;
            lblAvailRoom.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblAvailRoom.ForeColor = SystemColors.Control;
            lblAvailRoom.Location = new Point(159, 41);
            lblAvailRoom.Name = "lblAvailRoom";
            lblAvailRoom.Size = new Size(19, 21);
            lblAvailRoom.TabIndex = 1;
            lblAvailRoom.Text = "0";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label10.ForeColor = SystemColors.Control;
            label10.Location = new Point(11, 41);
            label10.Name = "label10";
            label10.Size = new Size(127, 21);
            label10.TabIndex = 0;
            label10.Text = "Available room";
            // 
            // panel7
            // 
            panel7.BackColor = Color.FromArgb(19, 52, 113);
            panel7.Controls.Add(label9);
            panel7.Controls.Add(dgvRecentReserve);
            panel7.Location = new Point(1129, 420);
            panel7.Name = "panel7";
            panel7.Size = new Size(753, 598);
            panel7.TabIndex = 13;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label9.ForeColor = SystemColors.Control;
            label9.Location = new Point(29, 23);
            label9.Name = "label9";
            label9.Size = new Size(138, 21);
            label9.TabIndex = 3;
            label9.Text = "Recently Booked";
            // 
            // dgvRecentReserve
            // 
            dgvRecentReserve.BackgroundColor = SystemColors.ControlLight;
            dataGridViewCellStyle4.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = SystemColors.Control;
            dataGridViewCellStyle4.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle4.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle4.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle4.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle4.WrapMode = DataGridViewTriState.True;
            dgvRecentReserve.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle4;
            dgvRecentReserve.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle5.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle5.BackColor = SystemColors.Window;
            dataGridViewCellStyle5.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dataGridViewCellStyle5.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle5.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle5.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle5.WrapMode = DataGridViewTriState.False;
            dgvRecentReserve.DefaultCellStyle = dataGridViewCellStyle5;
            dgvRecentReserve.Location = new Point(13, 75);
            dgvRecentReserve.Name = "dgvRecentReserve";
            dataGridViewCellStyle6.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle6.BackColor = SystemColors.Control;
            dataGridViewCellStyle6.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dataGridViewCellStyle6.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle6.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle6.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle6.WrapMode = DataGridViewTriState.True;
            dgvRecentReserve.RowHeadersDefaultCellStyle = dataGridViewCellStyle6;
            dgvRecentReserve.Size = new Size(728, 511);
            dgvRecentReserve.TabIndex = 1;
            // 
            // panel3
            // 
            panel3.BackColor = Color.White;
            panel3.Controls.Add(pictureBox5);
            panel3.Controls.Add(lblTotalCheckOut);
            panel3.Controls.Add(label6);
            panel3.Location = new Point(360, 270);
            panel3.Name = "panel3";
            panel3.Size = new Size(499, 109);
            panel3.TabIndex = 17;
            // 
            // pictureBox5
            // 
            pictureBox5.BackgroundImageLayout = ImageLayout.Zoom;
            pictureBox5.ErrorImage = null;
            pictureBox5.Image = (Image)resources.GetObject("pictureBox5.Image");
            pictureBox5.InitialImage = null;
            pictureBox5.Location = new Point(6, 6);
            pictureBox5.Name = "pictureBox5";
            pictureBox5.Size = new Size(97, 97);
            pictureBox5.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox5.TabIndex = 13;
            pictureBox5.TabStop = false;
            // 
            // lblTotalCheckOut
            // 
            lblTotalCheckOut.AutoSize = true;
            lblTotalCheckOut.Font = new Font("Segoe UI", 24F, FontStyle.Bold);
            lblTotalCheckOut.ForeColor = Color.FromArgb(19, 52, 113);
            lblTotalCheckOut.Location = new Point(219, 53);
            lblTotalCheckOut.Name = "lblTotalCheckOut";
            lblTotalCheckOut.Size = new Size(38, 45);
            lblTotalCheckOut.TabIndex = 1;
            lblTotalCheckOut.Text = "0";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Constantia", 18F, FontStyle.Bold);
            label6.ForeColor = Color.FromArgb(102, 108, 130);
            label6.Location = new Point(160, 15);
            label6.Name = "label6";
            label6.Size = new Size(156, 29);
            label6.TabIndex = 0;
            label6.Text = "CHECK OUT";
            // 
            // panel4
            // 
            panel4.BackColor = Color.White;
            panel4.Controls.Add(pictureBox4);
            panel4.Controls.Add(lblTotalCheckIn);
            panel4.Controls.Add(label8);
            panel4.Location = new Point(1383, 146);
            panel4.Name = "panel4";
            panel4.Size = new Size(499, 109);
            panel4.TabIndex = 16;
            // 
            // pictureBox4
            // 
            pictureBox4.BackgroundImageLayout = ImageLayout.Zoom;
            pictureBox4.ErrorImage = null;
            pictureBox4.Image = (Image)resources.GetObject("pictureBox4.Image");
            pictureBox4.InitialImage = null;
            pictureBox4.Location = new Point(6, 6);
            pictureBox4.Name = "pictureBox4";
            pictureBox4.Size = new Size(97, 97);
            pictureBox4.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox4.TabIndex = 12;
            pictureBox4.TabStop = false;
            // 
            // lblTotalCheckIn
            // 
            lblTotalCheckIn.AutoSize = true;
            lblTotalCheckIn.Font = new Font("Segoe UI", 24F, FontStyle.Bold);
            lblTotalCheckIn.ForeColor = Color.FromArgb(19, 52, 113);
            lblTotalCheckIn.Location = new Point(219, 52);
            lblTotalCheckIn.Name = "lblTotalCheckIn";
            lblTotalCheckIn.Size = new Size(38, 45);
            lblTotalCheckIn.TabIndex = 1;
            lblTotalCheckIn.Text = "0";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Constantia", 18F, FontStyle.Bold);
            label8.ForeColor = Color.FromArgb(102, 108, 130);
            label8.Location = new Point(174, 10);
            label8.Name = "label8";
            label8.Size = new Size(130, 29);
            label8.TabIndex = 0;
            label8.Text = "CHECK IN";
            // 
            // panel2
            // 
            panel2.BackColor = Color.White;
            panel2.Controls.Add(pictureBox3);
            panel2.Controls.Add(lblTotalReservation);
            panel2.Controls.Add(label4);
            panel2.Location = new Point(872, 146);
            panel2.Name = "panel2";
            panel2.Size = new Size(499, 109);
            panel2.TabIndex = 15;
            // 
            // pictureBox3
            // 
            pictureBox3.BackgroundImageLayout = ImageLayout.Zoom;
            pictureBox3.ErrorImage = null;
            pictureBox3.Image = (Image)resources.GetObject("pictureBox3.Image");
            pictureBox3.InitialImage = null;
            pictureBox3.Location = new Point(6, 6);
            pictureBox3.Name = "pictureBox3";
            pictureBox3.Size = new Size(97, 97);
            pictureBox3.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox3.TabIndex = 11;
            pictureBox3.TabStop = false;
            // 
            // lblTotalReservation
            // 
            lblTotalReservation.AutoSize = true;
            lblTotalReservation.Font = new Font("Segoe UI", 24F, FontStyle.Bold);
            lblTotalReservation.ForeColor = Color.FromArgb(19, 52, 113);
            lblTotalReservation.Location = new Point(232, 52);
            lblTotalReservation.Name = "lblTotalReservation";
            lblTotalReservation.Size = new Size(38, 45);
            lblTotalReservation.TabIndex = 1;
            lblTotalReservation.Text = "0";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Constantia", 18F, FontStyle.Bold);
            label4.ForeColor = Color.FromArgb(102, 108, 130);
            label4.Location = new Point(186, 10);
            label4.Name = "label4";
            label4.Size = new Size(136, 29);
            label4.TabIndex = 0;
            label4.Text = "RESERVED";
            // 
            // panel1
            // 
            panel1.BackColor = Color.White;
            panel1.Controls.Add(pictureBox2);
            panel1.Controls.Add(lblTotalGuest);
            panel1.Controls.Add(label1);
            panel1.Location = new Point(360, 146);
            panel1.Name = "panel1";
            panel1.Size = new Size(499, 109);
            panel1.TabIndex = 14;
            // 
            // pictureBox2
            // 
            pictureBox2.BackgroundImageLayout = ImageLayout.Zoom;
            pictureBox2.ErrorImage = null;
            pictureBox2.Image = (Image)resources.GetObject("pictureBox2.Image");
            pictureBox2.InitialImage = null;
            pictureBox2.Location = new Point(6, 6);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(97, 97);
            pictureBox2.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox2.TabIndex = 10;
            pictureBox2.TabStop = false;
            // 
            // lblTotalGuest
            // 
            lblTotalGuest.AutoSize = true;
            lblTotalGuest.Font = new Font("Segoe UI", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTotalGuest.ForeColor = Color.FromArgb(19, 52, 113);
            lblTotalGuest.Location = new Point(219, 52);
            lblTotalGuest.Name = "lblTotalGuest";
            lblTotalGuest.Size = new Size(38, 45);
            lblTotalGuest.TabIndex = 1;
            lblTotalGuest.Text = "0";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Constantia", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.FromArgb(102, 108, 130);
            label1.Location = new Point(149, 10);
            label1.Name = "label1";
            label1.Size = new Size(176, 29);
            label1.TabIndex = 0;
            label1.Text = "TOTAL GUEST";
            // 
            // panel6
            // 
            panel6.BackColor = Color.FromArgb(7, 31, 77);
            panel6.Controls.Add(label3);
            panel6.Location = new Point(334, -1);
            panel6.Name = "panel6";
            panel6.Size = new Size(1572, 108);
            panel6.TabIndex = 18;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Constantia", 21.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.White;
            label3.Location = new Point(32, 36);
            label3.Name = "label3";
            label3.Size = new Size(325, 36);
            label3.TabIndex = 0;
            label3.Text = "Front Desk Dashboard";
            // 
            // panel8
            // 
            panel8.BackColor = Color.FromArgb(19, 52, 113);
            panel8.Controls.Add(btnRecords);
            panel8.Controls.Add(btnLogout);
            panel8.Controls.Add(label2);
            panel8.Controls.Add(pictureBox1);
            panel8.Controls.Add(btnDashboard);
            panel8.Controls.Add(btnRoom);
            panel8.Controls.Add(btnGuestManagement);
            panel8.Controls.Add(btnReservation);
            panel8.Controls.Add(btnCheckIn);
            panel8.Controls.Add(btnCheckOut);
            panel8.Controls.Add(btnBilling);
            panel8.Location = new Point(0, -1);
            panel8.Name = "panel8";
            panel8.Size = new Size(336, 1044);
            panel8.TabIndex = 19;
            // 
            // btnRecords
            // 
            btnRecords.BackColor = Color.FromArgb(48, 91, 171);
            btnRecords.FlatStyle = FlatStyle.Popup;
            btnRecords.Font = new Font("Constantia", 9.75F, FontStyle.Bold);
            btnRecords.ForeColor = SystemColors.ButtonHighlight;
            btnRecords.Location = new Point(35, 579);
            btnRecords.Name = "btnRecords";
            btnRecords.Size = new Size(263, 43);
            btnRecords.TabIndex = 54;
            btnRecords.Text = "BOOKED RECORDS";
            btnRecords.UseVisualStyleBackColor = false;
            btnRecords.Click += btnRecords_Click;
            // 
            // btnLogout
            // 
            btnLogout.BackColor = Color.FromArgb(255, 100, 100);
            btnLogout.FlatStyle = FlatStyle.Popup;
            btnLogout.Font = new Font("Constantia", 9.75F, FontStyle.Bold);
            btnLogout.ForeColor = SystemColors.ButtonHighlight;
            btnLogout.Location = new Point(35, 973);
            btnLogout.Name = "btnLogout";
            btnLogout.Size = new Size(263, 43);
            btnLogout.TabIndex = 53;
            btnLogout.Text = "LOGOUT";
            btnLogout.UseVisualStyleBackColor = false;
            btnLogout.Click += btnLogout_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.FromArgb(101, 138, 208);
            label2.Location = new Point(27, 160);
            label2.Name = "label2";
            label2.Size = new Size(86, 15);
            label2.TabIndex = 9;
            label2.Text = "NAVIGATIONS";
            // 
            // pictureBox1
            // 
            pictureBox1.BackColor = Color.FromArgb(215, 218, 224);
            pictureBox1.BackgroundImage = (Image)resources.GetObject("pictureBox1.BackgroundImage");
            pictureBox1.BackgroundImageLayout = ImageLayout.Zoom;
            pictureBox1.ErrorImage = (Image)resources.GetObject("pictureBox1.ErrorImage");
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.InitialImage = (Image)resources.GetObject("pictureBox1.InitialImage");
            pictureBox1.Location = new Point(35, 15);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(263, 93);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 8;
            pictureBox1.TabStop = false;
            // 
            // frmFrontDashboard
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ControlLight;
            ClientSize = new Size(1904, 1041);
            Controls.Add(panel6);
            Controls.Add(panel8);
            Controls.Add(panel3);
            Controls.Add(panel2);
            Controls.Add(panel4);
            Controls.Add(panel1);
            Controls.Add(panel7);
            Controls.Add(panel5);
            Name = "frmFrontDashboard";
            StartPosition = FormStartPosition.CenterScreen;
            Load += frmFrontDashboard_Load;
            panel5.ResumeLayout(false);
            panel5.PerformLayout();
            pnlDateTo.ResumeLayout(false);
            pnlDateFrom.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvAvailableRoom).EndInit();
            panel7.ResumeLayout(false);
            panel7.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvRecentReserve).EndInit();
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox5).EndInit();
            panel4.ResumeLayout(false);
            panel4.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox4).EndInit();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).EndInit();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            panel6.ResumeLayout(false);
            panel6.PerformLayout();
            panel8.ResumeLayout(false);
            panel8.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Button btnDashboard;
        private Button btnRoom;
        private Button btnGuestManagement;
        private Button btnReservation;
        private Button btnCheckIn;
        private Button btnCheckOut;
        private Button btnBilling;
        private Panel panel5;
        private Panel panel7;
        private Panel panel3;
        private Label lblTotalCheckOut;
        private Label label6;
        private Panel panel4;
        private Label lblTotalCheckIn;
        private Label label8;
        private Panel panel2;
        private Label lblTotalReservation;
        private Label label4;
        private Panel panel1;
        private Label lblTotalGuest;
        private Label label1;
        private DataGridView dgvAvailableRoom;
        private Label label12;
        private Label lblAvailRoom;
        private Label label10;
        private DataGridView dgvRecentReserve;
        private Label label9;
        private Panel panel6;
        private Panel panel8;
        private PictureBox pictureBox1;
        private Label label2;
        private PictureBox pictureBox5;
        private PictureBox pictureBox4;
        private PictureBox pictureBox3;
        private PictureBox pictureBox2;
        private Label label3;
        private Button btnLogout;
        private Button btnRecords;
        private Button btnDate;
        private TextBox txtDateDisplayFrom;
        private Panel pnlDateFrom;
        private MonthCalendar monthCalendarFromDate;
        private Label label7;
        private Label label5;
        private Panel pnlDateTo;
        private MonthCalendar monthCalendarToDate;
        private TextBox txtDateDisplayTo;
        private Button btnDateTo;
    }
}