namespace KhayelitshalLibrary
{
    partial class LoanForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(LoanForm));
            pictureBox1 = new PictureBox();
            pnlHeader = new Panel();
            lblLoanForm = new Label();
            pnlLoanDetails = new Panel();
            btnClearLoan = new Button();
            lblLoanDetails = new Label();
            btnAddLoan = new Button();
            dtpDueDate = new DateTimePicker();
            dtpLoanDate = new DateTimePicker();
            cmbStaff = new ComboBox();
            cmbBookCopy = new ComboBox();
            cmbMember = new ComboBox();
            txtLoanID = new TextBox();
            lblDueDate = new Label();
            lblLoanDate = new Label();
            lblStaff = new Label();
            lblBookCopy = new Label();
            lblMember = new Label();
            lblLoanID = new Label();
            pnlReturnDetails = new Panel();
            dtpReturnDate = new DateTimePicker();
            btnClearReturn = new Button();
            lblReturnDetails = new Label();
            btnReturnBook = new Button();
            txtReturnLoan = new TextBox();
            lblReturnDate = new Label();
            lblReturnLoan = new Label();
            panel1 = new Panel();
            lblSearch = new Label();
            txtSearch = new TextBox();
            btnShowAll = new Button();
            btnSearch = new Button();
            pnlLoans = new Panel();
            dgvLoans = new DataGridView();
            lblLoanRecords = new Label();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            pnlHeader.SuspendLayout();
            pnlLoanDetails.SuspendLayout();
            pnlReturnDetails.SuspendLayout();
            panel1.SuspendLayout();
            pnlLoans.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvLoans).BeginInit();
            SuspendLayout();
            // 
            // pictureBox1
            // 
            pictureBox1.Dock = DockStyle.Fill;
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(0, 0);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(820, 861);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            // 
            // pnlHeader
            // 
            pnlHeader.BackColor = Color.FromArgb(1, 9, 56);
            pnlHeader.BorderStyle = BorderStyle.FixedSingle;
            pnlHeader.Controls.Add(lblLoanForm);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(0, 0);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(820, 55);
            pnlHeader.TabIndex = 1;
            // 
            // lblLoanForm
            // 
            lblLoanForm.AutoSize = true;
            lblLoanForm.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblLoanForm.ForeColor = Color.White;
            lblLoanForm.Location = new Point(243, 6);
            lblLoanForm.Name = "lblLoanForm";
            lblLoanForm.Size = new Size(283, 41);
            lblLoanForm.TabIndex = 0;
            lblLoanForm.Text = "LOANS / RETURNS";
            // 
            // pnlLoanDetails
            // 
            pnlLoanDetails.BackColor = Color.FromArgb(54, 8, 74);
            pnlLoanDetails.Controls.Add(btnClearLoan);
            pnlLoanDetails.Controls.Add(lblLoanDetails);
            pnlLoanDetails.Controls.Add(btnAddLoan);
            pnlLoanDetails.Controls.Add(dtpDueDate);
            pnlLoanDetails.Controls.Add(dtpLoanDate);
            pnlLoanDetails.Controls.Add(cmbStaff);
            pnlLoanDetails.Controls.Add(cmbBookCopy);
            pnlLoanDetails.Controls.Add(cmbMember);
            pnlLoanDetails.Controls.Add(txtLoanID);
            pnlLoanDetails.Controls.Add(lblDueDate);
            pnlLoanDetails.Controls.Add(lblLoanDate);
            pnlLoanDetails.Controls.Add(lblStaff);
            pnlLoanDetails.Controls.Add(lblBookCopy);
            pnlLoanDetails.Controls.Add(lblMember);
            pnlLoanDetails.Controls.Add(lblLoanID);
            pnlLoanDetails.Location = new Point(12, 61);
            pnlLoanDetails.Name = "pnlLoanDetails";
            pnlLoanDetails.Size = new Size(395, 421);
            pnlLoanDetails.TabIndex = 2;
            // 
            // btnClearLoan
            // 
            btnClearLoan.BackColor = Color.FromArgb(179, 21, 84);
            btnClearLoan.FlatAppearance.BorderColor = Color.Black;
            btnClearLoan.FlatAppearance.BorderSize = 2;
            btnClearLoan.FlatStyle = FlatStyle.Flat;
            btnClearLoan.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnClearLoan.ForeColor = Color.White;
            btnClearLoan.Location = new Point(222, 367);
            btnClearLoan.Name = "btnClearLoan";
            btnClearLoan.Size = new Size(121, 29);
            btnClearLoan.TabIndex = 19;
            btnClearLoan.Text = "Clear";
            btnClearLoan.UseVisualStyleBackColor = false;
            // 
            // lblLoanDetails
            // 
            lblLoanDetails.AutoSize = true;
            lblLoanDetails.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblLoanDetails.ForeColor = SystemColors.Control;
            lblLoanDetails.Location = new Point(110, 12);
            lblLoanDetails.Name = "lblLoanDetails";
            lblLoanDetails.Size = new Size(120, 25);
            lblLoanDetails.TabIndex = 18;
            lblLoanDetails.Text = "Loan Details";
            // 
            // btnAddLoan
            // 
            btnAddLoan.BackColor = Color.FromArgb(179, 21, 84);
            btnAddLoan.FlatAppearance.BorderColor = Color.Black;
            btnAddLoan.FlatAppearance.BorderSize = 2;
            btnAddLoan.FlatStyle = FlatStyle.Flat;
            btnAddLoan.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnAddLoan.ForeColor = Color.WhiteSmoke;
            btnAddLoan.Location = new Point(50, 367);
            btnAddLoan.Name = "btnAddLoan";
            btnAddLoan.Size = new Size(121, 29);
            btnAddLoan.TabIndex = 17;
            btnAddLoan.Text = "Add Loan";
            btnAddLoan.UseVisualStyleBackColor = false;
            btnAddLoan.Click += btnAddLoan_Click;
            // 
            // dtpDueDate
            // 
            dtpDueDate.Format = DateTimePickerFormat.Short;
            dtpDueDate.Location = new Point(110, 300);
            dtpDueDate.Name = "dtpDueDate";
            dtpDueDate.Size = new Size(123, 27);
            dtpDueDate.TabIndex = 16;
            // 
            // dtpLoanDate
            // 
            dtpLoanDate.Format = DateTimePickerFormat.Short;
            dtpLoanDate.Location = new Point(110, 250);
            dtpLoanDate.Name = "dtpLoanDate";
            dtpLoanDate.Size = new Size(123, 27);
            dtpLoanDate.TabIndex = 15;
            // 
            // cmbStaff
            // 
            cmbStaff.FormattingEnabled = true;
            cmbStaff.Location = new Point(110, 202);
            cmbStaff.Name = "cmbStaff";
            cmbStaff.Size = new Size(254, 28);
            cmbStaff.TabIndex = 14;
            // 
            // cmbBookCopy
            // 
            cmbBookCopy.FormattingEnabled = true;
            cmbBookCopy.Location = new Point(110, 152);
            cmbBookCopy.Name = "cmbBookCopy";
            cmbBookCopy.Size = new Size(254, 28);
            cmbBookCopy.TabIndex = 13;
            // 
            // cmbMember
            // 
            cmbMember.FormattingEnabled = true;
            cmbMember.Location = new Point(110, 107);
            cmbMember.Name = "cmbMember";
            cmbMember.Size = new Size(254, 28);
            cmbMember.TabIndex = 12;
            // 
            // txtLoanID
            // 
            txtLoanID.Location = new Point(110, 57);
            txtLoanID.Name = "txtLoanID";
            txtLoanID.ReadOnly = true;
            txtLoanID.Size = new Size(61, 27);
            txtLoanID.TabIndex = 6;
            // 
            // lblDueDate
            // 
            lblDueDate.AutoSize = true;
            lblDueDate.ForeColor = SystemColors.Control;
            lblDueDate.Location = new Point(10, 305);
            lblDueDate.Name = "lblDueDate";
            lblDueDate.Size = new Size(75, 20);
            lblDueDate.TabIndex = 5;
            lblDueDate.Text = "Due Date:";
            // 
            // lblLoanDate
            // 
            lblLoanDate.AutoSize = true;
            lblLoanDate.ForeColor = SystemColors.Control;
            lblLoanDate.Location = new Point(10, 255);
            lblLoanDate.Name = "lblLoanDate";
            lblLoanDate.Size = new Size(80, 20);
            lblLoanDate.TabIndex = 4;
            lblLoanDate.Text = "Loan Date:";
            // 
            // lblStaff
            // 
            lblStaff.AutoSize = true;
            lblStaff.ForeColor = SystemColors.Control;
            lblStaff.Location = new Point(10, 205);
            lblStaff.Name = "lblStaff";
            lblStaff.Size = new Size(43, 20);
            lblStaff.TabIndex = 3;
            lblStaff.Text = "Staff:";
            // 
            // lblBookCopy
            // 
            lblBookCopy.AutoSize = true;
            lblBookCopy.ForeColor = SystemColors.Control;
            lblBookCopy.Location = new Point(10, 155);
            lblBookCopy.Name = "lblBookCopy";
            lblBookCopy.Size = new Size(84, 20);
            lblBookCopy.TabIndex = 2;
            lblBookCopy.Text = "Book Copy:";
            // 
            // lblMember
            // 
            lblMember.AutoSize = true;
            lblMember.ForeColor = SystemColors.Control;
            lblMember.Location = new Point(10, 110);
            lblMember.Name = "lblMember";
            lblMember.Size = new Size(68, 20);
            lblMember.TabIndex = 1;
            lblMember.Text = "Member:";
            // 
            // lblLoanID
            // 
            lblLoanID.AutoSize = true;
            lblLoanID.ForeColor = SystemColors.Control;
            lblLoanID.Location = new Point(10, 60);
            lblLoanID.Name = "lblLoanID";
            lblLoanID.Size = new Size(63, 20);
            lblLoanID.TabIndex = 0;
            lblLoanID.Text = "Loan ID:";
            // 
            // pnlReturnDetails
            // 
            pnlReturnDetails.BackColor = Color.FromArgb(54, 8, 74);
            pnlReturnDetails.Controls.Add(dtpReturnDate);
            pnlReturnDetails.Controls.Add(btnClearReturn);
            pnlReturnDetails.Controls.Add(lblReturnDetails);
            pnlReturnDetails.Controls.Add(btnReturnBook);
            pnlReturnDetails.Controls.Add(txtReturnLoan);
            pnlReturnDetails.Controls.Add(lblReturnDate);
            pnlReturnDetails.Controls.Add(lblReturnLoan);
            pnlReturnDetails.Location = new Point(413, 61);
            pnlReturnDetails.Name = "pnlReturnDetails";
            pnlReturnDetails.Size = new Size(395, 421);
            pnlReturnDetails.TabIndex = 20;
            // 
            // dtpReturnDate
            // 
            dtpReturnDate.Format = DateTimePickerFormat.Short;
            dtpReturnDate.Location = new Point(121, 105);
            dtpReturnDate.Name = "dtpReturnDate";
            dtpReturnDate.Size = new Size(123, 27);
            dtpReturnDate.TabIndex = 20;
            // 
            // btnClearReturn
            // 
            btnClearReturn.BackColor = Color.FromArgb(179, 21, 84);
            btnClearReturn.FlatAppearance.BorderColor = Color.Black;
            btnClearReturn.FlatAppearance.BorderSize = 2;
            btnClearReturn.FlatStyle = FlatStyle.Flat;
            btnClearReturn.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnClearReturn.ForeColor = Color.White;
            btnClearReturn.Location = new Point(222, 367);
            btnClearReturn.Name = "btnClearReturn";
            btnClearReturn.Size = new Size(121, 29);
            btnClearReturn.TabIndex = 19;
            btnClearReturn.Text = "Clear";
            btnClearReturn.UseVisualStyleBackColor = false;
            // 
            // lblReturnDetails
            // 
            lblReturnDetails.AutoSize = true;
            lblReturnDetails.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblReturnDetails.ForeColor = SystemColors.Control;
            lblReturnDetails.Location = new Point(110, 12);
            lblReturnDetails.Name = "lblReturnDetails";
            lblReturnDetails.Size = new Size(137, 25);
            lblReturnDetails.TabIndex = 18;
            lblReturnDetails.Text = "Return Details";
            // 
            // btnReturnBook
            // 
            btnReturnBook.BackColor = Color.FromArgb(179, 21, 84);
            btnReturnBook.FlatAppearance.BorderColor = Color.Black;
            btnReturnBook.FlatAppearance.BorderSize = 2;
            btnReturnBook.FlatStyle = FlatStyle.Flat;
            btnReturnBook.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnReturnBook.ForeColor = Color.White;
            btnReturnBook.Location = new Point(50, 367);
            btnReturnBook.Name = "btnReturnBook";
            btnReturnBook.Size = new Size(121, 29);
            btnReturnBook.TabIndex = 17;
            btnReturnBook.Text = "Return Book";
            btnReturnBook.UseVisualStyleBackColor = false;
            // 
            // txtReturnLoan
            // 
            txtReturnLoan.Location = new Point(121, 57);
            txtReturnLoan.Name = "txtReturnLoan";
            txtReturnLoan.ReadOnly = true;
            txtReturnLoan.Size = new Size(243, 27);
            txtReturnLoan.TabIndex = 6;
            // 
            // lblReturnDate
            // 
            lblReturnDate.AutoSize = true;
            lblReturnDate.ForeColor = SystemColors.Control;
            lblReturnDate.Location = new Point(10, 110);
            lblReturnDate.Name = "lblReturnDate";
            lblReturnDate.Size = new Size(91, 20);
            lblReturnDate.TabIndex = 1;
            lblReturnDate.Text = "Return Date:";
            // 
            // lblReturnLoan
            // 
            lblReturnLoan.AutoSize = true;
            lblReturnLoan.ForeColor = SystemColors.Control;
            lblReturnLoan.Location = new Point(10, 60);
            lblReturnLoan.Name = "lblReturnLoan";
            lblReturnLoan.Size = new Size(105, 20);
            lblReturnLoan.TabIndex = 0;
            lblReturnLoan.Text = "Selected Loan:";
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(54, 8, 74);
            panel1.BorderStyle = BorderStyle.FixedSingle;
            panel1.Controls.Add(lblSearch);
            panel1.Controls.Add(txtSearch);
            panel1.Controls.Add(btnShowAll);
            panel1.Controls.Add(btnSearch);
            panel1.Location = new Point(12, 488);
            panel1.Name = "panel1";
            panel1.Size = new Size(796, 55);
            panel1.TabIndex = 20;
            // 
            // lblSearch
            // 
            lblSearch.AutoSize = true;
            lblSearch.ForeColor = SystemColors.Control;
            lblSearch.Location = new Point(9, 16);
            lblSearch.Name = "lblSearch";
            lblSearch.Size = new Size(56, 20);
            lblSearch.TabIndex = 4;
            lblSearch.Text = "Search:";
            // 
            // txtSearch
            // 
            txtSearch.Location = new Point(71, 13);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(415, 27);
            txtSearch.TabIndex = 3;
            // 
            // btnShowAll
            // 
            btnShowAll.BackColor = Color.FromArgb(179, 21, 84);
            btnShowAll.FlatAppearance.BorderColor = Color.Black;
            btnShowAll.FlatAppearance.BorderSize = 2;
            btnShowAll.FlatStyle = FlatStyle.Flat;
            btnShowAll.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnShowAll.ForeColor = Color.White;
            btnShowAll.Location = new Point(643, 12);
            btnShowAll.Name = "btnShowAll";
            btnShowAll.Size = new Size(121, 29);
            btnShowAll.TabIndex = 2;
            btnShowAll.Text = "Show All";
            btnShowAll.UseVisualStyleBackColor = false;
            // 
            // btnSearch
            // 
            btnSearch.BackColor = Color.FromArgb(179, 21, 84);
            btnSearch.FlatAppearance.BorderColor = Color.Black;
            btnSearch.FlatAppearance.BorderSize = 2;
            btnSearch.FlatStyle = FlatStyle.Flat;
            btnSearch.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnSearch.ForeColor = Color.White;
            btnSearch.Location = new Point(510, 12);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(121, 29);
            btnSearch.TabIndex = 1;
            btnSearch.Text = "Search";
            btnSearch.UseVisualStyleBackColor = false;
            // 
            // pnlLoans
            // 
            pnlLoans.BackColor = Color.FromArgb(54, 8, 74);
            pnlLoans.BorderStyle = BorderStyle.FixedSingle;
            pnlLoans.Controls.Add(dgvLoans);
            pnlLoans.Controls.Add(lblLoanRecords);
            pnlLoans.Location = new Point(12, 549);
            pnlLoans.Name = "pnlLoans";
            pnlLoans.Size = new Size(796, 301);
            pnlLoans.TabIndex = 21;
            // 
            // dgvLoans
            // 
            dgvLoans.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvLoans.Location = new Point(10, 41);
            dgvLoans.Name = "dgvLoans";
            dgvLoans.RowHeadersWidth = 51;
            dgvLoans.Size = new Size(774, 243);
            dgvLoans.TabIndex = 1;
            // 
            // lblLoanRecords
            // 
            lblLoanRecords.AutoSize = true;
            lblLoanRecords.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblLoanRecords.ForeColor = SystemColors.Control;
            lblLoanRecords.Location = new Point(10, 13);
            lblLoanRecords.Name = "lblLoanRecords";
            lblLoanRecords.Size = new Size(132, 25);
            lblLoanRecords.TabIndex = 0;
            lblLoanRecords.Text = "Loan Records";
            // 
            // LoanForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(820, 861);
            Controls.Add(pnlLoans);
            Controls.Add(panel1);
            Controls.Add(pnlReturnDetails);
            Controls.Add(pnlLoanDetails);
            Controls.Add(pnlHeader);
            Controls.Add(pictureBox1);
            Name = "LoanForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "LoanForm";
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            pnlLoanDetails.ResumeLayout(false);
            pnlLoanDetails.PerformLayout();
            pnlReturnDetails.ResumeLayout(false);
            pnlReturnDetails.PerformLayout();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            pnlLoans.ResumeLayout(false);
            pnlLoans.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvLoans).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private PictureBox pictureBox1;
        private Panel pnlHeader;
        private Label lblLoanForm;
        private Panel pnlLoanDetails;
        private Label lblDueDate;
        private Label lblLoanDate;
        private Label lblStaff;
        private Label lblBookCopy;
        private Label lblMember;
        private Label lblLoanID;
        private TextBox txtLoanID;
        private ComboBox cmbStaff;
        private ComboBox cmbBookCopy;
        private ComboBox cmbMember;
        private Button btnAddLoan;
        private DateTimePicker dtpDueDate;
        private DateTimePicker dtpLoanDate;
        private Button btnClearLoan;
        private Label lblLoanDetails;
        private Panel pnlReturnDetails;
        private Button btnClearReturn;
        private Label lblReturnDetails;
        private Button btnReturnBook;
        private TextBox txtReturnLoan;
        private Label lblReturnDate;
        private Label lblReturnLoan;
        private DateTimePicker dtpReturnDate;
        private Panel panel1;
        private Label lblSearch;
        private TextBox txtSearch;
        private Button btnShowAll;
        private Button btnSearch;
        private Panel pnlLoans;
        private DataGridView dgvLoans;
        private Label lblLoanRecords;
    }
}