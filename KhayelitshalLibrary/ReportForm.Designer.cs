namespace KhayelitshalLibrary
{
    partial class ReportForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ReportForm));
            pictureBox1 = new PictureBox();
            pnlHeader = new Panel();
            lblLibraryReports = new Label();
            pnlReportOptions = new Panel();
            lblOverdueCount = new Label();
            lblOverdue = new Label();
            lblLostCount = new Label();
            lblDamagedCount = new Label();
            lblOnLoanCount = new Label();
            lblAvailableCount = new Label();
            lblTotalCopiesCount = new Label();
            lblLostBook = new Label();
            lblDamagedBook = new Label();
            lblOnLoan = new Label();
            lblAvailableCopies = new Label();
            lblTotalCopies = new Label();
            btnClear = new Button();
            btnShowAll = new Button();
            btnGenerateReport = new Button();
            dtpFromDate = new DateTimePicker();
            dtpToDate = new DateTimePicker();
            lblToDate = new Label();
            lblFromDate = new Label();
            cmbReportType = new ComboBox();
            lblReportType = new Label();
            pnlReportResults = new Panel();
            dgvReportResults = new DataGridView();
            lblReportResults = new Label();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            pnlHeader.SuspendLayout();
            pnlReportOptions.SuspendLayout();
            pnlReportResults.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvReportResults).BeginInit();
            SuspendLayout();
            // 
            // pictureBox1
            // 
            pictureBox1.Dock = DockStyle.Fill;
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(0, 0);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(800, 762);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            // 
            // pnlHeader
            // 
            pnlHeader.BackColor = Color.FromArgb(113, 121, 126);
            pnlHeader.BorderStyle = BorderStyle.FixedSingle;
            pnlHeader.Controls.Add(lblLibraryReports);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(0, 0);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(800, 55);
            pnlHeader.TabIndex = 1;
            // 
            // lblLibraryReports
            // 
            lblLibraryReports.AutoSize = true;
            lblLibraryReports.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblLibraryReports.ForeColor = Color.White;
            lblLibraryReports.Location = new Point(253, 7);
            lblLibraryReports.Name = "lblLibraryReports";
            lblLibraryReports.Size = new Size(280, 41);
            lblLibraryReports.TabIndex = 0;
            lblLibraryReports.Text = "LIBRARY REPORTS";
            // 
            // pnlReportOptions
            // 
            pnlReportOptions.BackColor = Color.FromArgb(40, 40, 43);
            pnlReportOptions.BorderStyle = BorderStyle.FixedSingle;
            pnlReportOptions.Controls.Add(lblOverdueCount);
            pnlReportOptions.Controls.Add(lblOverdue);
            pnlReportOptions.Controls.Add(lblLostCount);
            pnlReportOptions.Controls.Add(lblDamagedCount);
            pnlReportOptions.Controls.Add(lblOnLoanCount);
            pnlReportOptions.Controls.Add(lblAvailableCount);
            pnlReportOptions.Controls.Add(lblTotalCopiesCount);
            pnlReportOptions.Controls.Add(lblLostBook);
            pnlReportOptions.Controls.Add(lblDamagedBook);
            pnlReportOptions.Controls.Add(lblOnLoan);
            pnlReportOptions.Controls.Add(lblAvailableCopies);
            pnlReportOptions.Controls.Add(lblTotalCopies);
            pnlReportOptions.Controls.Add(btnClear);
            pnlReportOptions.Controls.Add(btnShowAll);
            pnlReportOptions.Controls.Add(btnGenerateReport);
            pnlReportOptions.Controls.Add(dtpFromDate);
            pnlReportOptions.Controls.Add(dtpToDate);
            pnlReportOptions.Controls.Add(lblToDate);
            pnlReportOptions.Controls.Add(lblFromDate);
            pnlReportOptions.Controls.Add(cmbReportType);
            pnlReportOptions.Controls.Add(lblReportType);
            pnlReportOptions.Location = new Point(12, 61);
            pnlReportOptions.Name = "pnlReportOptions";
            pnlReportOptions.Size = new Size(776, 281);
            pnlReportOptions.TabIndex = 1;
            // 
            // lblOverdueCount
            // 
            lblOverdueCount.AutoSize = true;
            lblOverdueCount.ForeColor = Color.White;
            lblOverdueCount.Location = new Point(582, 198);
            lblOverdueCount.Name = "lblOverdueCount";
            lblOverdueCount.Size = new Size(0, 20);
            lblOverdueCount.TabIndex = 22;
            // 
            // lblOverdue
            // 
            lblOverdue.AutoSize = true;
            lblOverdue.ForeColor = Color.White;
            lblOverdue.Location = new Point(510, 198);
            lblOverdue.Name = "lblOverdue";
            lblOverdue.Size = new Size(72, 20);
            lblOverdue.TabIndex = 21;
            lblOverdue.Text = "Overdue: ";
            // 
            // lblLostCount
            // 
            lblLostCount.AutoSize = true;
            lblLostCount.ForeColor = Color.White;
            lblLostCount.Location = new Point(222, 247);
            lblLostCount.Name = "lblLostCount";
            lblLostCount.Size = new Size(0, 20);
            lblLostCount.TabIndex = 20;
            // 
            // lblDamagedCount
            // 
            lblDamagedCount.AutoSize = true;
            lblDamagedCount.ForeColor = Color.White;
            lblDamagedCount.Location = new Point(92, 247);
            lblDamagedCount.Name = "lblDamagedCount";
            lblDamagedCount.Size = new Size(0, 20);
            lblDamagedCount.TabIndex = 19;
            // 
            // lblOnLoanCount
            // 
            lblOnLoanCount.AutoSize = true;
            lblOnLoanCount.ForeColor = Color.White;
            lblOnLoanCount.Location = new Point(411, 198);
            lblOnLoanCount.Name = "lblOnLoanCount";
            lblOnLoanCount.Size = new Size(0, 20);
            lblOnLoanCount.TabIndex = 17;
            // 
            // lblAvailableCount
            // 
            lblAvailableCount.AutoSize = true;
            lblAvailableCount.ForeColor = Color.White;
            lblAvailableCount.Location = new Point(248, 198);
            lblAvailableCount.Name = "lblAvailableCount";
            lblAvailableCount.Size = new Size(0, 20);
            lblAvailableCount.TabIndex = 16;
            // 
            // lblTotalCopiesCount
            // 
            lblTotalCopiesCount.AutoSize = true;
            lblTotalCopiesCount.ForeColor = Color.White;
            lblTotalCopiesCount.Location = new Point(108, 198);
            lblTotalCopiesCount.Name = "lblTotalCopiesCount";
            lblTotalCopiesCount.Size = new Size(0, 20);
            lblTotalCopiesCount.TabIndex = 15;
            // 
            // lblLostBook
            // 
            lblLostBook.AutoSize = true;
            lblLostBook.ForeColor = Color.White;
            lblLostBook.Location = new Point(179, 247);
            lblLostBook.Name = "lblLostBook";
            lblLostBook.Size = new Size(43, 20);
            lblLostBook.TabIndex = 14;
            lblLostBook.Text = "Lost: ";
            // 
            // lblDamagedBook
            // 
            lblDamagedBook.AutoSize = true;
            lblDamagedBook.ForeColor = Color.White;
            lblDamagedBook.Location = new Point(10, 247);
            lblDamagedBook.Name = "lblDamagedBook";
            lblDamagedBook.Size = new Size(82, 20);
            lblDamagedBook.TabIndex = 13;
            lblDamagedBook.Text = "Damaged: ";
            // 
            // lblOnLoan
            // 
            lblOnLoan.AutoSize = true;
            lblOnLoan.ForeColor = Color.White;
            lblOnLoan.Location = new Point(340, 198);
            lblOnLoan.Name = "lblOnLoan";
            lblOnLoan.Size = new Size(71, 20);
            lblOnLoan.TabIndex = 11;
            lblOnLoan.Text = "On Loan: ";
            // 
            // lblAvailableCopies
            // 
            lblAvailableCopies.AutoSize = true;
            lblAvailableCopies.ForeColor = Color.White;
            lblAvailableCopies.Location = new Point(170, 198);
            lblAvailableCopies.Name = "lblAvailableCopies";
            lblAvailableCopies.Size = new Size(78, 20);
            lblAvailableCopies.TabIndex = 10;
            lblAvailableCopies.Text = "Available: ";
            // 
            // lblTotalCopies
            // 
            lblTotalCopies.AutoSize = true;
            lblTotalCopies.ForeColor = Color.White;
            lblTotalCopies.Location = new Point(10, 198);
            lblTotalCopies.Name = "lblTotalCopies";
            lblTotalCopies.Size = new Size(98, 20);
            lblTotalCopies.TabIndex = 9;
            lblTotalCopies.Text = "Total Copies: ";
            // 
            // btnClear
            // 
            btnClear.Location = new Point(340, 124);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(122, 29);
            btnClear.TabIndex = 8;
            btnClear.Text = "Clear";
            btnClear.UseVisualStyleBackColor = true;
            // 
            // btnShowAll
            // 
            btnShowAll.Location = new Point(190, 124);
            btnShowAll.Name = "btnShowAll";
            btnShowAll.Size = new Size(122, 29);
            btnShowAll.TabIndex = 7;
            btnShowAll.Text = "Show All";
            btnShowAll.UseVisualStyleBackColor = true;
            // 
            // btnGenerateReport
            // 
            btnGenerateReport.Location = new Point(10, 124);
            btnGenerateReport.Name = "btnGenerateReport";
            btnGenerateReport.Size = new Size(154, 29);
            btnGenerateReport.TabIndex = 6;
            btnGenerateReport.Text = "Generate Report";
            btnGenerateReport.UseVisualStyleBackColor = true;
            // 
            // dtpFromDate
            // 
            dtpFromDate.Location = new Point(129, 54);
            dtpFromDate.Name = "dtpFromDate";
            dtpFromDate.Size = new Size(250, 27);
            dtpFromDate.TabIndex = 5;
            // 
            // dtpToDate
            // 
            dtpToDate.Location = new Point(494, 55);
            dtpToDate.Name = "dtpToDate";
            dtpToDate.Size = new Size(250, 27);
            dtpToDate.TabIndex = 4;
            // 
            // lblToDate
            // 
            lblToDate.AutoSize = true;
            lblToDate.ForeColor = Color.White;
            lblToDate.Location = new Point(402, 60);
            lblToDate.Name = "lblToDate";
            lblToDate.Size = new Size(64, 20);
            lblToDate.TabIndex = 3;
            lblToDate.Text = "To Date:";
            // 
            // lblFromDate
            // 
            lblFromDate.AutoSize = true;
            lblFromDate.ForeColor = Color.White;
            lblFromDate.Location = new Point(10, 59);
            lblFromDate.Name = "lblFromDate";
            lblFromDate.Size = new Size(82, 20);
            lblFromDate.TabIndex = 2;
            lblFromDate.Text = "From Date:";
            // 
            // cmbReportType
            // 
            cmbReportType.FormattingEnabled = true;
            cmbReportType.Items.AddRange(new object[] { "All Loans", "Current Loans", "Overdue Loans", "Returned Books", "Available Books", "Lost", "Damaged Books", "Members", "Staff" });
            cmbReportType.Location = new Point(129, 11);
            cmbReportType.Name = "cmbReportType";
            cmbReportType.Size = new Size(292, 28);
            cmbReportType.TabIndex = 1;
            // 
            // lblReportType
            // 
            lblReportType.AutoSize = true;
            lblReportType.ForeColor = Color.White;
            lblReportType.Location = new Point(10, 14);
            lblReportType.Name = "lblReportType";
            lblReportType.Size = new Size(92, 20);
            lblReportType.TabIndex = 0;
            lblReportType.Text = "Report Type:";
            // 
            // pnlReportResults
            // 
            pnlReportResults.BackColor = Color.FromArgb(40, 40, 43);
            pnlReportResults.BorderStyle = BorderStyle.FixedSingle;
            pnlReportResults.Controls.Add(dgvReportResults);
            pnlReportResults.Controls.Add(lblReportResults);
            pnlReportResults.Location = new Point(12, 397);
            pnlReportResults.Name = "pnlReportResults";
            pnlReportResults.Size = new Size(776, 351);
            pnlReportResults.TabIndex = 1;
            // 
            // dgvReportResults
            // 
            dgvReportResults.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvReportResults.Location = new Point(12, 48);
            dgvReportResults.Name = "dgvReportResults";
            dgvReportResults.RowHeadersWidth = 51;
            dgvReportResults.Size = new Size(751, 294);
            dgvReportResults.TabIndex = 1;
            // 
            // lblReportResults
            // 
            lblReportResults.AutoSize = true;
            lblReportResults.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblReportResults.ForeColor = Color.White;
            lblReportResults.Location = new Point(11, 20);
            lblReportResults.Name = "lblReportResults";
            lblReportResults.Size = new Size(141, 25);
            lblReportResults.TabIndex = 0;
            lblReportResults.Text = "Report Results";
            // 
            // ReportForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 762);
            Controls.Add(pnlReportResults);
            Controls.Add(pnlReportOptions);
            Controls.Add(pnlHeader);
            Controls.Add(pictureBox1);
            Name = "ReportForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "ReportForm";
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            pnlReportOptions.ResumeLayout(false);
            pnlReportOptions.PerformLayout();
            pnlReportResults.ResumeLayout(false);
            pnlReportResults.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvReportResults).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private PictureBox pictureBox1;
        private Panel pnlHeader;
        private Label lblLibraryReports;
        private Panel pnlReportOptions;
        private ComboBox cmbReportType;
        private Label lblReportType;
        private DateTimePicker dtpFromDate;
        private DateTimePicker dtpToDate;
        private Label lblToDate;
        private Label lblFromDate;
        private Button btnClear;
        private Button btnShowAll;
        private Button btnGenerateReport;
        private Label lblOnLoan;
        private Label lblAvailableCopies;
        private Label lblTotalCopies;
        private Panel pnlReportResults;
        private DataGridView dgvReportResults;
        private Label lblReportResults;
        private Label lblLostCount;
        private Label lblDamagedCount;
        private Label lblOnLoanCount;
        private Label lblAvailableCount;
        private Label lblTotalCopiesCount;
        private Label lblLostBook;
        private Label lblDamagedBook;
        private Label lblOverdueCount;
        private Label lblOverdue;
    }
}