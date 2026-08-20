using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace KhayelitshalLibrary
{
    public partial class ReportForm : Form
    {
        // =========================================================
        // DATABASE CONNECTION
        // =========================================================

        private static readonly string connectionString =
            "Server=VICTUS;Database=KhayelitshaLibraryDB;" +
            "Integrated Security=True;TrustServerCertificate=True;";

        // =========================================================
        // CONSTRUCTOR
        // =========================================================

        public ReportForm()
        {
            InitializeComponent();

            // Button events
            btnGenerateReport.Click += btnGenerateReport_Click;
            btnShowAll.Click += btnShowAll_Click;
            btnClear.Click += btnClear_Click;

            // ComboBox event
            cmbReportType.SelectedIndexChanged += cmbReportType_SelectedIndexChanged;

            // DataGridView event
            dgvReportResults.CellClick += dgvReportResults_CellClick;

            // Form load
            Load += ReportForm_Load;
        }

        // =========================================================
        // FORM LOAD
        // =========================================================

        private void ReportForm_Load(object sender, EventArgs e)
        {
            try
            {
                // Set default dates
                dtpFromDate.Value = DateTime.Today.AddMonths(-1);
                dtpToDate.Value = DateTime.Today;

                // Select the first report type
                if (cmbReportType.Items.Count > 0)
                {
                    cmbReportType.SelectedIndex = 0;
                }

                // Configure the grid
                ConfigureDataGridView();

                // Load summary information
                LoadSummaryCounts();

                // Initially show all loans
                GenerateReport("All Loans");
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "An error occurred while loading the reports form.\n\n" +
                    ex.Message,
                    "Report Form Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        // =========================================================
        // DATAGRIDVIEW SETUP
        // =========================================================

        private void ConfigureDataGridView()
        {
            dgvReportResults.AutoGenerateColumns = true;
            dgvReportResults.AllowUserToAddRows = false;
            dgvReportResults.AllowUserToDeleteRows = false;
            dgvReportResults.ReadOnly = true;
            dgvReportResults.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvReportResults.MultiSelect = false;
            dgvReportResults.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            dgvReportResults.RowHeadersVisible = false;
        }

        // =========================================================
        // SUMMARY COUNTS
        // =========================================================

        private void LoadSummaryCounts()
        {
            try
            {
                using (SqlConnection connection =
                    new SqlConnection(connectionString))
                {
                    connection.Open();

                    // -------------------------------------------------
                    // Total copies
                    // -------------------------------------------------

                    string totalCopiesQuery =
                        "SELECT COUNT(*) FROM BookCopy;";

                    using (SqlCommand command =
                        new SqlCommand(totalCopiesQuery, connection))
                    {
                        int totalCopies =
                            Convert.ToInt32(command.ExecuteScalar());

                        lblTotalCopiesCount.Text =
                            totalCopies.ToString();
                    }

                    // -------------------------------------------------
                    // Available copies
                    // -------------------------------------------------

                    string availableQuery =
                        "SELECT COUNT(*) " +
                        "FROM BookCopy " +
                        "WHERE Status = 'Available';";

                    using (SqlCommand command =
                        new SqlCommand(availableQuery, connection))
                    {
                        int available =
                            Convert.ToInt32(command.ExecuteScalar());

                        lblAvailableCount.Text =
                            available.ToString();
                    }

                    // -------------------------------------------------
                    // Books currently on loan
                    // -------------------------------------------------

                    string onLoanQuery =
                        "SELECT COUNT(*) " +
                        "FROM BookCopy " +
                        "WHERE Status = 'On Loan';";

                    using (SqlCommand command =
                        new SqlCommand(onLoanQuery, connection))
                    {
                        int onLoan =
                            Convert.ToInt32(command.ExecuteScalar());

                        lblOnLoanCount.Text =
                            onLoan.ToString();
                    }

                    // -------------------------------------------------
                    // Overdue loans
                    // -------------------------------------------------

                    string overdueQuery =
                        "SELECT COUNT(*) " +
                        "FROM Loan " +
                        "WHERE ReturnDate IS NULL " +
                        "AND DueDate < CAST(GETDATE() AS DATE);";

                    using (SqlCommand command =
                        new SqlCommand(overdueQuery, connection))
                    {
                        int overdue =
                            Convert.ToInt32(command.ExecuteScalar());

                        lblOverdueCount.Text =
                            overdue.ToString();
                    }

                    // -------------------------------------------------
                    // Damaged copies
                    // -------------------------------------------------

                    string damagedQuery =
                        "SELECT COUNT(*) " +
                        "FROM BookCopy " +
                        "WHERE Status = 'Damaged';";

                    using (SqlCommand command =
                        new SqlCommand(damagedQuery, connection))
                    {
                        int damaged =
                            Convert.ToInt32(command.ExecuteScalar());

                        lblDamagedCount.Text =
                            damaged.ToString();
                    }

                    // -------------------------------------------------
                    // Lost copies
                    // -------------------------------------------------

                    string lostQuery =
                        "SELECT COUNT(*) " +
                        "FROM BookCopy " +
                        "WHERE Status = 'Lost';";

                    using (SqlCommand command =
                        new SqlCommand(lostQuery, connection))
                    {
                        int lost =
                            Convert.ToInt32(command.ExecuteScalar());

                        lblLostCount.Text =
                            lost.ToString();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Could not load the library summary.\n\n" +
                    ex.Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        // =========================================================
        // REPORT TYPE CHANGED
        // =========================================================

        private void cmbReportType_SelectedIndexChanged(
            object sender,
            EventArgs e)
        {
            // We don't automatically generate the report here.
            // The user can select the report type and then
            // press Generate Report.
        }

        // =========================================================
        // GENERATE REPORT BUTTON
        // =========================================================

        private void btnGenerateReport_Click(
            object sender,
            EventArgs e)
        {
            if (cmbReportType.SelectedItem == null)
            {
                MessageBox.Show(
                    "Please select a report type.",
                    "Report",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                return;
            }

            if (dtpFromDate.Value.Date > dtpToDate.Value.Date)
            {
                MessageBox.Show(
                    "The From Date cannot be later than the To Date.",
                    "Invalid Dates",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                return;
            }

            string reportType =
                cmbReportType.SelectedItem.ToString();

            GenerateReport(reportType);
        }

        // =========================================================
        // SHOW ALL BUTTON
        // =========================================================

        private void btnShowAll_Click(
            object sender,
            EventArgs e)
        {
            try
            {
                cmbReportType.SelectedItem = "All Loans";

                dtpFromDate.Value =
                    DateTime.Today.AddYears(-1);

                dtpToDate.Value =
                    DateTime.Today;

                GenerateReport("All Loans");
                LoadSummaryCounts();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Could not show all records.\n\n" +
                    ex.Message,
                    "Report Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        // =========================================================
        // CLEAR BUTTON
        // =========================================================

        private void btnClear_Click(
            object sender,
            EventArgs e)
        {
            dgvReportResults.DataSource = null;
            dgvReportResults.Rows.Clear();

            txtClearCounts();

            cmbReportType.SelectedIndex = -1;

            dtpFromDate.Value =
                DateTime.Today.AddMonths(-1);

            dtpToDate.Value =
                DateTime.Today;
        }

        // =========================================================
        // CLEAR SUMMARY COUNTS
        // =========================================================

        private void txtClearCounts()
        {
            lblTotalCopiesCount.Text = "0";
            lblAvailableCount.Text = "0";
            lblOnLoanCount.Text = "0";
            lblOverdueCount.Text = "0";
            lblDamagedCount.Text = "0";
            lblLostCount.Text = "0";
        }

        // =========================================================
        // GENERATE REPORT
        // =========================================================

        private void GenerateReport(string reportType)
        {
            try
            {
                DataTable dataTable = new DataTable();

                using (SqlConnection connection =
                    new SqlConnection(connectionString))
                {
                    connection.Open();

                    string query = "";

                    // =================================================
                    // ALL LOANS
                    // =================================================

                    if (reportType == "All Loans")
                    {
                        query =
                            "SELECT " +
                            "l.LoanID AS [Loan ID], " +
                            "m.FirstName + ' ' + m.LastName AS [Member], " +
                            "bt.Title AS [Book], " +
                            "bc.CopyNumber AS [Copy Number], " +
                            "s.FirstName + ' ' + s.LastName AS [Staff], " +
                            "l.LoanDate AS [Loan Date], " +
                            "l.DueDate AS [Due Date], " +
                            "l.ReturnDate AS [Return Date], " +
                            "CASE " +
                            "WHEN l.ReturnDate IS NOT NULL THEN 'Returned' " +
                            "WHEN l.DueDate < CAST(GETDATE() AS DATE) THEN 'Overdue' " +
                            "ELSE 'On Loan' " +
                            "END AS [Status] " +
                            "FROM Loan l " +
                            "INNER JOIN Member m " +
                            "ON l.MemberID = m.MemberID " +
                            "INNER JOIN BookCopy bc " +
                            "ON l.BookCopyID = bc.BookCopyID " +
                            "INNER JOIN BookTitle bt " +
                            "ON bc.BookTitleID = bt.BookTitleID " +
                            "INNER JOIN Staff s " +
                            "ON l.StaffID = s.StaffID " +
                            "WHERE l.LoanDate BETWEEN @FromDate AND @ToDate " +
                            "ORDER BY l.LoanID;";
                    }

                    // =================================================
                    // CURRENT LOANS
                    // =================================================

                    else if (reportType == "Current Loans")
                    {
                        query =
                            "SELECT " +
                            "l.LoanID AS [Loan ID], " +
                            "m.FirstName + ' ' + m.LastName AS [Member], " +
                            "bt.Title AS [Book], " +
                            "bc.CopyNumber AS [Copy Number], " +
                            "s.FirstName + ' ' + s.LastName AS [Staff], " +
                            "l.LoanDate AS [Loan Date], " +
                            "l.DueDate AS [Due Date], " +
                            "CASE " +
                            "WHEN l.DueDate < CAST(GETDATE() AS DATE) " +
                            "THEN 'Overdue' " +
                            "ELSE 'On Loan' " +
                            "END AS [Status] " +
                            "FROM Loan l " +
                            "INNER JOIN Member m " +
                            "ON l.MemberID = m.MemberID " +
                            "INNER JOIN BookCopy bc " +
                            "ON l.BookCopyID = bc.BookCopyID " +
                            "INNER JOIN BookTitle bt " +
                            "ON bc.BookTitleID = bt.BookTitleID " +
                            "INNER JOIN Staff s " +
                            "ON l.StaffID = s.StaffID " +
                            "WHERE l.ReturnDate IS NULL " +
                            "AND l.LoanDate BETWEEN @FromDate AND @ToDate " +
                            "ORDER BY l.DueDate;";
                    }

                    // =================================================
                    // OVERDUE LOANS
                    // =================================================

                    else if (reportType == "Overdue Loans")
                    {
                        query =
                            "SELECT " +
                            "l.LoanID AS [Loan ID], " +
                            "m.FirstName + ' ' + m.LastName AS [Member], " +
                            "bt.Title AS [Book], " +
                            "bc.CopyNumber AS [Copy Number], " +
                            "s.FirstName + ' ' + s.LastName AS [Staff], " +
                            "l.LoanDate AS [Loan Date], " +
                            "l.DueDate AS [Due Date], " +
                            "'Overdue' AS [Status] " +
                            "FROM Loan l " +
                            "INNER JOIN Member m " +
                            "ON l.MemberID = m.MemberID " +
                            "INNER JOIN BookCopy bc " +
                            "ON l.BookCopyID = bc.BookCopyID " +
                            "INNER JOIN BookTitle bt " +
                            "ON bc.BookTitleID = bt.BookTitleID " +
                            "INNER JOIN Staff s " +
                            "ON l.StaffID = s.StaffID " +
                            "WHERE l.ReturnDate IS NULL " +
                            "AND l.DueDate < CAST(GETDATE() AS DATE) " +
                            "AND l.LoanDate BETWEEN @FromDate AND @ToDate " +
                            "ORDER BY l.DueDate;";
                    }

                    // =================================================
                    // RETURNED BOOKS
                    // =================================================

                    else if (reportType == "Returned Books")
                    {
                        query =
                            "SELECT " +
                            "l.LoanID AS [Loan ID], " +
                            "m.FirstName + ' ' + m.LastName AS [Member], " +
                            "bt.Title AS [Book], " +
                            "bc.CopyNumber AS [Copy Number], " +
                            "s.FirstName + ' ' + s.LastName AS [Staff], " +
                            "l.LoanDate AS [Loan Date], " +
                            "l.DueDate AS [Due Date], " +
                            "l.ReturnDate AS [Return Date], " +
                            "'Returned' AS [Status] " +
                            "FROM Loan l " +
                            "INNER JOIN Member m " +
                            "ON l.MemberID = m.MemberID " +
                            "INNER JOIN BookCopy bc " +
                            "ON l.BookCopyID = bc.BookCopyID " +
                            "INNER JOIN BookTitle bt " +
                            "ON bc.BookTitleID = bt.BookTitleID " +
                            "INNER JOIN Staff s " +
                            "ON l.StaffID = s.StaffID " +
                            "WHERE l.ReturnDate IS NOT NULL " +
                            "AND l.ReturnDate BETWEEN @FromDate AND @ToDate " +
                            "ORDER BY l.ReturnDate DESC;";
                    }

                    // =================================================
                    // AVAILABLE BOOKS
                    // =================================================

                    else if (reportType == "Available Books")
                    {
                        query =
                            "SELECT " +
                            "bc.BookCopyID AS [Copy ID], " +
                            "bt.Title AS [Book], " +
                            "bt.Author AS [Author], " +
                            "bt.ISBN AS [ISBN], " +
                            "bt.Genre AS [Genre], " +
                            "bt.PublicationYear AS [Publication Year], " +
                            "bc.CopyNumber AS [Copy Number], " +
                            "bc.Status AS [Status] " +
                            "FROM BookCopy bc " +
                            "INNER JOIN BookTitle bt " +
                            "ON bc.BookTitleID = bt.BookTitleID " +
                            "WHERE bc.Status = 'Available' " +
                            "ORDER BY bt.Title;";
                    }

                    // =================================================
                    // LOST BOOKS
                    // =================================================

                    else if (reportType == "Lost")
                    {
                        query =
                            "SELECT " +
                            "bc.BookCopyID AS [Copy ID], " +
                            "bt.Title AS [Book], " +
                            "bt.Author AS [Author], " +
                            "bt.ISBN AS [ISBN], " +
                            "bt.Genre AS [Genre], " +
                            "bc.CopyNumber AS [Copy Number], " +
                            "'Lost' AS [Status] " +
                            "FROM BookCopy bc " +
                            "INNER JOIN BookTitle bt " +
                            "ON bc.BookTitleID = bt.BookTitleID " +
                            "WHERE bc.Status = 'Lost' " +
                            "ORDER BY bt.Title;";
                    }

                    // =================================================
                    // DAMAGED BOOKS
                    // =================================================

                    else if (reportType == "Damaged Books")
                    {
                        query =
                            "SELECT " +
                            "bc.BookCopyID AS [Copy ID], " +
                            "bt.Title AS [Book], " +
                            "bt.Author AS [Author], " +
                            "bt.ISBN AS [ISBN], " +
                            "bt.Genre AS [Genre], " +
                            "bc.CopyNumber AS [Copy Number], " +
                            "'Damaged' AS [Status] " +
                            "FROM BookCopy bc " +
                            "INNER JOIN BookTitle bt " +
                            "ON bc.BookTitleID = bt.BookTitleID " +
                            "WHERE bc.Status = 'Damaged' " +
                            "ORDER BY bt.Title;";
                    }

                    // =================================================
                    // MEMBERS
                    // =================================================

                    else if (reportType == "Members")
                    {
                        query =
                            "SELECT " +
                            "MemberID AS [Member ID], " +
                            "FirstName AS [First Name], " +
                            "LastName AS [Last Name], " +
                            "Phone AS [Phone], " +
                            "Email AS [Email], " +
                            "Address AS [Address] " +
                            "FROM Member " +
                            "ORDER BY LastName, FirstName;";
                    }

                    // =================================================
                    // STAFF
                    // =================================================

                    else if (reportType == "Staff")
                    {
                        query =
                            "SELECT " +
                            "StaffID AS [Staff ID], " +
                            "FirstName AS [First Name], " +
                            "LastName AS [Last Name], " +
                            "Role AS [Role], " +
                            "Phone AS [Phone] " +
                            "FROM Staff " +
                            "ORDER BY LastName, FirstName;";
                    }

                    // =================================================
                    // EXECUTE QUERY
                    // =================================================

                    using (SqlCommand command =
                        new SqlCommand(query, connection))
                    {
                        // Only loan-related reports require dates.
                        if (reportType == "All Loans" ||
                            reportType == "Current Loans" ||
                            reportType == "Overdue Loans" ||
                            reportType == "Returned Books")
                        {
                            command.Parameters.AddWithValue(
                                "@FromDate",
                                dtpFromDate.Value.Date
                            );

                            command.Parameters.AddWithValue(
                                "@ToDate",
                                dtpToDate.Value.Date
                            );
                        }

                        using (SqlDataAdapter adapter =
                            new SqlDataAdapter(command))
                        {
                            adapter.Fill(dataTable);
                        }
                    }
                }

                dgvReportResults.DataSource = dataTable;

                // Format the grid
                FormatReportGrid();

                if (dataTable.Rows.Count == 0)
                {
                    MessageBox.Show(
                        "No records were found for the selected report.",
                        "Report",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    );
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Could not generate the report.\n\n" +
                    ex.Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        // =========================================================
        // FORMAT REPORT GRID
        // =========================================================

        private void FormatReportGrid()
        {
            if (dgvReportResults.Columns.Count == 0)
                return;

            dgvReportResults.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            dgvReportResults.AutoResizeRows(
                DataGridViewAutoSizeRowsMode.AllCells
            );

            // Make dates display nicely
            if (dgvReportResults.Columns.Contains("Loan Date"))
            {
                dgvReportResults.Columns["Loan Date"]
                    .DefaultCellStyle.Format = "dd/MM/yyyy";
            }

            if (dgvReportResults.Columns.Contains("Due Date"))
            {
                dgvReportResults.Columns["Due Date"]
                    .DefaultCellStyle.Format = "dd/MM/yyyy";
            }

            if (dgvReportResults.Columns.Contains("Return Date"))
            {
                dgvReportResults.Columns["Return Date"]
                    .DefaultCellStyle.Format = "dd/MM/yyyy";
            }

            // Make ID columns slightly narrower
            if (dgvReportResults.Columns.Contains("Loan ID"))
            {
                dgvReportResults.Columns["Loan ID"]
                    .FillWeight = 50;
            }

            if (dgvReportResults.Columns.Contains("Copy ID"))
            {
                dgvReportResults.Columns["Copy ID"]
                    .FillWeight = 50;
            }

            if (dgvReportResults.Columns.Contains("Member ID"))
            {
                dgvReportResults.Columns["Member ID"]
                    .FillWeight = 60;
            }

            if (dgvReportResults.Columns.Contains("Staff ID"))
            {
                dgvReportResults.Columns["Staff ID"]
                    .FillWeight = 60;
            }
        }

        // =========================================================
        // GRID CELL CLICK
        // =========================================================

        private void dgvReportResults_CellClick(
            object sender,
            DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            // Reports are read-only.
            // This event is intentionally left available
            // for future functionality.
        }
    }
}