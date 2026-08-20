namespace KhayelitshalLibrary
{
    partial class MemberForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MemberForm));
            pnlHeader = new Panel();
            lblTitle = new Label();
            pnlMemberInfo = new Panel();
            dtpJoinDate = new DateTimePicker();
            lblJoinDate = new Label();
            txtEmail = new TextBox();
            lblEmail = new Label();
            txtPhone = new TextBox();
            lblPhone = new Label();
            txtAddress = new TextBox();
            lblAddress = new Label();
            txtLastName = new TextBox();
            lblLastName = new Label();
            txtFirstName = new TextBox();
            lblFirstName = new Label();
            txtMemberID = new TextBox();
            lblMemberID = new Label();
            lblMemberInfo = new Label();
            btnAdd = new Button();
            btnUpdate = new Button();
            btnDelete = new Button();
            btnClear = new Button();
            btnSearch = new Button();
            pnlButtons = new Panel();
            pnlSearch = new Panel();
            txtSearch = new TextBox();
            lblSearch = new Label();
            panel1 = new Panel();
            dgvMembers = new DataGridView();
            lblRecords = new Label();
            pictureBox1 = new PictureBox();
            pnlHeader.SuspendLayout();
            pnlMemberInfo.SuspendLayout();
            pnlButtons.SuspendLayout();
            pnlSearch.SuspendLayout();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvMembers).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // pnlHeader
            // 
            pnlHeader.BackColor = Color.FromArgb(128, 0, 32);
            pnlHeader.BorderStyle = BorderStyle.FixedSingle;
            pnlHeader.Controls.Add(lblTitle);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.ForeColor = SystemColors.ControlLightLight;
            pnlHeader.Location = new Point(0, 0);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(786, 70);
            pnlHeader.TabIndex = 0;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblTitle.Location = new Point(201, 11);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(374, 41);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "MEMBER MANAGEMENT";
            // 
            // pnlMemberInfo
            // 
            pnlMemberInfo.BackColor = Color.FromArgb(74, 4, 4);
            pnlMemberInfo.BorderStyle = BorderStyle.FixedSingle;
            pnlMemberInfo.Controls.Add(dtpJoinDate);
            pnlMemberInfo.Controls.Add(lblJoinDate);
            pnlMemberInfo.Controls.Add(txtEmail);
            pnlMemberInfo.Controls.Add(lblEmail);
            pnlMemberInfo.Controls.Add(txtPhone);
            pnlMemberInfo.Controls.Add(lblPhone);
            pnlMemberInfo.Controls.Add(txtAddress);
            pnlMemberInfo.Controls.Add(lblAddress);
            pnlMemberInfo.Controls.Add(txtLastName);
            pnlMemberInfo.Controls.Add(lblLastName);
            pnlMemberInfo.Controls.Add(txtFirstName);
            pnlMemberInfo.Controls.Add(lblFirstName);
            pnlMemberInfo.Controls.Add(txtMemberID);
            pnlMemberInfo.Controls.Add(lblMemberID);
            pnlMemberInfo.Controls.Add(lblMemberInfo);
            pnlMemberInfo.ForeColor = SystemColors.ControlLightLight;
            pnlMemberInfo.Location = new Point(12, 76);
            pnlMemberInfo.Name = "pnlMemberInfo";
            pnlMemberInfo.Size = new Size(760, 326);
            pnlMemberInfo.TabIndex = 1;
            // 
            // dtpJoinDate
            // 
            dtpJoinDate.Format = DateTimePickerFormat.Short;
            dtpJoinDate.Location = new Point(131, 279);
            dtpJoinDate.Name = "dtpJoinDate";
            dtpJoinDate.Size = new Size(177, 27);
            dtpJoinDate.TabIndex = 13;
            // 
            // lblJoinDate
            // 
            lblJoinDate.AutoSize = true;
            lblJoinDate.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblJoinDate.Location = new Point(13, 279);
            lblJoinDate.Name = "lblJoinDate";
            lblJoinDate.Size = new Size(79, 20);
            lblJoinDate.TabIndex = 2;
            lblJoinDate.Text = "Join Date:";
            // 
            // txtEmail
            // 
            txtEmail.Location = new Point(361, 224);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(263, 27);
            txtEmail.TabIndex = 12;
            // 
            // lblEmail
            // 
            lblEmail.AutoSize = true;
            lblEmail.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblEmail.Location = new Point(306, 227);
            lblEmail.Name = "lblEmail";
            lblEmail.Size = new Size(51, 20);
            lblEmail.TabIndex = 11;
            lblEmail.Text = "Email:";
            // 
            // txtPhone
            // 
            txtPhone.Location = new Point(131, 224);
            txtPhone.Name = "txtPhone";
            txtPhone.Size = new Size(100, 27);
            txtPhone.TabIndex = 10;
            // 
            // lblPhone
            // 
            lblPhone.AutoSize = true;
            lblPhone.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblPhone.Location = new Point(13, 227);
            lblPhone.Name = "lblPhone";
            lblPhone.Size = new Size(57, 20);
            lblPhone.TabIndex = 9;
            lblPhone.Text = "Phone:";
            // 
            // txtAddress
            // 
            txtAddress.Location = new Point(131, 146);
            txtAddress.Multiline = true;
            txtAddress.Name = "txtAddress";
            txtAddress.Size = new Size(493, 49);
            txtAddress.TabIndex = 8;
            // 
            // lblAddress
            // 
            lblAddress.AutoSize = true;
            lblAddress.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblAddress.Location = new Point(13, 149);
            lblAddress.Name = "lblAddress";
            lblAddress.Size = new Size(70, 20);
            lblAddress.TabIndex = 7;
            lblAddress.Text = "Address:";
            // 
            // txtLastName
            // 
            txtLastName.Location = new Point(448, 97);
            txtLastName.Name = "txtLastName";
            txtLastName.Size = new Size(176, 27);
            txtLastName.TabIndex = 6;
            // 
            // lblLastName
            // 
            lblLastName.AutoSize = true;
            lblLastName.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblLastName.Location = new Point(346, 100);
            lblLastName.Name = "lblLastName";
            lblLastName.Size = new Size(88, 20);
            lblLastName.TabIndex = 5;
            lblLastName.Text = "Last Name:";
            // 
            // txtFirstName
            // 
            txtFirstName.Location = new Point(131, 97);
            txtFirstName.Name = "txtFirstName";
            txtFirstName.Size = new Size(177, 27);
            txtFirstName.TabIndex = 4;
            // 
            // lblFirstName
            // 
            lblFirstName.AutoSize = true;
            lblFirstName.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblFirstName.Location = new Point(13, 97);
            lblFirstName.Name = "lblFirstName";
            lblFirstName.Size = new Size(90, 20);
            lblFirstName.TabIndex = 3;
            lblFirstName.Text = "First Name:";
            // 
            // txtMemberID
            // 
            txtMemberID.Location = new Point(131, 52);
            txtMemberID.Name = "txtMemberID";
            txtMemberID.ReadOnly = true;
            txtMemberID.Size = new Size(39, 27);
            txtMemberID.TabIndex = 2;
            // 
            // lblMemberID
            // 
            lblMemberID.AutoSize = true;
            lblMemberID.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblMemberID.Location = new Point(13, 55);
            lblMemberID.Name = "lblMemberID";
            lblMemberID.Size = new Size(92, 20);
            lblMemberID.TabIndex = 1;
            lblMemberID.Text = "Member ID:";
            // 
            // lblMemberInfo
            // 
            lblMemberInfo.AutoSize = true;
            lblMemberInfo.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblMemberInfo.Location = new Point(13, 13);
            lblMemberInfo.Name = "lblMemberInfo";
            lblMemberInfo.Size = new Size(157, 20);
            lblMemberInfo.TabIndex = 0;
            lblMemberInfo.Text = "Member Information";
            // 
            // btnAdd
            // 
            btnAdd.BackColor = Color.FromArgb(40, 40, 43);
            btnAdd.FlatAppearance.BorderColor = Color.Black;
            btnAdd.FlatAppearance.BorderSize = 2;
            btnAdd.FlatStyle = FlatStyle.Flat;
            btnAdd.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnAdd.ForeColor = Color.White;
            btnAdd.Location = new Point(14, 13);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(94, 29);
            btnAdd.TabIndex = 14;
            btnAdd.Text = "ADD";
            btnAdd.UseVisualStyleBackColor = false;
            btnAdd.Click += btnAdd_Click;
            // 
            // btnUpdate
            // 
            btnUpdate.BackColor = Color.FromArgb(40, 40, 43);
            btnUpdate.FlatAppearance.BorderColor = Color.Black;
            btnUpdate.FlatAppearance.BorderSize = 2;
            btnUpdate.FlatStyle = FlatStyle.Flat;
            btnUpdate.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnUpdate.ForeColor = Color.White;
            btnUpdate.Location = new Point(132, 13);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(94, 29);
            btnUpdate.TabIndex = 15;
            btnUpdate.Text = "UPDATE";
            btnUpdate.UseVisualStyleBackColor = false;
            btnUpdate.Click += btnUpdate_Click;
            // 
            // btnDelete
            // 
            btnDelete.BackColor = Color.FromArgb(40, 40, 43);
            btnDelete.FlatAppearance.BorderColor = Color.Black;
            btnDelete.FlatAppearance.BorderSize = 2;
            btnDelete.FlatStyle = FlatStyle.Flat;
            btnDelete.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnDelete.ForeColor = Color.White;
            btnDelete.Location = new Point(261, 13);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(94, 29);
            btnDelete.TabIndex = 16;
            btnDelete.Text = "DELETE";
            btnDelete.UseVisualStyleBackColor = false;
            btnDelete.Click += btnDelete_Click;
            // 
            // btnClear
            // 
            btnClear.BackColor = Color.FromArgb(40, 40, 43);
            btnClear.FlatAppearance.BorderColor = Color.Black;
            btnClear.FlatAppearance.BorderSize = 2;
            btnClear.FlatStyle = FlatStyle.Flat;
            btnClear.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnClear.ForeColor = Color.White;
            btnClear.Location = new Point(382, 13);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(94, 29);
            btnClear.TabIndex = 17;
            btnClear.Text = "CLEAR";
            btnClear.UseVisualStyleBackColor = false;
            btnClear.Click += btnClear_Click;
            // 
            // btnSearch
            // 
            btnSearch.BackColor = Color.FromArgb(40, 40, 43);
            btnSearch.FlatAppearance.BorderColor = Color.Black;
            btnSearch.FlatAppearance.BorderSize = 2;
            btnSearch.FlatStyle = FlatStyle.Flat;
            btnSearch.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnSearch.ForeColor = Color.White;
            btnSearch.Location = new Point(447, 10);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(94, 29);
            btnSearch.TabIndex = 18;
            btnSearch.Text = "SEARCH";
            btnSearch.UseVisualStyleBackColor = false;
            btnSearch.Click += btnSearch_Click;
            // 
            // pnlButtons
            // 
            pnlButtons.BackColor = Color.FromArgb(74, 4, 4);
            pnlButtons.BorderStyle = BorderStyle.FixedSingle;
            pnlButtons.Controls.Add(btnAdd);
            pnlButtons.Controls.Add(btnUpdate);
            pnlButtons.Controls.Add(btnDelete);
            pnlButtons.Controls.Add(btnClear);
            pnlButtons.ForeColor = SystemColors.ControlLightLight;
            pnlButtons.Location = new Point(12, 408);
            pnlButtons.Name = "pnlButtons";
            pnlButtons.Size = new Size(760, 55);
            pnlButtons.TabIndex = 19;
            // 
            // pnlSearch
            // 
            pnlSearch.BackColor = Color.FromArgb(74, 4, 4);
            pnlSearch.BorderStyle = BorderStyle.FixedSingle;
            pnlSearch.Controls.Add(txtSearch);
            pnlSearch.Controls.Add(btnSearch);
            pnlSearch.Controls.Add(lblSearch);
            pnlSearch.ForeColor = SystemColors.ControlLightLight;
            pnlSearch.Location = new Point(12, 469);
            pnlSearch.Name = "pnlSearch";
            pnlSearch.Size = new Size(760, 55);
            pnlSearch.TabIndex = 20;
            // 
            // txtSearch
            // 
            txtSearch.ForeColor = SystemColors.ActiveCaptionText;
            txtSearch.Location = new Point(107, 10);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(308, 27);
            txtSearch.TabIndex = 1;
            // 
            // lblSearch
            // 
            lblSearch.AutoSize = true;
            lblSearch.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblSearch.Location = new Point(13, 13);
            lblSearch.Name = "lblSearch";
            lblSearch.Size = new Size(59, 20);
            lblSearch.TabIndex = 0;
            lblSearch.Text = "Search:";
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(74, 4, 4);
            panel1.BorderStyle = BorderStyle.FixedSingle;
            panel1.Controls.Add(dgvMembers);
            panel1.Controls.Add(lblRecords);
            panel1.ForeColor = SystemColors.ActiveCaptionText;
            panel1.Location = new Point(12, 530);
            panel1.Name = "panel1";
            panel1.Size = new Size(760, 250);
            panel1.TabIndex = 21;
            // 
            // dgvMembers
            // 
            dgvMembers.AllowUserToAddRows = false;
            dgvMembers.AllowUserToDeleteRows = false;
            dgvMembers.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvMembers.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvMembers.Location = new Point(14, 36);
            dgvMembers.MultiSelect = false;
            dgvMembers.Name = "dgvMembers";
            dgvMembers.ReadOnly = true;
            dgvMembers.RowHeadersWidth = 51;
            dgvMembers.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvMembers.Size = new Size(728, 209);
            dgvMembers.TabIndex = 1;
            dgvMembers.CellClick += dgvMembers_CellClick_1;
            // 
            // lblRecords
            // 
            lblRecords.AutoSize = true;
            lblRecords.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblRecords.ForeColor = SystemColors.ControlLightLight;
            lblRecords.Location = new Point(14, 11);
            lblRecords.Name = "lblRecords";
            lblRecords.Size = new Size(128, 20);
            lblRecords.TabIndex = 0;
            lblRecords.Text = "Member Records";
            // 
            // pictureBox1
            // 
            pictureBox1.Dock = DockStyle.Fill;
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(0, 0);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(786, 792);
            pictureBox1.SizeMode = PictureBoxSizeMode.CenterImage;
            pictureBox1.TabIndex = 22;
            pictureBox1.TabStop = false;
            pictureBox1.WaitOnLoad = true;
            // 
            // MemberForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(786, 792);
            Controls.Add(panel1);
            Controls.Add(pnlSearch);
            Controls.Add(pnlButtons);
            Controls.Add(pnlMemberInfo);
            Controls.Add(pnlHeader);
            Controls.Add(pictureBox1);
            Name = "MemberForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "MemberForm";
            Load += MemberForm_Load;
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            pnlMemberInfo.ResumeLayout(false);
            pnlMemberInfo.PerformLayout();
            pnlButtons.ResumeLayout(false);
            pnlSearch.ResumeLayout(false);
            pnlSearch.PerformLayout();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvMembers).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlHeader;
        private Label lblTitle;
        private Panel pnlMemberInfo;
        private Label lblMemberID;
        private Label lblMemberInfo;
        private Label lblFirstName;
        private TextBox txtMemberID;
        private TextBox txtLastName;
        private Label lblLastName;
        private TextBox txtFirstName;
        private TextBox txtAddress;
        private Label lblAddress;
        private TextBox txtEmail;
        private Label lblEmail;
        private TextBox txtPhone;
        private Label lblPhone;
        private Button btnAdd;
        private DateTimePicker dtpJoinDate;
        private Label lblJoinDate;
        private Button btnSearch;
        private Button btnClear;
        private Button btnDelete;
        private Button btnUpdate;
        private Panel pnlButtons;
        private Panel pnlSearch;
        private TextBox txtSearch;
        private Label lblSearch;
        private Panel panel1;
        private Label lblRecords;
        private DataGridView dgvMembers;
        private PictureBox pictureBox1;
    }
}