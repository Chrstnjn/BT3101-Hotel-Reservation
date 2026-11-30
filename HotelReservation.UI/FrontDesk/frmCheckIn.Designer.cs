namespace HotelReservation.UI.FrontDesk
{
    partial class frmCheckIn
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
            components = new System.ComponentModel.Container();
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmCheckIn));
            btnBilling = new Button();
            btnCheckOut = new Button();
            btnCheckIn = new Button();
            btnReservation = new Button();
            btnGuestManagement = new Button();
            btnRoom = new Button();
            btnDashboard = new Button();
            label1 = new Label();
            txtSearch = new TextBox();
            btnLogout = new Button();
            label3 = new Label();
            lblAwaitingCount = new Label();
            dgvCheckIn = new DataGridView();
            label2 = new Label();
            contextMenuStrip1 = new ContextMenuStrip(components);
            processCheckToolStripMenuItem = new ToolStripMenuItem();
            cancelToolStripMenuItem = new ToolStripMenuItem();
            transferRoomToolStripMenuItem = new ToolStripMenuItem();
            btnRecords = new Button();
            panel1 = new Panel();
            label4 = new Label();
            panel2 = new Panel();
            panel3 = new Panel();
            pnlTransfer = new Panel();
            pnlTransferRoomList = new Panel();
            btnRoomListSelect = new Button();
            txtSearchRoom = new TextBox();
            label23 = new Label();
            dgvRoomList = new DataGridView();
            txtOther = new TextBox();
            label6 = new Label();
            cboReason = new ComboBox();
            btnRoomSelect = new Button();
            txtRoom = new TextBox();
            btnCancel = new Button();
            btnTransfer = new Button();
            panel18 = new Panel();
            label49 = new Label();
            pnlInclusionTransfer = new Panel();
            lblDescriptionPayment = new Label();
            panel20 = new Panel();
            txtNumberOfGuest = new TextBox();
            label5 = new Label();
            label60 = new Label();
            label51 = new Label();
            txtReservationID = new TextBox();
            txtFullName = new TextBox();
            panel22 = new Panel();
            lblPaymentPriceHeader = new Label();
            label54 = new Label();
            panel21 = new Panel();
            label59 = new Label();
            pictureBox1 = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)dgvCheckIn).BeginInit();
            contextMenuStrip1.SuspendLayout();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            panel3.SuspendLayout();
            pnlTransfer.SuspendLayout();
            pnlTransferRoomList.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvRoomList).BeginInit();
            panel18.SuspendLayout();
            pnlInclusionTransfer.SuspendLayout();
            panel20.SuspendLayout();
            panel22.SuspendLayout();
            panel21.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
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
            btnBilling.TabIndex = 27;
            btnBilling.Text = "BILLING PAYMENT";
            btnBilling.UseVisualStyleBackColor = false;
            btnBilling.Click += btnBilling_Click;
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
            btnCheckOut.TabIndex = 26;
            btnCheckOut.Text = "CHECK OUT";
            btnCheckOut.UseVisualStyleBackColor = false;
            btnCheckOut.Click += btnCheckOut_Click;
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
            btnCheckIn.TabIndex = 25;
            btnCheckIn.Text = "CHECK IN";
            btnCheckIn.UseVisualStyleBackColor = false;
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
            btnReservation.TabIndex = 24;
            btnReservation.Text = "RESERVATION";
            btnReservation.UseVisualStyleBackColor = false;
            btnReservation.Click += btnReservation_Click;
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
            btnGuestManagement.TabIndex = 23;
            btnGuestManagement.Text = "GUEST";
            btnGuestManagement.UseVisualStyleBackColor = false;
            btnGuestManagement.Click += btnGuestManagement_Click;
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
            btnRoom.TabIndex = 22;
            btnRoom.Text = "ROOM";
            btnRoom.UseVisualStyleBackColor = false;
            btnRoom.Click += btnRoom_Click;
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
            btnDashboard.TabIndex = 21;
            btnDashboard.Text = "DASHBOARD";
            btnDashboard.UseVisualStyleBackColor = false;
            btnDashboard.Click += btnDashboard_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Constantia", 21.75F, FontStyle.Bold);
            label1.ForeColor = Color.White;
            label1.Location = new Point(32, 36);
            label1.Name = "label1";
            label1.Size = new Size(137, 36);
            label1.TabIndex = 28;
            label1.Text = "Check In";
            // 
            // txtSearch
            // 
            txtSearch.Font = new Font("Segoe UI", 18F);
            txtSearch.Location = new Point(24, 93);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(1465, 39);
            txtSearch.TabIndex = 30;
            txtSearch.TextChanged += txtSearch_TextChanged;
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
            btnLogout.TabIndex = 31;
            btnLogout.Text = "LOGOUT";
            btnLogout.UseVisualStyleBackColor = false;
            btnLogout.Click += btnLogout_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Constantia", 20.25F, FontStyle.Bold);
            label3.ForeColor = Color.White;
            label3.Location = new Point(24, 30);
            label3.Name = "label3";
            label3.Size = new Size(269, 33);
            label3.TabIndex = 32;
            label3.Text = "Awaiting Check-Ins:";
            // 
            // lblAwaitingCount
            // 
            lblAwaitingCount.AutoSize = true;
            lblAwaitingCount.Font = new Font("Constantia", 20.25F, FontStyle.Bold);
            lblAwaitingCount.ForeColor = Color.White;
            lblAwaitingCount.Location = new Point(315, 29);
            lblAwaitingCount.Name = "lblAwaitingCount";
            lblAwaitingCount.Size = new Size(24, 33);
            lblAwaitingCount.TabIndex = 33;
            lblAwaitingCount.Text = "-";
            // 
            // dgvCheckIn
            // 
            dgvCheckIn.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvCheckIn.BackgroundColor = SystemColors.ActiveCaption;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = SystemColors.Control;
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle1.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dgvCheckIn.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvCheckIn.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = SystemColors.Window;
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 11.25F);
            dataGridViewCellStyle2.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle2.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            dgvCheckIn.DefaultCellStyle = dataGridViewCellStyle2;
            dgvCheckIn.GridColor = SystemColors.InactiveCaption;
            dgvCheckIn.Location = new Point(24, 173);
            dgvCheckIn.Name = "dgvCheckIn";
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = SystemColors.Control;
            dataGridViewCellStyle3.Font = new Font("Segoe UI", 11.25F);
            dataGridViewCellStyle3.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle3.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle3.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.True;
            dgvCheckIn.RowHeadersDefaultCellStyle = dataGridViewCellStyle3;
            dgvCheckIn.Size = new Size(1465, 683);
            dgvCheckIn.TabIndex = 34;
            dgvCheckIn.CellFormatting += dgvCheckIn_CellFormatting;
            dgvCheckIn.CellMouseDown += dgvCheckIn_CellMouseDown;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Constantia", 20.25F, FontStyle.Bold);
            label2.ForeColor = Color.White;
            label2.Location = new Point(1060, 137);
            label2.Name = "label2";
            label2.Size = new Size(429, 33);
            label2.TabIndex = 35;
            label2.Text = "Press 'Right-Click' to view details";
            // 
            // contextMenuStrip1
            // 
            contextMenuStrip1.Items.AddRange(new ToolStripItem[] { processCheckToolStripMenuItem, cancelToolStripMenuItem, transferRoomToolStripMenuItem });
            contextMenuStrip1.Name = "contextMenuStrip1";
            contextMenuStrip1.Size = new Size(166, 70);
            // 
            // processCheckToolStripMenuItem
            // 
            processCheckToolStripMenuItem.Name = "processCheckToolStripMenuItem";
            processCheckToolStripMenuItem.Size = new Size(165, 22);
            processCheckToolStripMenuItem.Text = "Process Check-In";
            processCheckToolStripMenuItem.Click += processCheckInToolStripMenuItem_Click;
            // 
            // cancelToolStripMenuItem
            // 
            cancelToolStripMenuItem.Name = "cancelToolStripMenuItem";
            cancelToolStripMenuItem.Size = new Size(165, 22);
            cancelToolStripMenuItem.Text = "Cancel";
            cancelToolStripMenuItem.Click += cancelToolStripMenuItem_Click;
            // 
            // transferRoomToolStripMenuItem
            // 
            transferRoomToolStripMenuItem.Name = "transferRoomToolStripMenuItem";
            transferRoomToolStripMenuItem.Size = new Size(165, 22);
            transferRoomToolStripMenuItem.Text = "Transfer Room";
            transferRoomToolStripMenuItem.Click += transferRoomToolStripMenuItem_Click;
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
            btnRecords.TabIndex = 36;
            btnRecords.Text = "BOOKED RECORDS";
            btnRecords.UseVisualStyleBackColor = false;
            btnRecords.Click += btnRecords_Click;
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(19, 52, 113);
            panel1.Controls.Add(label4);
            panel1.Controls.Add(btnLogout);
            panel1.Location = new Point(0, -1);
            panel1.Name = "panel1";
            panel1.Size = new Size(336, 1044);
            panel1.TabIndex = 37;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            label4.ForeColor = Color.FromArgb(101, 138, 208);
            label4.Location = new Point(27, 160);
            label4.Name = "label4";
            label4.Size = new Size(86, 15);
            label4.TabIndex = 32;
            label4.Text = "NAVIGATIONS";
            // 
            // panel2
            // 
            panel2.BackColor = Color.FromArgb(7, 31, 77);
            panel2.Controls.Add(label1);
            panel2.Location = new Point(334, -1);
            panel2.Name = "panel2";
            panel2.Size = new Size(1572, 108);
            panel2.TabIndex = 38;
            // 
            // panel3
            // 
            panel3.BackColor = Color.FromArgb(48, 91, 171);
            panel3.Controls.Add(pnlTransfer);
            panel3.Controls.Add(label3);
            panel3.Controls.Add(lblAwaitingCount);
            panel3.Controls.Add(txtSearch);
            panel3.Controls.Add(dgvCheckIn);
            panel3.Controls.Add(label2);
            panel3.Location = new Point(367, 140);
            panel3.Name = "panel3";
            panel3.Size = new Size(1510, 877);
            panel3.TabIndex = 39;
            // 
            // pnlTransfer
            // 
            pnlTransfer.BackColor = SystemColors.InactiveCaption;
            pnlTransfer.Controls.Add(pnlTransferRoomList);
            pnlTransfer.Controls.Add(txtOther);
            pnlTransfer.Controls.Add(label6);
            pnlTransfer.Controls.Add(cboReason);
            pnlTransfer.Controls.Add(btnRoomSelect);
            pnlTransfer.Controls.Add(txtRoom);
            pnlTransfer.Controls.Add(btnCancel);
            pnlTransfer.Controls.Add(btnTransfer);
            pnlTransfer.Controls.Add(panel18);
            pnlTransfer.Controls.Add(pnlInclusionTransfer);
            pnlTransfer.Controls.Add(panel20);
            pnlTransfer.Controls.Add(panel22);
            pnlTransfer.Controls.Add(panel21);
            pnlTransfer.Font = new Font("Calibri", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            pnlTransfer.Location = new Point(544, 66);
            pnlTransfer.Name = "pnlTransfer";
            pnlTransfer.Size = new Size(595, 774);
            pnlTransfer.TabIndex = 68;
            // 
            // pnlTransferRoomList
            // 
            pnlTransferRoomList.BackColor = Color.FromArgb(48, 91, 171);
            pnlTransferRoomList.Controls.Add(btnRoomListSelect);
            pnlTransferRoomList.Controls.Add(txtSearchRoom);
            pnlTransferRoomList.Controls.Add(label23);
            pnlTransferRoomList.Controls.Add(dgvRoomList);
            pnlTransferRoomList.Location = new Point(13, 322);
            pnlTransferRoomList.Name = "pnlTransferRoomList";
            pnlTransferRoomList.Size = new Size(572, 269);
            pnlTransferRoomList.TabIndex = 81;
            // 
            // btnRoomListSelect
            // 
            btnRoomListSelect.BackColor = Color.Green;
            btnRoomListSelect.FlatStyle = FlatStyle.Flat;
            btnRoomListSelect.Font = new Font("Constantia", 11.25F, FontStyle.Bold);
            btnRoomListSelect.ForeColor = SystemColors.ButtonHighlight;
            btnRoomListSelect.Location = new Point(453, 222);
            btnRoomListSelect.Name = "btnRoomListSelect";
            btnRoomListSelect.Size = new Size(112, 32);
            btnRoomListSelect.TabIndex = 5;
            btnRoomListSelect.Text = "Select";
            btnRoomListSelect.UseVisualStyleBackColor = false;
            btnRoomListSelect.Click += btnRoomListSelect_Click;
            // 
            // txtSearchRoom
            // 
            txtSearchRoom.Font = new Font("Segoe UI", 11.25F);
            txtSearchRoom.Location = new Point(7, 39);
            txtSearchRoom.Name = "txtSearchRoom";
            txtSearchRoom.Size = new Size(558, 27);
            txtSearchRoom.TabIndex = 2;
            // 
            // label23
            // 
            label23.AutoSize = true;
            label23.Font = new Font("Constantia", 14.25F, FontStyle.Bold);
            label23.ForeColor = SystemColors.ButtonHighlight;
            label23.Location = new Point(9, 11);
            label23.Name = "label23";
            label23.Size = new Size(101, 23);
            label23.TabIndex = 0;
            label23.Text = "Room List";
            // 
            // dgvRoomList
            // 
            dgvRoomList.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvRoomList.BackgroundColor = SystemColors.ActiveCaption;
            dgvRoomList.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvRoomList.Location = new Point(9, 72);
            dgvRoomList.Name = "dgvRoomList";
            dgvRoomList.Size = new Size(556, 144);
            dgvRoomList.TabIndex = 1;
            dgvRoomList.Tag = "";
            // 
            // txtOther
            // 
            txtOther.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtOther.Location = new Point(17, 644);
            txtOther.Multiline = true;
            txtOther.Name = "txtOther";
            txtOther.Size = new Size(568, 68);
            txtOther.TabIndex = 85;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.BackColor = SystemColors.InactiveCaption;
            label6.Font = new Font("Calibri", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.Location = new Point(17, 581);
            label6.Name = "label6";
            label6.Size = new Size(73, 23);
            label6.TabIndex = 84;
            label6.Text = "Reason:";
            // 
            // cboReason
            // 
            cboReason.FormattingEnabled = true;
            cboReason.Location = new Point(17, 607);
            cboReason.Name = "cboReason";
            cboReason.Size = new Size(569, 31);
            cboReason.TabIndex = 83;
            cboReason.SelectedIndexChanged += cmbReason_SelectedIndexChanged;
            // 
            // btnRoomSelect
            // 
            btnRoomSelect.BackColor = Color.Green;
            btnRoomSelect.FlatStyle = FlatStyle.Flat;
            btnRoomSelect.Font = new Font("Constantia", 11.25F, FontStyle.Bold);
            btnRoomSelect.ForeColor = SystemColors.ButtonHighlight;
            btnRoomSelect.Location = new Point(509, 288);
            btnRoomSelect.Name = "btnRoomSelect";
            btnRoomSelect.Size = new Size(77, 29);
            btnRoomSelect.TabIndex = 6;
            btnRoomSelect.Text = "Select";
            btnRoomSelect.UseVisualStyleBackColor = false;
            btnRoomSelect.Click += btnRoomSelect_Click;
            // 
            // txtRoom
            // 
            txtRoom.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtRoom.Location = new Point(14, 288);
            txtRoom.Name = "txtRoom";
            txtRoom.ReadOnly = true;
            txtRoom.Size = new Size(489, 29);
            txtRoom.TabIndex = 82;
            // 
            // btnCancel
            // 
            btnCancel.BackColor = Color.Firebrick;
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.Font = new Font("Calibri", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnCancel.ForeColor = SystemColors.ButtonHighlight;
            btnCancel.Location = new Point(503, 718);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(82, 38);
            btnCancel.TabIndex = 57;
            btnCancel.Text = "Cancel";
            btnCancel.UseVisualStyleBackColor = false;
            btnCancel.Click += btnCancel_Click;
            // 
            // btnTransfer
            // 
            btnTransfer.BackColor = Color.OliveDrab;
            btnTransfer.FlatStyle = FlatStyle.Flat;
            btnTransfer.Font = new Font("Calibri", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnTransfer.ForeColor = SystemColors.ButtonFace;
            btnTransfer.Location = new Point(399, 718);
            btnTransfer.Name = "btnTransfer";
            btnTransfer.Size = new Size(82, 38);
            btnTransfer.TabIndex = 56;
            btnTransfer.Text = "Transfer";
            btnTransfer.UseVisualStyleBackColor = false;
            btnTransfer.Click += btnTransfer_Click;
            // 
            // panel18
            // 
            panel18.BackColor = Color.FromArgb(48, 91, 171);
            panel18.Controls.Add(label49);
            panel18.Location = new Point(14, 97);
            panel18.Name = "panel18";
            panel18.Size = new Size(572, 45);
            panel18.TabIndex = 80;
            // 
            // label49
            // 
            label49.AutoSize = true;
            label49.Font = new Font("Calibri", 14.25F, FontStyle.Bold);
            label49.ForeColor = SystemColors.ButtonFace;
            label49.Location = new Point(14, 11);
            label49.Name = "label49";
            label49.Size = new Size(117, 23);
            label49.TabIndex = 44;
            label49.Text = "Guest Details";
            // 
            // pnlInclusionTransfer
            // 
            pnlInclusionTransfer.AutoScroll = true;
            pnlInclusionTransfer.BackColor = SystemColors.ControlLight;
            pnlInclusionTransfer.Controls.Add(lblDescriptionPayment);
            pnlInclusionTransfer.Location = new Point(14, 366);
            pnlInclusionTransfer.Name = "pnlInclusionTransfer";
            pnlInclusionTransfer.Size = new Size(572, 187);
            pnlInclusionTransfer.TabIndex = 80;
            // 
            // lblDescriptionPayment
            // 
            lblDescriptionPayment.AutoSize = true;
            lblDescriptionPayment.Font = new Font("Calibri", 14.25F, FontStyle.Bold);
            lblDescriptionPayment.Location = new Point(21, 13);
            lblDescriptionPayment.Name = "lblDescriptionPayment";
            lblDescriptionPayment.Size = new Size(16, 23);
            lblDescriptionPayment.TabIndex = 54;
            lblDescriptionPayment.Text = "-";
            // 
            // panel20
            // 
            panel20.BackColor = SystemColors.ControlLight;
            panel20.Controls.Add(txtNumberOfGuest);
            panel20.Controls.Add(label5);
            panel20.Controls.Add(label60);
            panel20.Controls.Add(label51);
            panel20.Controls.Add(txtReservationID);
            panel20.Controls.Add(txtFullName);
            panel20.Location = new Point(14, 131);
            panel20.Name = "panel20";
            panel20.Size = new Size(572, 136);
            panel20.TabIndex = 57;
            // 
            // txtNumberOfGuest
            // 
            txtNumberOfGuest.Font = new Font("Calibri", 12F, FontStyle.Bold);
            txtNumberOfGuest.Location = new Point(144, 98);
            txtNumberOfGuest.Name = "txtNumberOfGuest";
            txtNumberOfGuest.ReadOnly = true;
            txtNumberOfGuest.Size = new Size(186, 27);
            txtNumberOfGuest.TabIndex = 42;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.BackColor = SystemColors.ControlLight;
            label5.Font = new Font("Calibri", 12F, FontStyle.Bold);
            label5.Location = new Point(21, 101);
            label5.Name = "label5";
            label5.Size = new Size(94, 19);
            label5.TabIndex = 41;
            label5.Text = "No of Guest:";
            // 
            // label60
            // 
            label60.AutoSize = true;
            label60.BackColor = SystemColors.ControlLight;
            label60.Font = new Font("Calibri", 12F, FontStyle.Bold);
            label60.Location = new Point(23, 33);
            label60.Name = "label60";
            label60.Size = new Size(111, 19);
            label60.TabIndex = 40;
            label60.Text = "Reservation ID:";
            // 
            // label51
            // 
            label51.AutoSize = true;
            label51.BackColor = SystemColors.ControlLight;
            label51.Font = new Font("Calibri", 12F, FontStyle.Bold);
            label51.Location = new Point(23, 66);
            label51.Name = "label51";
            label51.Size = new Size(81, 19);
            label51.TabIndex = 39;
            label51.Text = "Full Name:";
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
            // panel22
            // 
            panel22.BackColor = Color.FromArgb(48, 91, 171);
            panel22.Controls.Add(lblPaymentPriceHeader);
            panel22.Controls.Add(label54);
            panel22.Location = new Point(14, 323);
            panel22.Name = "panel22";
            panel22.Size = new Size(572, 43);
            panel22.TabIndex = 79;
            // 
            // lblPaymentPriceHeader
            // 
            lblPaymentPriceHeader.AutoSize = true;
            lblPaymentPriceHeader.Font = new Font("Calibri", 14.25F, FontStyle.Bold);
            lblPaymentPriceHeader.ForeColor = SystemColors.ButtonFace;
            lblPaymentPriceHeader.Location = new Point(406, 11);
            lblPaymentPriceHeader.Name = "lblPaymentPriceHeader";
            lblPaymentPriceHeader.Size = new Size(129, 23);
            lblPaymentPriceHeader.TabIndex = 45;
            lblPaymentPriceHeader.Text = "Price per Night";
            // 
            // label54
            // 
            label54.AutoSize = true;
            label54.Font = new Font("Calibri", 14.25F, FontStyle.Bold);
            label54.ForeColor = SystemColors.ButtonFace;
            label54.Location = new Point(14, 12);
            label54.Name = "label54";
            label54.Size = new Size(151, 23);
            label54.TabIndex = 44;
            label54.Text = "Room Description";
            // 
            // panel21
            // 
            panel21.BackColor = Color.FromArgb(7, 31, 77);
            panel21.Controls.Add(label59);
            panel21.Location = new Point(-14, 0);
            panel21.Name = "panel21";
            panel21.Size = new Size(638, 80);
            panel21.TabIndex = 78;
            // 
            // label59
            // 
            label59.AutoSize = true;
            label59.Font = new Font("Constantia", 21.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label59.ForeColor = SystemColors.ButtonFace;
            label59.Location = new Point(31, 23);
            label59.Name = "label59";
            label59.Size = new Size(218, 36);
            label59.TabIndex = 44;
            label59.Text = "Transfer Room";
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
            pictureBox1.TabIndex = 46;
            pictureBox1.TabStop = false;
            // 
            // frmCheckIn
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1904, 1041);
            Controls.Add(pictureBox1);
            Controls.Add(panel2);
            Controls.Add(btnRecords);
            Controls.Add(btnBilling);
            Controls.Add(btnCheckOut);
            Controls.Add(btnCheckIn);
            Controls.Add(btnReservation);
            Controls.Add(btnGuestManagement);
            Controls.Add(btnRoom);
            Controls.Add(btnDashboard);
            Controls.Add(panel1);
            Controls.Add(panel3);
            Name = "frmCheckIn";
            StartPosition = FormStartPosition.CenterScreen;
            Load += frmCheckIn_Load;
            ((System.ComponentModel.ISupportInitialize)dgvCheckIn).EndInit();
            contextMenuStrip1.ResumeLayout(false);
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            pnlTransfer.ResumeLayout(false);
            pnlTransfer.PerformLayout();
            pnlTransferRoomList.ResumeLayout(false);
            pnlTransferRoomList.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvRoomList).EndInit();
            panel18.ResumeLayout(false);
            panel18.PerformLayout();
            pnlInclusionTransfer.ResumeLayout(false);
            pnlInclusionTransfer.PerformLayout();
            panel20.ResumeLayout(false);
            panel20.PerformLayout();
            panel22.ResumeLayout(false);
            panel22.PerformLayout();
            panel21.ResumeLayout(false);
            panel21.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Button btnBilling;
        private Button btnCheckOut;
        private Button btnCheckIn;
        private Button btnReservation;
        private Button btnGuestManagement;
        private Button btnRoom;
        private Button btnDashboard;
        private Label label1;
        private TextBox txtSearch;
        private Button btnLogout;
        private Label label3;
        private Label lblAwaitingCount;
        private DataGridView dgvCheckIn;
        private Label label2;
        private ContextMenuStrip contextMenuStrip1;
        private ToolStripMenuItem processCheckToolStripMenuItem;
        private ToolStripMenuItem cancelToolStripMenuItem;
        private Button btnRecords;
        private Panel panel1;
        private Panel panel2;
        private Panel panel3;
        private PictureBox pictureBox1;
        private Label label4;
        private Panel pnlTransfer;
        private Button btnCancel;
        private Button btnTransfer;
        private Panel panel18;
        private Label label49;
        private Panel pnlInclusionTransfer;
        private Label lblDescriptionPayment;
        private Panel panel22;
        private Label lblPaymentPriceHeader;
        private Label label54;
        private Panel panel20;
        private Label label60;
        private Label label51;
        private TextBox txtReservationID;
        private TextBox txtFullName;
        private Panel panel21;
        private Label label59;
        private TextBox txtNumberOfGuest;
        private Label label5;
        private Panel pnlTransferRoomList;
        private Button btnRoomListSelect;
        private TextBox txtSearchRoom;
        private Label label23;
        private DataGridView dgvRoomList;
        private Label label6;
        private ComboBox cboReason;
        private Button btnRoomSelect;
        private TextBox txtRoom;
        private ToolStripMenuItem transferRoomToolStripMenuItem;
        private TextBox txtOther;
    }
}