namespace HotelReservation.UI.FrontDesk
{
    partial class frmBilling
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
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmBilling));
            pnlFeeAdd = new Panel();
            numFeeAmount = new NumericUpDown();
            label11 = new Label();
            cmbReasons = new ComboBox();
            txtAdditionReason = new TextBox();
            label24 = new Label();
            btnFeeCancel = new Button();
            btnFeeProcess = new Button();
            panel1 = new Panel();
            label23 = new Label();
            panel13 = new Panel();
            txtNoOfGuest = new TextBox();
            label28 = new Label();
            label29 = new Label();
            label53 = new Label();
            txtReservationID = new TextBox();
            txtFullName = new TextBox();
            panel15 = new Panel();
            label30 = new Label();
            panel7 = new Panel();
            label19 = new Label();
            panel12 = new Panel();
            label54 = new Label();
            lblPaymentPriceHeader = new Label();
            pnlDescription = new Panel();
            lblDescription = new Label();
            dgvReservationList = new DataGridView();
            txtSearch = new TextBox();
            panel4 = new Panel();
            label10 = new Label();
            panel22 = new Panel();
            label20 = new Label();
            lblGuest = new Label();
            lblCheckOutDate = new Label();
            label12 = new Label();
            label14 = new Label();
            lblCheckInDate = new Label();
            panel5 = new Panel();
            pictureBox1 = new PictureBox();
            label5 = new Label();
            btnDashboard = new Button();
            btnBRecords = new Button();
            btnRoom = new Button();
            btnGuestManagement = new Button();
            btnReservation = new Button();
            btnCheckIn = new Button();
            btnCheckOut = new Button();
            btnLogout = new Button();
            btnBilling = new Button();
            pnlPayment = new Panel();
            btnClear = new Button();
            txtPaymentMethod = new TextBox();
            panel14 = new Panel();
            label15 = new Label();
            lblAmountHeader = new Label();
            btnAddService = new Button();
            pnlFeeList = new Panel();
            lblAdditionalList = new Label();
            panel3 = new Panel();
            lblFeeAmount = new Label();
            label9 = new Label();
            lblSOverdue = new Label();
            label6 = new Label();
            lblSTotalCharge = new Label();
            lblSTotalPaid = new Label();
            label4 = new Label();
            label3 = new Label();
            panel9 = new Panel();
            label8 = new Label();
            label2 = new Label();
            btnDpProcess = new Button();
            panel2 = new Panel();
            lblBalance = new Label();
            label7 = new Label();
            lblChange = new Label();
            panel8 = new Panel();
            lblPdTotalNights = new Label();
            label22 = new Label();
            lblPdRate = new Label();
            label26 = new Label();
            label42 = new Label();
            label18 = new Label();
            label44 = new Label();
            numPaymentReceived = new NumericUpDown();
            label43 = new Label();
            panel10 = new Panel();
            label13 = new Label();
            panel6 = new Panel();
            label1 = new Label();
            pnlFeeAdd.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numFeeAmount).BeginInit();
            panel1.SuspendLayout();
            panel13.SuspendLayout();
            panel15.SuspendLayout();
            panel7.SuspendLayout();
            panel12.SuspendLayout();
            pnlDescription.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvReservationList).BeginInit();
            panel4.SuspendLayout();
            panel22.SuspendLayout();
            panel5.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            pnlPayment.SuspendLayout();
            panel14.SuspendLayout();
            pnlFeeList.SuspendLayout();
            panel3.SuspendLayout();
            panel9.SuspendLayout();
            panel2.SuspendLayout();
            panel8.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numPaymentReceived).BeginInit();
            panel10.SuspendLayout();
            panel6.SuspendLayout();
            SuspendLayout();
            // 
            // pnlFeeAdd
            // 
            pnlFeeAdd.BackColor = SystemColors.ActiveCaption;
            pnlFeeAdd.Controls.Add(numFeeAmount);
            pnlFeeAdd.Controls.Add(label11);
            pnlFeeAdd.Controls.Add(cmbReasons);
            pnlFeeAdd.Controls.Add(txtAdditionReason);
            pnlFeeAdd.Controls.Add(label24);
            pnlFeeAdd.Controls.Add(btnFeeCancel);
            pnlFeeAdd.Controls.Add(btnFeeProcess);
            pnlFeeAdd.Controls.Add(panel1);
            pnlFeeAdd.Controls.Add(panel13);
            pnlFeeAdd.Controls.Add(panel15);
            pnlFeeAdd.Font = new Font("Calibri", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            pnlFeeAdd.Location = new Point(1282, 130);
            pnlFeeAdd.Name = "pnlFeeAdd";
            pnlFeeAdd.Size = new Size(602, 585);
            pnlFeeAdd.TabIndex = 89;
            // 
            // numFeeAmount
            // 
            numFeeAmount.Font = new Font("Calibri", 14.25F, FontStyle.Bold);
            numFeeAmount.Location = new Point(16, 482);
            numFeeAmount.Name = "numFeeAmount";
            numFeeAmount.Size = new Size(571, 31);
            numFeeAmount.TabIndex = 85;
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Font = new Font("Calibri", 14.25F, FontStyle.Bold);
            label11.ForeColor = SystemColors.ActiveCaptionText;
            label11.Location = new Point(17, 456);
            label11.Name = "label11";
            label11.Size = new Size(205, 23);
            label11.TabIndex = 84;
            label11.Text = "Addtional Fee's Amount:";
            // 
            // cmbReasons
            // 
            cmbReasons.Font = new Font("Calibri", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cmbReasons.FormattingEnabled = true;
            cmbReasons.Location = new Point(16, 315);
            cmbReasons.Name = "cmbReasons";
            cmbReasons.Size = new Size(571, 27);
            cmbReasons.TabIndex = 83;
            // 
            // txtAdditionReason
            // 
            txtAdditionReason.Font = new Font("Calibri", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtAdditionReason.Location = new Point(16, 348);
            txtAdditionReason.Multiline = true;
            txtAdditionReason.Name = "txtAdditionReason";
            txtAdditionReason.Size = new Size(571, 93);
            txtAdditionReason.TabIndex = 82;
            // 
            // label24
            // 
            label24.AutoSize = true;
            label24.Font = new Font("Calibri", 14.25F, FontStyle.Bold);
            label24.ForeColor = SystemColors.ActiveCaptionText;
            label24.Location = new Point(12, 291);
            label24.Name = "label24";
            label24.Size = new Size(73, 23);
            label24.TabIndex = 81;
            label24.Text = "Reason:";
            // 
            // btnFeeCancel
            // 
            btnFeeCancel.BackColor = Color.Firebrick;
            btnFeeCancel.FlatStyle = FlatStyle.Flat;
            btnFeeCancel.Font = new Font("Calibri", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnFeeCancel.ForeColor = SystemColors.ButtonHighlight;
            btnFeeCancel.Location = new Point(502, 533);
            btnFeeCancel.Name = "btnFeeCancel";
            btnFeeCancel.Size = new Size(82, 38);
            btnFeeCancel.TabIndex = 57;
            btnFeeCancel.Text = "Cancel";
            btnFeeCancel.UseVisualStyleBackColor = false;
            btnFeeCancel.Click += btnFeeCancel_Click;
            // 
            // btnFeeProcess
            // 
            btnFeeProcess.BackColor = Color.OliveDrab;
            btnFeeProcess.FlatStyle = FlatStyle.Flat;
            btnFeeProcess.Font = new Font("Calibri", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnFeeProcess.ForeColor = SystemColors.ButtonFace;
            btnFeeProcess.Location = new Point(402, 533);
            btnFeeProcess.Name = "btnFeeProcess";
            btnFeeProcess.Size = new Size(82, 38);
            btnFeeProcess.TabIndex = 56;
            btnFeeProcess.Text = "Process";
            btnFeeProcess.UseVisualStyleBackColor = false;
            btnFeeProcess.Click += btnFeeProcess_Click;
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(48, 91, 171);
            panel1.Controls.Add(label23);
            panel1.Location = new Point(15, 89);
            panel1.Name = "panel1";
            panel1.Size = new Size(572, 45);
            panel1.TabIndex = 80;
            // 
            // label23
            // 
            label23.AutoSize = true;
            label23.Font = new Font("Calibri", 14.25F, FontStyle.Bold);
            label23.ForeColor = SystemColors.ButtonFace;
            label23.Location = new Point(14, 11);
            label23.Name = "label23";
            label23.Size = new Size(84, 23);
            label23.TabIndex = 44;
            label23.Text = "Summary";
            // 
            // panel13
            // 
            panel13.BackColor = SystemColors.ControlLight;
            panel13.Controls.Add(txtNoOfGuest);
            panel13.Controls.Add(label28);
            panel13.Controls.Add(label29);
            panel13.Controls.Add(label53);
            panel13.Controls.Add(txtReservationID);
            panel13.Controls.Add(txtFullName);
            panel13.Location = new Point(15, 123);
            panel13.Name = "panel13";
            panel13.Size = new Size(572, 144);
            panel13.TabIndex = 57;
            // 
            // txtNoOfGuest
            // 
            txtNoOfGuest.Font = new Font("Calibri", 12F, FontStyle.Bold);
            txtNoOfGuest.Location = new Point(144, 99);
            txtNoOfGuest.Name = "txtNoOfGuest";
            txtNoOfGuest.ReadOnly = true;
            txtNoOfGuest.Size = new Size(186, 27);
            txtNoOfGuest.TabIndex = 41;
            // 
            // label28
            // 
            label28.AutoSize = true;
            label28.BackColor = SystemColors.ControlLight;
            label28.Font = new Font("Calibri", 12F, FontStyle.Bold);
            label28.Location = new Point(23, 33);
            label28.Name = "label28";
            label28.Size = new Size(111, 19);
            label28.TabIndex = 40;
            label28.Text = "Reservation ID:";
            // 
            // label29
            // 
            label29.AutoSize = true;
            label29.BackColor = SystemColors.ControlLight;
            label29.Font = new Font("Calibri", 12F, FontStyle.Bold);
            label29.Location = new Point(23, 66);
            label29.Name = "label29";
            label29.Size = new Size(81, 19);
            label29.TabIndex = 39;
            label29.Text = "Full Name:";
            // 
            // label53
            // 
            label53.AutoSize = true;
            label53.BackColor = SystemColors.ControlLight;
            label53.Font = new Font("Calibri", 12F, FontStyle.Bold);
            label53.Location = new Point(23, 99);
            label53.Name = "label53";
            label53.Size = new Size(98, 19);
            label53.TabIndex = 34;
            label53.Text = "No. of Guest:";
            // 
            // txtReservationID
            // 
            txtReservationID.Font = new Font("Calibri", 12F, FontStyle.Bold);
            txtReservationID.Location = new Point(144, 21);
            txtReservationID.Name = "txtReservationID";
            txtReservationID.ReadOnly = true;
            txtReservationID.Size = new Size(186, 27);
            txtReservationID.TabIndex = 5;
            // 
            // txtFullName
            // 
            txtFullName.Font = new Font("Calibri", 12F, FontStyle.Bold);
            txtFullName.Location = new Point(144, 58);
            txtFullName.Name = "txtFullName";
            txtFullName.ReadOnly = true;
            txtFullName.Size = new Size(186, 27);
            txtFullName.TabIndex = 7;
            // 
            // panel15
            // 
            panel15.BackColor = Color.FromArgb(7, 31, 77);
            panel15.Controls.Add(label30);
            panel15.Location = new Point(-14, 0);
            panel15.Name = "panel15";
            panel15.Size = new Size(638, 80);
            panel15.TabIndex = 78;
            // 
            // label30
            // 
            label30.AutoSize = true;
            label30.Font = new Font("Constantia", 21.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label30.ForeColor = SystemColors.ButtonFace;
            label30.Location = new Point(31, 23);
            label30.Name = "label30";
            label30.Size = new Size(230, 36);
            label30.TabIndex = 44;
            label30.Text = "Additional Fees";
            // 
            // panel7
            // 
            panel7.BackColor = Color.FromArgb(48, 91, 171);
            panel7.Controls.Add(label19);
            panel7.Controls.Add(panel12);
            panel7.Controls.Add(pnlDescription);
            panel7.Controls.Add(dgvReservationList);
            panel7.Controls.Add(txtSearch);
            panel7.Controls.Add(panel4);
            panel7.Location = new Point(357, 128);
            panel7.Name = "panel7";
            panel7.Size = new Size(909, 892);
            panel7.TabIndex = 88;
            // 
            // label19
            // 
            label19.AutoSize = true;
            label19.Font = new Font("Calibri", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label19.ForeColor = Color.White;
            label19.Location = new Point(28, 25);
            label19.Name = "label19";
            label19.Size = new Size(110, 29);
            label19.TabIndex = 78;
            label19.Text = "Guest List";
            // 
            // panel12
            // 
            panel12.BackColor = Color.FromArgb(7, 31, 77);
            panel12.Controls.Add(label54);
            panel12.Controls.Add(lblPaymentPriceHeader);
            panel12.Location = new Point(429, 646);
            panel12.Name = "panel12";
            panel12.Size = new Size(452, 41);
            panel12.TabIndex = 53;
            // 
            // label54
            // 
            label54.AutoSize = true;
            label54.Font = new Font("Calibri", 14.25F, FontStyle.Bold);
            label54.ForeColor = SystemColors.ButtonFace;
            label54.Location = new Point(12, 8);
            label54.Name = "label54";
            label54.Size = new Size(151, 23);
            label54.TabIndex = 44;
            label54.Text = "Room Description";
            // 
            // lblPaymentPriceHeader
            // 
            lblPaymentPriceHeader.AutoSize = true;
            lblPaymentPriceHeader.Font = new Font("Calibri", 14.25F, FontStyle.Bold);
            lblPaymentPriceHeader.ForeColor = SystemColors.ButtonFace;
            lblPaymentPriceHeader.Location = new Point(297, 10);
            lblPaymentPriceHeader.Name = "lblPaymentPriceHeader";
            lblPaymentPriceHeader.Size = new Size(74, 23);
            lblPaymentPriceHeader.TabIndex = 45;
            lblPaymentPriceHeader.Text = "Amount";
            // 
            // pnlDescription
            // 
            pnlDescription.BackColor = Color.FromArgb(224, 224, 224);
            pnlDescription.Controls.Add(lblDescription);
            pnlDescription.Location = new Point(429, 682);
            pnlDescription.Name = "pnlDescription";
            pnlDescription.Size = new Size(452, 177);
            pnlDescription.TabIndex = 56;
            // 
            // lblDescription
            // 
            lblDescription.AutoSize = true;
            lblDescription.Font = new Font("Calibri", 14.25F, FontStyle.Bold);
            lblDescription.Location = new Point(12, 17);
            lblDescription.Name = "lblDescription";
            lblDescription.Size = new Size(16, 23);
            lblDescription.TabIndex = 54;
            lblDescription.Text = "-";
            // 
            // dgvReservationList
            // 
            dgvReservationList.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvReservationList.BackgroundColor = SystemColors.ActiveCaption;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = SystemColors.Control;
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle1.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dgvReservationList.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvReservationList.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = SystemColors.Window;
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 11.25F);
            dataGridViewCellStyle2.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle2.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            dgvReservationList.DefaultCellStyle = dataGridViewCellStyle2;
            dgvReservationList.Location = new Point(27, 115);
            dgvReservationList.Name = "dgvReservationList";
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = SystemColors.Control;
            dataGridViewCellStyle3.Font = new Font("Segoe UI", 11.25F);
            dataGridViewCellStyle3.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle3.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle3.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.True;
            dgvReservationList.RowHeadersDefaultCellStyle = dataGridViewCellStyle3;
            dgvReservationList.Size = new Size(854, 511);
            dgvReservationList.TabIndex = 68;
            dgvReservationList.SelectionChanged += dgvReservationList_SelectionChanged;
            // 
            // txtSearch
            // 
            txtSearch.Font = new Font("Segoe UI", 18F);
            txtSearch.Location = new Point(28, 70);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(854, 39);
            txtSearch.TabIndex = 52;
            // 
            // panel4
            // 
            panel4.BackColor = Color.FromArgb(224, 224, 224);
            panel4.Controls.Add(label10);
            panel4.Controls.Add(panel22);
            panel4.Controls.Add(lblGuest);
            panel4.Controls.Add(lblCheckOutDate);
            panel4.Controls.Add(label12);
            panel4.Controls.Add(label14);
            panel4.Controls.Add(lblCheckInDate);
            panel4.Location = new Point(27, 646);
            panel4.Name = "panel4";
            panel4.Size = new Size(396, 212);
            panel4.TabIndex = 69;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Calibri", 14.25F, FontStyle.Bold);
            label10.Location = new Point(14, 75);
            label10.Name = "label10";
            label10.Size = new Size(95, 23);
            label10.TabIndex = 46;
            label10.Text = "Full Name:";
            // 
            // panel22
            // 
            panel22.BackColor = Color.FromArgb(7, 31, 77);
            panel22.Controls.Add(label20);
            panel22.Location = new Point(1, -3);
            panel22.Name = "panel22";
            panel22.Size = new Size(395, 53);
            panel22.TabIndex = 79;
            // 
            // label20
            // 
            label20.AutoSize = true;
            label20.Font = new Font("Constantia", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label20.ForeColor = SystemColors.ButtonHighlight;
            label20.Location = new Point(13, 10);
            label20.Name = "label20";
            label20.Size = new Size(235, 29);
            label20.TabIndex = 55;
            label20.Text = "Reservation Details";
            // 
            // lblGuest
            // 
            lblGuest.AutoSize = true;
            lblGuest.Font = new Font("Calibri", 14.25F, FontStyle.Bold);
            lblGuest.Location = new Point(167, 75);
            lblGuest.Name = "lblGuest";
            lblGuest.Size = new Size(16, 23);
            lblGuest.TabIndex = 51;
            lblGuest.Text = "-";
            // 
            // lblCheckOutDate
            // 
            lblCheckOutDate.AutoSize = true;
            lblCheckOutDate.Font = new Font("Calibri", 14.25F, FontStyle.Bold);
            lblCheckOutDate.Location = new Point(167, 158);
            lblCheckOutDate.Name = "lblCheckOutDate";
            lblCheckOutDate.Size = new Size(16, 23);
            lblCheckOutDate.TabIndex = 54;
            lblCheckOutDate.Text = "-";
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Font = new Font("Calibri", 14.25F, FontStyle.Bold);
            label12.Location = new Point(14, 118);
            label12.Name = "label12";
            label12.Size = new Size(82, 23);
            label12.TabIndex = 48;
            label12.Text = "Check-In:";
            // 
            // label14
            // 
            label14.AutoSize = true;
            label14.Font = new Font("Calibri", 14.25F, FontStyle.Bold);
            label14.Location = new Point(14, 158);
            label14.Name = "label14";
            label14.Size = new Size(97, 23);
            label14.TabIndex = 49;
            label14.Text = "Check-Out:";
            // 
            // lblCheckInDate
            // 
            lblCheckInDate.AutoSize = true;
            lblCheckInDate.Font = new Font("Calibri", 14.25F, FontStyle.Bold);
            lblCheckInDate.Location = new Point(167, 118);
            lblCheckInDate.Name = "lblCheckInDate";
            lblCheckInDate.Size = new Size(16, 23);
            lblCheckInDate.TabIndex = 53;
            lblCheckInDate.Text = "-";
            // 
            // panel5
            // 
            panel5.BackColor = Color.FromArgb(19, 52, 113);
            panel5.Controls.Add(pictureBox1);
            panel5.Controls.Add(label5);
            panel5.Controls.Add(btnDashboard);
            panel5.Controls.Add(btnBRecords);
            panel5.Controls.Add(btnRoom);
            panel5.Controls.Add(btnGuestManagement);
            panel5.Controls.Add(btnReservation);
            panel5.Controls.Add(btnCheckIn);
            panel5.Controls.Add(btnCheckOut);
            panel5.Controls.Add(btnLogout);
            panel5.Controls.Add(btnBilling);
            panel5.Location = new Point(-1, -2);
            panel5.Name = "panel5";
            panel5.Size = new Size(336, 1044);
            panel5.TabIndex = 86;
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
            pictureBox1.TabIndex = 72;
            pictureBox1.TabStop = false;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.ForeColor = Color.FromArgb(101, 138, 208);
            label5.Location = new Point(27, 160);
            label5.Name = "label5";
            label5.Size = new Size(86, 15);
            label5.TabIndex = 71;
            label5.Text = "NAVIGATIONS";
            // 
            // btnDashboard
            // 
            btnDashboard.BackColor = Color.FromArgb(48, 91, 171);
            btnDashboard.FlatStyle = FlatStyle.Popup;
            btnDashboard.Font = new Font("Constantia", 9.75F, FontStyle.Bold);
            btnDashboard.ForeColor = SystemColors.ButtonHighlight;
            btnDashboard.Location = new Point(35, 181);
            btnDashboard.Name = "btnDashboard";
            btnDashboard.Size = new Size(263, 43);
            btnDashboard.TabIndex = 44;
            btnDashboard.Text = "DASHBOARD";
            btnDashboard.UseVisualStyleBackColor = false;
            btnDashboard.Click += btnDashboard_Click;
            // 
            // btnBRecords
            // 
            btnBRecords.BackColor = Color.FromArgb(48, 91, 171);
            btnBRecords.FlatStyle = FlatStyle.Popup;
            btnBRecords.Font = new Font("Constantia", 9.75F, FontStyle.Bold);
            btnBRecords.ForeColor = SystemColors.ButtonHighlight;
            btnBRecords.Location = new Point(35, 579);
            btnBRecords.Name = "btnBRecords";
            btnBRecords.Size = new Size(263, 43);
            btnBRecords.TabIndex = 70;
            btnBRecords.Text = "BOOKED RECORDS";
            btnBRecords.UseVisualStyleBackColor = false;
            btnBRecords.Click += btnBRecords_Click;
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
            btnRoom.TabIndex = 45;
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
            btnGuestManagement.TabIndex = 46;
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
            btnReservation.TabIndex = 47;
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
            btnCheckIn.TabIndex = 48;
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
            btnCheckOut.TabIndex = 49;
            btnCheckOut.Text = "CHECK OUT";
            btnCheckOut.UseVisualStyleBackColor = false;
            btnCheckOut.Click += btnCheckOut_Click;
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
            btnLogout.TabIndex = 51;
            btnLogout.Text = "LOGOUT";
            btnLogout.UseVisualStyleBackColor = false;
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
            btnBilling.TabIndex = 50;
            btnBilling.Text = "BILLING PAYMENTS";
            btnBilling.UseVisualStyleBackColor = false;
            // 
            // pnlPayment
            // 
            pnlPayment.BackColor = SystemColors.ActiveCaption;
            pnlPayment.Controls.Add(btnClear);
            pnlPayment.Controls.Add(txtPaymentMethod);
            pnlPayment.Controls.Add(panel14);
            pnlPayment.Controls.Add(btnAddService);
            pnlPayment.Controls.Add(pnlFeeList);
            pnlPayment.Controls.Add(panel3);
            pnlPayment.Controls.Add(btnDpProcess);
            pnlPayment.Controls.Add(panel2);
            pnlPayment.Controls.Add(lblChange);
            pnlPayment.Controls.Add(panel8);
            pnlPayment.Controls.Add(label42);
            pnlPayment.Controls.Add(label18);
            pnlPayment.Controls.Add(label44);
            pnlPayment.Controls.Add(numPaymentReceived);
            pnlPayment.Controls.Add(label43);
            pnlPayment.Controls.Add(panel10);
            pnlPayment.Location = new Point(1281, 128);
            pnlPayment.Name = "pnlPayment";
            pnlPayment.Size = new Size(603, 892);
            pnlPayment.TabIndex = 85;
            // 
            // btnClear
            // 
            btnClear.BackColor = Color.Firebrick;
            btnClear.FlatStyle = FlatStyle.Flat;
            btnClear.Font = new Font("Constantia", 14.25F, FontStyle.Bold);
            btnClear.ForeColor = SystemColors.ButtonFace;
            btnClear.Location = new Point(473, 823);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(111, 36);
            btnClear.TabIndex = 83;
            btnClear.Text = "Clear";
            btnClear.UseVisualStyleBackColor = false;
            btnClear.Click += btnClear_Click;
            // 
            // txtPaymentMethod
            // 
            txtPaymentMethod.Font = new Font("Calibri", 14.25F, FontStyle.Bold);
            txtPaymentMethod.Location = new Point(183, 700);
            txtPaymentMethod.Name = "txtPaymentMethod";
            txtPaymentMethod.Size = new Size(403, 31);
            txtPaymentMethod.TabIndex = 82;
            // 
            // panel14
            // 
            panel14.BackColor = Color.FromArgb(48, 91, 171);
            panel14.Controls.Add(label15);
            panel14.Controls.Add(lblAmountHeader);
            panel14.Location = new Point(17, 431);
            panel14.Name = "panel14";
            panel14.Size = new Size(567, 41);
            panel14.TabIndex = 55;
            // 
            // label15
            // 
            label15.AutoSize = true;
            label15.Font = new Font("Calibri", 14.25F, FontStyle.Bold);
            label15.ForeColor = SystemColors.ButtonFace;
            label15.Location = new Point(12, 8);
            label15.Name = "label15";
            label15.Size = new Size(183, 23);
            label15.TabIndex = 44;
            label15.Text = "Additional Charge List";
            // 
            // lblAmountHeader
            // 
            lblAmountHeader.AutoSize = true;
            lblAmountHeader.Font = new Font("Calibri", 14.25F, FontStyle.Bold);
            lblAmountHeader.ForeColor = SystemColors.ButtonFace;
            lblAmountHeader.Location = new Point(407, 8);
            lblAmountHeader.Name = "lblAmountHeader";
            lblAmountHeader.Size = new Size(74, 23);
            lblAmountHeader.TabIndex = 45;
            lblAmountHeader.Text = "Amount";
            // 
            // btnAddService
            // 
            btnAddService.BackColor = Color.OliveDrab;
            btnAddService.FlatStyle = FlatStyle.Flat;
            btnAddService.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnAddService.ForeColor = SystemColors.ButtonFace;
            btnAddService.Location = new Point(455, 91);
            btnAddService.Name = "btnAddService";
            btnAddService.Size = new Size(129, 36);
            btnAddService.TabIndex = 77;
            btnAddService.Text = "Add Service";
            btnAddService.UseVisualStyleBackColor = false;
            btnAddService.Click += btnAddService_Click;
            // 
            // pnlFeeList
            // 
            pnlFeeList.BackColor = SystemColors.ControlLight;
            pnlFeeList.Controls.Add(lblAdditionalList);
            pnlFeeList.Location = new Point(17, 465);
            pnlFeeList.Name = "pnlFeeList";
            pnlFeeList.Size = new Size(567, 104);
            pnlFeeList.TabIndex = 79;
            // 
            // lblAdditionalList
            // 
            lblAdditionalList.AutoSize = true;
            lblAdditionalList.Font = new Font("Calibri", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblAdditionalList.Location = new Point(17, 13);
            lblAdditionalList.Name = "lblAdditionalList";
            lblAdditionalList.Size = new Size(162, 19);
            lblAdditionalList.TabIndex = 54;
            lblAdditionalList.Text = "No additional charges.";
            // 
            // panel3
            // 
            panel3.BackColor = SystemColors.ControlLight;
            panel3.Controls.Add(lblFeeAmount);
            panel3.Controls.Add(label9);
            panel3.Controls.Add(lblSOverdue);
            panel3.Controls.Add(label6);
            panel3.Controls.Add(lblSTotalCharge);
            panel3.Controls.Add(lblSTotalPaid);
            panel3.Controls.Add(label4);
            panel3.Controls.Add(label3);
            panel3.Controls.Add(panel9);
            panel3.Location = new Point(17, 225);
            panel3.Name = "panel3";
            panel3.Size = new Size(569, 200);
            panel3.TabIndex = 67;
            // 
            // lblFeeAmount
            // 
            lblFeeAmount.AutoSize = true;
            lblFeeAmount.Font = new Font("Calibri", 14.25F, FontStyle.Bold);
            lblFeeAmount.ForeColor = Color.OliveDrab;
            lblFeeAmount.Location = new Point(379, 87);
            lblFeeAmount.Name = "lblFeeAmount";
            lblFeeAmount.Size = new Size(16, 23);
            lblFeeAmount.TabIndex = 54;
            lblFeeAmount.Text = "-";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Calibri", 14.25F, FontStyle.Bold);
            label9.Location = new Point(15, 87);
            label9.Name = "label9";
            label9.Size = new Size(156, 23);
            label9.TabIndex = 53;
            label9.Text = "Additional Charge:";
            // 
            // lblSOverdue
            // 
            lblSOverdue.AutoSize = true;
            lblSOverdue.Font = new Font("Calibri", 14.25F, FontStyle.Bold);
            lblSOverdue.ForeColor = Color.OliveDrab;
            lblSOverdue.Location = new Point(379, 125);
            lblSOverdue.Name = "lblSOverdue";
            lblSOverdue.Size = new Size(16, 23);
            lblSOverdue.TabIndex = 50;
            lblSOverdue.Text = "-";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Calibri", 14.25F, FontStyle.Bold);
            label6.Location = new Point(15, 125);
            label6.Name = "label6";
            label6.Size = new Size(143, 23);
            label6.TabIndex = 49;
            label6.Text = "Overdue Charge:";
            // 
            // lblSTotalCharge
            // 
            lblSTotalCharge.AutoSize = true;
            lblSTotalCharge.Font = new Font("Calibri", 14.25F, FontStyle.Bold);
            lblSTotalCharge.ForeColor = Color.OliveDrab;
            lblSTotalCharge.Location = new Point(379, 48);
            lblSTotalCharge.Name = "lblSTotalCharge";
            lblSTotalCharge.Size = new Size(16, 23);
            lblSTotalCharge.TabIndex = 48;
            lblSTotalCharge.Text = "-";
            // 
            // lblSTotalPaid
            // 
            lblSTotalPaid.AutoSize = true;
            lblSTotalPaid.Font = new Font("Calibri", 14.25F, FontStyle.Bold);
            lblSTotalPaid.ForeColor = Color.IndianRed;
            lblSTotalPaid.Location = new Point(379, 164);
            lblSTotalPaid.Name = "lblSTotalPaid";
            lblSTotalPaid.Size = new Size(16, 23);
            lblSTotalPaid.TabIndex = 47;
            lblSTotalPaid.Text = "-";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Calibri", 14.25F, FontStyle.Bold);
            label4.Location = new Point(17, 164);
            label4.Name = "label4";
            label4.Size = new Size(91, 23);
            label4.TabIndex = 46;
            label4.Text = "Total Paid:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Calibri", 14.25F, FontStyle.Bold);
            label3.Location = new Point(17, 50);
            label3.Name = "label3";
            label3.Size = new Size(97, 23);
            label3.TabIndex = 45;
            label3.Text = "Total Price:";
            // 
            // panel9
            // 
            panel9.BackColor = Color.FromArgb(48, 91, 171);
            panel9.Controls.Add(label8);
            panel9.Controls.Add(label2);
            panel9.Location = new Point(-14, 0);
            panel9.Name = "panel9";
            panel9.Size = new Size(583, 38);
            panel9.TabIndex = 52;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Calibri", 14.25F, FontStyle.Bold);
            label8.ForeColor = SystemColors.ButtonHighlight;
            label8.Location = new Point(421, 9);
            label8.Name = "label8";
            label8.Size = new Size(74, 23);
            label8.TabIndex = 51;
            label8.Text = "Amount";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Calibri", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = SystemColors.ButtonFace;
            label2.Location = new Point(21, 6);
            label2.Name = "label2";
            label2.Size = new Size(94, 26);
            label2.TabIndex = 44;
            label2.Text = "Summary";
            // 
            // btnDpProcess
            // 
            btnDpProcess.BackColor = Color.OliveDrab;
            btnDpProcess.FlatStyle = FlatStyle.Flat;
            btnDpProcess.Font = new Font("Constantia", 14.25F, FontStyle.Bold);
            btnDpProcess.ForeColor = SystemColors.ButtonFace;
            btnDpProcess.Location = new Point(355, 823);
            btnDpProcess.Name = "btnDpProcess";
            btnDpProcess.Size = new Size(101, 36);
            btnDpProcess.TabIndex = 76;
            btnDpProcess.Text = "Process";
            btnDpProcess.UseVisualStyleBackColor = false;
            btnDpProcess.Click += btnDpProcess_Click;
            // 
            // panel2
            // 
            panel2.BackColor = Color.OliveDrab;
            panel2.Controls.Add(lblBalance);
            panel2.Controls.Add(label7);
            panel2.Location = new Point(17, 575);
            panel2.Name = "panel2";
            panel2.Size = new Size(569, 51);
            panel2.TabIndex = 49;
            // 
            // lblBalance
            // 
            lblBalance.AutoSize = true;
            lblBalance.Font = new Font("Calibri", 14.25F, FontStyle.Bold);
            lblBalance.ForeColor = SystemColors.ButtonFace;
            lblBalance.Location = new Point(379, 14);
            lblBalance.Name = "lblBalance";
            lblBalance.Size = new Size(16, 23);
            lblBalance.TabIndex = 48;
            lblBalance.Text = "-";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Calibri", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label7.ForeColor = SystemColors.ButtonFace;
            label7.Location = new Point(17, 12);
            label7.Name = "label7";
            label7.Size = new Size(86, 26);
            label7.TabIndex = 47;
            label7.Text = "Balance:";
            // 
            // lblChange
            // 
            lblChange.AutoSize = true;
            lblChange.Font = new Font("Calibri", 14.25F, FontStyle.Bold);
            lblChange.ForeColor = Color.ForestGreen;
            lblChange.Location = new Point(183, 755);
            lblChange.Name = "lblChange";
            lblChange.Size = new Size(16, 23);
            lblChange.TabIndex = 75;
            lblChange.Text = "-";
            // 
            // panel8
            // 
            panel8.BackColor = SystemColors.ControlLight;
            panel8.Controls.Add(lblPdTotalNights);
            panel8.Controls.Add(label22);
            panel8.Controls.Add(lblPdRate);
            panel8.Controls.Add(label26);
            panel8.Location = new Point(17, 141);
            panel8.Name = "panel8";
            panel8.Size = new Size(569, 81);
            panel8.TabIndex = 57;
            // 
            // lblPdTotalNights
            // 
            lblPdTotalNights.AutoSize = true;
            lblPdTotalNights.BackColor = SystemColors.ControlLight;
            lblPdTotalNights.Font = new Font("Calibri", 14.25F, FontStyle.Bold);
            lblPdTotalNights.Location = new Point(379, 52);
            lblPdTotalNights.Name = "lblPdTotalNights";
            lblPdTotalNights.Size = new Size(16, 23);
            lblPdTotalNights.TabIndex = 38;
            lblPdTotalNights.Text = "-";
            // 
            // label22
            // 
            label22.AutoSize = true;
            label22.BackColor = SystemColors.ControlLight;
            label22.Font = new Font("Calibri", 14.25F, FontStyle.Bold);
            label22.Location = new Point(15, 52);
            label22.Name = "label22";
            label22.Size = new Size(121, 23);
            label22.TabIndex = 37;
            label22.Text = "Total Night(s):";
            // 
            // lblPdRate
            // 
            lblPdRate.AutoSize = true;
            lblPdRate.BackColor = SystemColors.ControlLight;
            lblPdRate.Font = new Font("Calibri", 14.25F, FontStyle.Bold);
            lblPdRate.Location = new Point(379, 20);
            lblPdRate.Name = "lblPdRate";
            lblPdRate.Size = new Size(16, 23);
            lblPdRate.TabIndex = 36;
            lblPdRate.Text = "-";
            // 
            // label26
            // 
            label26.AutoSize = true;
            label26.BackColor = SystemColors.ControlLight;
            label26.Font = new Font("Calibri", 14.25F, FontStyle.Bold);
            label26.Location = new Point(16, 20);
            label26.Name = "label26";
            label26.Size = new Size(102, 23);
            label26.TabIndex = 34;
            label26.Text = "Room Rate:";
            // 
            // label42
            // 
            label42.AutoSize = true;
            label42.Font = new Font("Calibri", 14.25F, FontStyle.Bold);
            label42.Location = new Point(102, 755);
            label42.Name = "label42";
            label42.Size = new Size(73, 23);
            label42.TabIndex = 74;
            label42.Text = "Change:";
            // 
            // label18
            // 
            label18.AutoSize = true;
            label18.Font = new Font("Constantia", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label18.Location = new Point(17, 115);
            label18.Name = "label18";
            label18.Size = new Size(101, 23);
            label18.TabIndex = 55;
            label18.Text = "Paying for";
            // 
            // label44
            // 
            label44.AutoSize = true;
            label44.Font = new Font("Calibri", 14.25F, FontStyle.Bold);
            label44.Location = new Point(17, 708);
            label44.Name = "label44";
            label44.Size = new Size(151, 23);
            label44.TabIndex = 73;
            label44.Text = "Payment method:";
            // 
            // numPaymentReceived
            // 
            numPaymentReceived.Font = new Font("Calibri", 14.25F, FontStyle.Bold);
            numPaymentReceived.Location = new Point(183, 646);
            numPaymentReceived.Name = "numPaymentReceived";
            numPaymentReceived.Size = new Size(403, 31);
            numPaymentReceived.TabIndex = 71;
            numPaymentReceived.ValueChanged += numPaymentReceived_ValueChanged;
            // 
            // label43
            // 
            label43.AutoSize = true;
            label43.Font = new Font("Calibri", 14.25F, FontStyle.Bold);
            label43.Location = new Point(17, 648);
            label43.Name = "label43";
            label43.Size = new Size(158, 23);
            label43.TabIndex = 70;
            label43.Text = "Payment received:";
            // 
            // panel10
            // 
            panel10.BackColor = Color.FromArgb(7, 31, 77);
            panel10.Controls.Add(label13);
            panel10.Location = new Point(-14, 0);
            panel10.Name = "panel10";
            panel10.Size = new Size(638, 80);
            panel10.TabIndex = 78;
            // 
            // label13
            // 
            label13.AutoSize = true;
            label13.Font = new Font("Constantia", 21.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label13.ForeColor = SystemColors.ButtonFace;
            label13.Location = new Point(31, 23);
            label13.Name = "label13";
            label13.Size = new Size(242, 36);
            label13.TabIndex = 44;
            label13.Text = "Payment Details";
            // 
            // panel6
            // 
            panel6.BackColor = Color.FromArgb(7, 31, 77);
            panel6.Controls.Add(label1);
            panel6.Location = new Point(333, -2);
            panel6.Name = "panel6";
            panel6.Size = new Size(1572, 108);
            panel6.TabIndex = 87;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Constantia", 21.75F, FontStyle.Bold);
            label1.ForeColor = Color.White;
            label1.Location = new Point(32, 36);
            label1.Name = "label1";
            label1.Size = new Size(238, 36);
            label1.TabIndex = 43;
            label1.Text = "Billing Payment";
            // 
            // frmBilling
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1904, 1041);
            Controls.Add(pnlFeeAdd);
            Controls.Add(panel7);
            Controls.Add(panel5);
            Controls.Add(pnlPayment);
            Controls.Add(panel6);
            Name = "frmBilling";
            StartPosition = FormStartPosition.CenterScreen;
            Load += frmBilling_Load;
            pnlFeeAdd.ResumeLayout(false);
            pnlFeeAdd.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numFeeAmount).EndInit();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panel13.ResumeLayout(false);
            panel13.PerformLayout();
            panel15.ResumeLayout(false);
            panel15.PerformLayout();
            panel7.ResumeLayout(false);
            panel7.PerformLayout();
            panel12.ResumeLayout(false);
            panel12.PerformLayout();
            pnlDescription.ResumeLayout(false);
            pnlDescription.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvReservationList).EndInit();
            panel4.ResumeLayout(false);
            panel4.PerformLayout();
            panel22.ResumeLayout(false);
            panel22.PerformLayout();
            panel5.ResumeLayout(false);
            panel5.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            pnlPayment.ResumeLayout(false);
            pnlPayment.PerformLayout();
            panel14.ResumeLayout(false);
            panel14.PerformLayout();
            pnlFeeList.ResumeLayout(false);
            pnlFeeList.PerformLayout();
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            panel9.ResumeLayout(false);
            panel9.PerformLayout();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            panel8.ResumeLayout(false);
            panel8.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numPaymentReceived).EndInit();
            panel10.ResumeLayout(false);
            panel10.PerformLayout();
            panel6.ResumeLayout(false);
            panel6.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlFeeAdd;
        private ComboBox cmbReasons;
        private TextBox txtAdditionReason;
        private Label label24;
        private Button btnFeeCancel;
        private Button btnFeeProcess;
        private Panel panel1;
        private Label label23;
        private Panel panel13;
        private TextBox txtNoOfGuest;
        private Label label28;
        private Label label29;
        private Label label53;
        private TextBox txtReservationID;
        private TextBox txtFullName;
        private Panel panel15;
        private Label label30;
        private Panel panel7;
        private Label label19;
        private Panel panel12;
        private Label label54;
        private Label lblPaymentPriceHeader;
        private Panel pnlDescription;
        private Label lblDescription;
        private DataGridView dgvReservationList;
        private TextBox txtSearch;
        private Panel panel4;
        private Label label10;
        private Panel panel22;
        private Label label20;
        private Label lblGuest;
        private Label lblCheckOutDate;
        private Label label12;
        private Label label14;
        private Label lblCheckInDate;
        private Panel panel5;
        private PictureBox pictureBox1;
        private Label label5;
        private Button btnDashboard;
        private Button btnBRecords;
        private Button btnRoom;
        private Button btnGuestManagement;
        private Button btnReservation;
        private Button btnCheckIn;
        private Button btnCheckOut;
        private Button btnLogout;
        private Button btnBilling;
        private Panel pnlPayment;
        private Button btnClear;
        private TextBox txtPaymentMethod;
        private Panel panel14;
        private Label label15;
        private Label lblAmountHeader;
        private Button btnAddService;
        private Panel pnlFeeList;
        private Label lblAdditionalList;
        private Panel panel3;
        private Label lblFeeAmount;
        private Label label9;
        private Label lblSOverdue;
        private Label label6;
        private Label lblSTotalCharge;
        private Label lblSTotalPaid;
        private Label label4;
        private Label label3;
        private Panel panel9;
        private Label label8;
        private Label label2;
        private Button btnDpProcess;
        private Panel panel2;
        private Label lblBalance;
        private Label label7;
        private Label lblChange;
        private Panel panel8;
        private Label lblPdTotalNights;
        private Label label22;
        private Label lblPdRate;
        private Label label26;
        private Label label42;
        private Label label18;
        private Label label44;
        private NumericUpDown numPaymentReceived;
        private Label label43;
        private Panel panel10;
        private Label label13;
        private Panel panel6;
        private Label label1;
        private NumericUpDown numFeeAmount;
        private Label label11;
    }
}