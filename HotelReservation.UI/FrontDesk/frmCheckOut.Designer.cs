namespace HotelReservation.UI.FrontDesk
{
    partial class frmCheckOut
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmCheckOut));
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
            btnLogout = new Button();
            btnBilling = new Button();
            btnCheckOut = new Button();
            btnCheckIn = new Button();
            btnReservation = new Button();
            btnGuestManagement = new Button();
            btnRoom = new Button();
            btnDashboard = new Button();
            label1 = new Label();
            lblPendingCheckOut = new Label();
            label3 = new Label();
            txtSearch = new TextBox();
            label2 = new Label();
            contextMenuStrip1 = new ContextMenuStrip(components);
            processCheckOutToolStripMenuItem = new ToolStripMenuItem();
            processBillingToolStripMenuItem = new ToolStripMenuItem();
            transferRoomToolStripMenuItem = new ToolStripMenuItem();
            btnRecords = new Button();
            panel1 = new Panel();
            label4 = new Label();
            pictureBox1 = new PictureBox();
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
            cmbReason = new ComboBox();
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
            dgvCheckOut = new DataGridView();
            contextMenuStrip1.SuspendLayout();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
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
            ((System.ComponentModel.ISupportInitialize)dgvCheckOut).BeginInit();
            SuspendLayout();
            // 
            // btnLogout
            // 
            btnLogout.BackColor = Color.FromArgb(255, 100, 100);
            btnLogout.FlatStyle = FlatStyle.Popup;
            btnLogout.Font = new Font("Constantia", 9.75F, FontStyle.Bold);
            btnLogout.ForeColor = Color.White;
            btnLogout.Location = new Point(35, 973);
            btnLogout.Name = "btnLogout";
            btnLogout.Size = new Size(263, 43);
            btnLogout.TabIndex = 39;
            btnLogout.Text = "LOGOUT";
            btnLogout.UseVisualStyleBackColor = false;
            btnLogout.Click += btnLogout_Click;
            // 
            // btnBilling
            // 
            btnBilling.BackColor = Color.FromArgb(48, 91, 171);
            btnBilling.FlatStyle = FlatStyle.Popup;
            btnBilling.Font = new Font("Constantia", 9.75F, FontStyle.Bold);
            btnBilling.ForeColor = Color.White;
            btnBilling.Location = new Point(35, 521);
            btnBilling.Name = "btnBilling";
            btnBilling.Size = new Size(263, 43);
            btnBilling.TabIndex = 38;
            btnBilling.Text = "BILLING PAYMENT";
            btnBilling.UseVisualStyleBackColor = false;
            btnBilling.Click += btnBilling_Click;
            // 
            // btnCheckOut
            // 
            btnCheckOut.BackColor = Color.FromArgb(48, 91, 171);
            btnCheckOut.FlatStyle = FlatStyle.Popup;
            btnCheckOut.Font = new Font("Constantia", 9.75F, FontStyle.Bold);
            btnCheckOut.ForeColor = Color.White;
            btnCheckOut.Location = new Point(35, 463);
            btnCheckOut.Name = "btnCheckOut";
            btnCheckOut.Size = new Size(263, 43);
            btnCheckOut.TabIndex = 37;
            btnCheckOut.Text = "CHECK OUT";
            btnCheckOut.UseVisualStyleBackColor = false;
            // 
            // btnCheckIn
            // 
            btnCheckIn.BackColor = Color.FromArgb(48, 91, 171);
            btnCheckIn.FlatStyle = FlatStyle.Popup;
            btnCheckIn.Font = new Font("Constantia", 9.75F, FontStyle.Bold);
            btnCheckIn.ForeColor = Color.White;
            btnCheckIn.Location = new Point(35, 405);
            btnCheckIn.Name = "btnCheckIn";
            btnCheckIn.Size = new Size(263, 43);
            btnCheckIn.TabIndex = 36;
            btnCheckIn.Text = "CHECK IN";
            btnCheckIn.UseVisualStyleBackColor = false;
            btnCheckIn.Click += btnCheckIn_Click;
            // 
            // btnReservation
            // 
            btnReservation.BackColor = Color.FromArgb(48, 91, 171);
            btnReservation.FlatStyle = FlatStyle.Popup;
            btnReservation.Font = new Font("Constantia", 9.75F, FontStyle.Bold);
            btnReservation.ForeColor = Color.White;
            btnReservation.Location = new Point(35, 348);
            btnReservation.Name = "btnReservation";
            btnReservation.Size = new Size(263, 43);
            btnReservation.TabIndex = 35;
            btnReservation.Text = "RESERVATION";
            btnReservation.UseVisualStyleBackColor = false;
            btnReservation.Click += btnReservation_Click;
            // 
            // btnGuestManagement
            // 
            btnGuestManagement.BackColor = Color.FromArgb(48, 91, 171);
            btnGuestManagement.FlatStyle = FlatStyle.Popup;
            btnGuestManagement.Font = new Font("Constantia", 9.75F, FontStyle.Bold);
            btnGuestManagement.ForeColor = Color.White;
            btnGuestManagement.Location = new Point(35, 293);
            btnGuestManagement.Name = "btnGuestManagement";
            btnGuestManagement.Size = new Size(263, 43);
            btnGuestManagement.TabIndex = 34;
            btnGuestManagement.Text = "GUEST";
            btnGuestManagement.UseVisualStyleBackColor = false;
            btnGuestManagement.Click += btnGuestManagement_Click;
            // 
            // btnRoom
            // 
            btnRoom.BackColor = Color.FromArgb(48, 91, 171);
            btnRoom.FlatStyle = FlatStyle.Popup;
            btnRoom.Font = new Font("Constantia", 9.75F, FontStyle.Bold);
            btnRoom.ForeColor = Color.White;
            btnRoom.Location = new Point(35, 237);
            btnRoom.Name = "btnRoom";
            btnRoom.Size = new Size(263, 43);
            btnRoom.TabIndex = 33;
            btnRoom.Text = "ROOM";
            btnRoom.UseVisualStyleBackColor = false;
            btnRoom.Click += btnRoom_Click;
            // 
            // btnDashboard
            // 
            btnDashboard.BackColor = Color.FromArgb(48, 91, 171);
            btnDashboard.FlatStyle = FlatStyle.Popup;
            btnDashboard.Font = new Font("Constantia", 9.75F, FontStyle.Bold);
            btnDashboard.ForeColor = Color.White;
            btnDashboard.Location = new Point(35, 181);
            btnDashboard.Name = "btnDashboard";
            btnDashboard.Size = new Size(263, 43);
            btnDashboard.TabIndex = 32;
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
            label1.Size = new Size(160, 36);
            label1.TabIndex = 40;
            label1.Text = "Check Out";
            // 
            // lblPendingCheckOut
            // 
            lblPendingCheckOut.AutoSize = true;
            lblPendingCheckOut.Font = new Font("Constantia", 20.25F, FontStyle.Bold);
            lblPendingCheckOut.ForeColor = Color.White;
            lblPendingCheckOut.Location = new Point(321, 30);
            lblPendingCheckOut.Name = "lblPendingCheckOut";
            lblPendingCheckOut.Size = new Size(24, 33);
            lblPendingCheckOut.TabIndex = 42;
            lblPendingCheckOut.Text = "-";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Constantia", 20.25F, FontStyle.Bold);
            label3.ForeColor = Color.White;
            label3.Location = new Point(24, 30);
            label3.Name = "label3";
            label3.Size = new Size(276, 33);
            label3.TabIndex = 41;
            label3.Text = "Pending Check-Outs";
            // 
            // txtSearch
            // 
            txtSearch.Font = new Font("Segoe UI", 18F);
            txtSearch.Location = new Point(24, 93);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(1465, 39);
            txtSearch.TabIndex = 43;
            txtSearch.TextChanged += txtSearch_TextChanged;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Constantia", 20.25F, FontStyle.Bold);
            label2.ForeColor = Color.White;
            label2.Location = new Point(1060, 137);
            label2.Name = "label2";
            label2.Size = new Size(429, 33);
            label2.TabIndex = 44;
            label2.Text = "Press 'Right-Click' to view details";
            // 
            // contextMenuStrip1
            // 
            contextMenuStrip1.Items.AddRange(new ToolStripItem[] { processCheckOutToolStripMenuItem, processBillingToolStripMenuItem, transferRoomToolStripMenuItem });
            contextMenuStrip1.Name = "contextMenuStrip1";
            contextMenuStrip1.Size = new Size(176, 70);
            // 
            // processCheckOutToolStripMenuItem
            // 
            processCheckOutToolStripMenuItem.Name = "processCheckOutToolStripMenuItem";
            processCheckOutToolStripMenuItem.Size = new Size(175, 22);
            processCheckOutToolStripMenuItem.Text = "Process Check-Out";
            processCheckOutToolStripMenuItem.Click += processCheckOutToolStripMenuItem_Click;
            // 
            // processBillingToolStripMenuItem
            // 
            processBillingToolStripMenuItem.Name = "processBillingToolStripMenuItem";
            processBillingToolStripMenuItem.Size = new Size(175, 22);
            processBillingToolStripMenuItem.Text = "Process Billing";
            processBillingToolStripMenuItem.Click += btnBilling_Click;
            // 
            // transferRoomToolStripMenuItem
            // 
            transferRoomToolStripMenuItem.Name = "transferRoomToolStripMenuItem";
            transferRoomToolStripMenuItem.Size = new Size(175, 22);
            transferRoomToolStripMenuItem.Text = "Transfer Room";
            transferRoomToolStripMenuItem.Click += transferRoomToolStripMenuItem_Click;
            // 
            // btnRecords
            // 
            btnRecords.BackColor = Color.FromArgb(48, 91, 171);
            btnRecords.FlatStyle = FlatStyle.Popup;
            btnRecords.Font = new Font("Constantia", 9.75F, FontStyle.Bold);
            btnRecords.ForeColor = Color.White;
            btnRecords.Location = new Point(35, 579);
            btnRecords.Name = "btnRecords";
            btnRecords.Size = new Size(263, 43);
            btnRecords.TabIndex = 46;
            btnRecords.Text = "BOOKED RECORDS";
            btnRecords.UseVisualStyleBackColor = false;
            btnRecords.Click += btnRecords_Click;
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(19, 52, 113);
            panel1.Controls.Add(label4);
            panel1.Controls.Add(pictureBox1);
            panel1.Controls.Add(btnLogout);
            panel1.Controls.Add(btnReservation);
            panel1.Controls.Add(btnRecords);
            panel1.Controls.Add(btnDashboard);
            panel1.Controls.Add(btnBilling);
            panel1.Controls.Add(btnRoom);
            panel1.Controls.Add(btnCheckOut);
            panel1.Controls.Add(btnGuestManagement);
            panel1.Controls.Add(btnCheckIn);
            panel1.Location = new Point(0, -1);
            panel1.Name = "panel1";
            panel1.Size = new Size(336, 1044);
            panel1.TabIndex = 47;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            label4.ForeColor = Color.FromArgb(101, 138, 208);
            label4.Location = new Point(27, 160);
            label4.Name = "label4";
            label4.Size = new Size(86, 15);
            label4.TabIndex = 48;
            label4.Text = "NAVIGATIONS";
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
            pictureBox1.TabIndex = 47;
            pictureBox1.TabStop = false;
            // 
            // panel2
            // 
            panel2.BackColor = Color.FromArgb(7, 31, 77);
            panel2.Controls.Add(label1);
            panel2.Location = new Point(334, -1);
            panel2.Name = "panel2";
            panel2.Size = new Size(1572, 108);
            panel2.TabIndex = 48;
            // 
            // panel3
            // 
            panel3.BackColor = Color.FromArgb(48, 91, 171);
            panel3.Controls.Add(pnlTransfer);
            panel3.Controls.Add(dgvCheckOut);
            panel3.Controls.Add(label3);
            panel3.Controls.Add(lblPendingCheckOut);
            panel3.Controls.Add(label2);
            panel3.Controls.Add(txtSearch);
            panel3.Font = new Font("Constantia", 20.25F, FontStyle.Bold);
            panel3.ForeColor = Color.White;
            panel3.Location = new Point(367, 140);
            panel3.Name = "panel3";
            panel3.Size = new Size(1510, 877);
            panel3.TabIndex = 49;
            // 
            // pnlTransfer
            // 
            pnlTransfer.BackColor = SystemColors.InactiveCaption;
            pnlTransfer.Controls.Add(pnlTransferRoomList);
            pnlTransfer.Controls.Add(txtOther);
            pnlTransfer.Controls.Add(label6);
            pnlTransfer.Controls.Add(cmbReason);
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
            pnlTransfer.Location = new Point(471, 68);
            pnlTransfer.Name = "pnlTransfer";
            pnlTransfer.Size = new Size(595, 774);
            pnlTransfer.TabIndex = 69;
            // 
            // pnlTransferRoomList
            // 
            pnlTransferRoomList.BackColor = Color.FromArgb(48, 91, 171);
            pnlTransferRoomList.Controls.Add(btnRoomListSelect);
            pnlTransferRoomList.Controls.Add(txtSearchRoom);
            pnlTransferRoomList.Controls.Add(label23);
            pnlTransferRoomList.Controls.Add(dgvRoomList);
            pnlTransferRoomList.Location = new Point(14, 323);
            pnlTransferRoomList.Name = "pnlTransferRoomList";
            pnlTransferRoomList.Size = new Size(572, 269);
            pnlTransferRoomList.TabIndex = 82;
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
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = SystemColors.Window;
            dataGridViewCellStyle1.Font = new Font("Calibri", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dataGridViewCellStyle1.ForeColor = Color.Black;
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.False;
            dgvRoomList.DefaultCellStyle = dataGridViewCellStyle1;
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
            label6.ForeColor = Color.Black;
            label6.Location = new Point(17, 581);
            label6.Name = "label6";
            label6.Size = new Size(73, 23);
            label6.TabIndex = 84;
            label6.Text = "Reason:";
            // 
            // cmbReason
            // 
            cmbReason.FormattingEnabled = true;
            cmbReason.Location = new Point(17, 607);
            cmbReason.Name = "cmbReason";
            cmbReason.Size = new Size(569, 31);
            cmbReason.TabIndex = 83;
            cmbReason.SelectedIndexChanged += cmbReason_SelectedIndexChanged;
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
            pnlInclusionTransfer.ForeColor = Color.Black;
            pnlInclusionTransfer.Location = new Point(14, 366);
            pnlInclusionTransfer.Name = "pnlInclusionTransfer";
            pnlInclusionTransfer.Size = new Size(572, 187);
            pnlInclusionTransfer.TabIndex = 80;
            // 
            // lblDescriptionPayment
            // 
            lblDescriptionPayment.AutoSize = true;
            lblDescriptionPayment.Font = new Font("Calibri", 14.25F, FontStyle.Bold);
            lblDescriptionPayment.ForeColor = Color.Black;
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
            label5.ForeColor = Color.Black;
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
            label60.ForeColor = Color.Black;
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
            label51.ForeColor = Color.Black;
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
            // dgvCheckOut
            // 
            dgvCheckOut.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvCheckOut.BackgroundColor = SystemColors.ActiveCaption;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = SystemColors.Control;
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle2.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle2.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
            dgvCheckOut.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            dgvCheckOut.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = SystemColors.Window;
            dataGridViewCellStyle3.Font = new Font("Segoe UI", 11.25F);
            dataGridViewCellStyle3.ForeColor = Color.Black;
            dataGridViewCellStyle3.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle3.SelectionForeColor = SystemColors.ButtonHighlight;
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.False;
            dgvCheckOut.DefaultCellStyle = dataGridViewCellStyle3;
            dgvCheckOut.GridColor = SystemColors.InactiveCaption;
            dgvCheckOut.Location = new Point(24, 173);
            dgvCheckOut.Name = "dgvCheckOut";
            dataGridViewCellStyle4.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = SystemColors.Control;
            dataGridViewCellStyle4.Font = new Font("Segoe UI", 11.25F);
            dataGridViewCellStyle4.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle4.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle4.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle4.WrapMode = DataGridViewTriState.True;
            dgvCheckOut.RowHeadersDefaultCellStyle = dataGridViewCellStyle4;
            dgvCheckOut.Size = new Size(1465, 683);
            dgvCheckOut.TabIndex = 45;
            dgvCheckOut.CellFormatting += dgvCheckIn_CellFormatting;
            dgvCheckOut.CellMouseDown += dgvCheckOut_CellMouseDown;
            // 
            // frmCheckOut
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1904, 1041);
            Controls.Add(panel2);
            Controls.Add(panel1);
            Controls.Add(panel3);
            Name = "frmCheckOut";
            StartPosition = FormStartPosition.CenterScreen;
            Load += frmCheckOut_Load;
            contextMenuStrip1.ResumeLayout(false);
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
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
            ((System.ComponentModel.ISupportInitialize)dgvCheckOut).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Button btnLogout;
        private Button btnBilling;
        private Button btnCheckOut;
        private Button btnCheckIn;
        private Button btnReservation;
        private Button btnGuestManagement;
        private Button btnRoom;
        private Button btnDashboard;
        private Label label1;
        private Label lblPendingCheckOut;
        private Label label3;
        private TextBox txtSearch;
        private Label label2;
        private ContextMenuStrip contextMenuStrip1;
        private ToolStripMenuItem processCheckOutToolStripMenuItem;
        private ToolStripMenuItem processBillingToolStripMenuItem;
        private Button btnRecords;
        private Panel panel1;
        private Panel panel2;
        private Panel panel3;
        private PictureBox pictureBox1;
        private Label label4;
        private DataGridView dgvCheckOut;
        private ToolStripMenuItem transferRoomToolStripMenuItem;
        private Panel pnlTransfer;
        private TextBox txtOther;
        private Label label6;
        private ComboBox cmbReason;
        private Button btnRoomSelect;
        private TextBox txtRoom;
        private Button btnCancel;
        private Button btnTransfer;
        private Panel panel18;
        private Label label49;
        private Panel pnlInclusionTransfer;
        private Label lblDescriptionPayment;
        private Panel panel20;
        private TextBox txtNumberOfGuest;
        private Label label5;
        private Label label60;
        private Label label51;
        private TextBox txtReservationID;
        private TextBox txtFullName;
        private Panel panel22;
        private Label lblPaymentPriceHeader;
        private Label label54;
        private Panel panel21;
        private Label label59;
        private Panel pnlTransferRoomList;
        private Button btnRoomListSelect;
        private TextBox txtSearchRoom;
        private Label label23;
        private DataGridView dgvRoomList;
    }
}