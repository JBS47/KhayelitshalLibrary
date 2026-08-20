using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace KhayelitshalLibrary
{
    public partial class LoanForm : Form
    {
        // =========================================================
        // DATABASE CONNECTION
        // =========================================================

        private static readonly string connectionString =
            "Server=VICTUS;Database=KhayelitshaLibraryDB;" +
            "Integrated Security=True;TrustServerCertificate=True;";


        // =========================================================
        // FORM CONSTRUCTOR
        // =========================================================

        public LoanForm()
        {
            InitializeComponent();

            // Button events
            btnAddLoan.Click += btnAddLoan_Click;
            btnClearLoan.Click += btnClearLoan_Click;

            btnReturnBook.Click += btnReturnBook_Click;
            btnClearReturn.Click += btnClearReturn_Click;

            btnSearch.Click += btnSearch_Click;
            btnShowAll.Click += btnShowAll_Click;

            // Grid event
            dgvLoans.CellClick += dgvLoans_CellClick;

            // Load data when form opens
            Load += LoanForm_Load;
        }


        // =========================================================
        // FORM LOAD
        // =========================================================

        private void LoanForm_Load(object? sender, EventArgs e)
        {
            try
            {
                LoadMembers();
                LoadBookCopies();
                LoadStaff();
                LoadLoans();

                dtpLoanDate.Value = DateTime.Today;
                dtpDueDate.Value = DateTime.Today.AddDays(14);
                dtpReturnDate.Value = DateTime.Today;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "An error occurred while loading the form:\n\n" + ex.Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }


        // =========================================================
        // LOAD MEMBERS
        // =========================================================

        private void LoadMembers()
        {
            using SqlConnection connection = new SqlConnection(connectionString);

            string query = @"
                SELECT
                    MemberID,
                    FirstName + ' ' + LastName AS MemberName
                FROM Member
                ORDER BY LastName, FirstName;
            ";

            using SqlDataAdapter adapter = new SqlDataAdapter(query, connection);

            DataTable table = new DataTable();
            adapter.Fill(table);

            cmbMember.DataSource = table;
            cmbMember.DisplayMember = "MemberName";
            cmbMember.ValueMember = "MemberID";

            cmbMember.SelectedIndex = -1;
        }


        // =========================================================
        // LOAD BOOK COPIES
        // =========================================================

        private void LoadBookCopies()
        {
            using SqlConnection connection = new SqlConnection(connectionString);

            string query = @"
                SELECT
                    bc.BookCopyID,
                    bt.Title + ' - Copy ' + CAST(bc.CopyNumber AS VARCHAR(10))
                    AS BookCopyName
                FROM BookCopy bc
                INNER JOIN BookTitle bt
                    ON bc.BookTitleID = bt.BookTitleID
                WHERE bc.Status = 'Available'
                ORDER BY bt.Title, bc.CopyNumber;
            ";

            using SqlDataAdapter adapter = new SqlDataAdapter(query, connection);

            DataTable table = new DataTable();
            adapter.Fill(table);

            cmbBookCopy.DataSource = table;
            cmbBookCopy.DisplayMember = "BookCopyName";
            cmbBookCopy.ValueMember = "BookCopyID";

            cmbBookCopy.SelectedIndex = -1;
        }


        // =========================================================
        // LOAD STAFF
        // =========================================================

        private void LoadStaff()
        {
            using SqlConnection connection = new SqlConnection(connectionString);

            string query = @"
                SELECT
                    StaffID,
                    FirstName + ' ' + LastName AS StaffName
                FROM Staff
                ORDER BY LastName, FirstName;
            ";

            using SqlDataAdapter adapter = new SqlDataAdapter(query, connection);

            DataTable table = new DataTable();
            adapter.Fill(table);

            cmbStaff.DataSource = table;
            cmbStaff.DisplayMember = "StaffName";
            cmbStaff.ValueMember = "StaffID";

            cmbStaff.SelectedIndex = -1;
        }


        // =========================================================
        // LOAD LOANS
        // =========================================================

        private void LoadLoans()
        {
            using SqlConnection connection = new SqlConnection(connectionString);

            string query = @"
                SELECT
                    l.LoanID,

                    l.MemberID,
                    m.FirstName + ' ' + m.LastName AS Member,

                    l.BookCopyID,
                    bt.Title + ' - Copy ' +
                        CAST(bc.CopyNumber AS VARCHAR(10)) AS BookCopy,

                    l.StaffID,
                    s.FirstName + ' ' + s.LastName AS Staff,

                    l.LoanDate,
                    l.DueDate,
                    l.ReturnDate,

                    CASE
                        WHEN l.ReturnDate IS NOT NULL
                            THEN 'Returned'

                        WHEN l.DueDate < CAST(GETDATE() AS DATE)
                            THEN 'Overdue'

                        ELSE 'On Loan'
                    END AS Status

                FROM Loan l

                INNER JOIN Member m
                    ON l.MemberID = m.MemberID

                INNER JOIN BookCopy bc
                    ON l.BookCopyID = bc.BookCopyID

                INNER JOIN BookTitle bt
                    ON bc.BookTitleID = bt.BookTitleID

                INNER JOIN Staff s
                    ON l.StaffID = s.StaffID

                ORDER BY l.LoanID DESC;
            ";

            using SqlDataAdapter adapter = new SqlDataAdapter(query, connection);

            DataTable table = new DataTable();
            adapter.Fill(table);

            dgvLoans.DataSource = table;

            ConfigureLoanGrid();
        }


        // =========================================================
        // CONFIGURE DATA GRID
        // =========================================================

        private void ConfigureLoanGrid()
        {
            if (dgvLoans.Columns.Count == 0)
                return;

            dgvLoans.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            dgvLoans.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            dgvLoans.MultiSelect = false;

            dgvLoans.ReadOnly = true;

            dgvLoans.AllowUserToAddRows = false;

            // Hide database IDs that are only needed internally
            if (dgvLoans.Columns.Contains("MemberID"))
                dgvLoans.Columns["MemberID"].Visible = false;

            if (dgvLoans.Columns.Contains("BookCopyID"))
                dgvLoans.Columns["BookCopyID"].Visible = false;

            if (dgvLoans.Columns.Contains("StaffID"))
                dgvLoans.Columns["StaffID"].Visible = false;

            // Friendly column names
            if (dgvLoans.Columns.Contains("LoanID"))
                dgvLoans.Columns["LoanID"].HeaderText = "Loan ID";

            if (dgvLoans.Columns.Contains("Member"))
                dgvLoans.Columns["Member"].HeaderText = "Member";

            if (dgvLoans.Columns.Contains("BookCopy"))
                dgvLoans.Columns["BookCopy"].HeaderText = "Book Copy";

            if (dgvLoans.Columns.Contains("Staff"))
                dgvLoans.Columns["Staff"].HeaderText = "Staff";

            if (dgvLoans.Columns.Contains("LoanDate"))
                dgvLoans.Columns["LoanDate"].HeaderText = "Loan Date";

            if (dgvLoans.Columns.Contains("DueDate"))
                dgvLoans.Columns["DueDate"].HeaderText = "Due Date";

            if (dgvLoans.Columns.Contains("ReturnDate"))
                dgvLoans.Columns["ReturnDate"].HeaderText = "Return Date";

            if (dgvLoans.Columns.Contains("Status"))
                dgvLoans.Columns["Status"].HeaderText = "Status";
        }


        // =========================================================
        // ADD LOAN
        // =========================================================

        private void btnAddLoan_Click(object? sender, EventArgs e)
        {
            if (cmbMember.SelectedIndex == -1)
            {
                MessageBox.Show(
                    "Please select a member.",
                    "Add Loan",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                return;
            }

            if (cmbBookCopy.SelectedIndex == -1)
            {
                MessageBox.Show(
                    "Please select a book copy.",
                    "Add Loan",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                return;
            }

            if (cmbStaff.SelectedIndex == -1)
            {
                MessageBox.Show(
                    "Please select a staff member.",
                    "Add Loan",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                return;
            }

            if (dtpDueDate.Value.Date < dtpLoanDate.Value.Date)
            {
                MessageBox.Show(
                    "The due date cannot be before the loan date.",
                    "Invalid Dates",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                return;
            }

            int memberID = Convert.ToInt32(cmbMember.SelectedValue);
            int bookCopyID = Convert.ToInt32(cmbBookCopy.SelectedValue);
            int staffID = Convert.ToInt32(cmbStaff.SelectedValue);

            using SqlConnection connection =
                new SqlConnection(connectionString);

            connection.Open();

            SqlTransaction transaction = connection.BeginTransaction();

            try
            {
                // -------------------------------------------------
                // Insert loan
                // -------------------------------------------------

                string loanQuery = @"
                    INSERT INTO Loan
                    (
                        MemberID,
                        BookCopyID,
                        StaffID,
                        LoanDate,
                        DueDate,
                        ReturnDate
                    )
                    VALUES
                    (
                        @MemberID,
                        @BookCopyID,
                        @StaffID,
                        @LoanDate,
                        @DueDate,
                        NULL
                    );

                    SELECT CAST(SCOPE_IDENTITY() AS INT);
                ";

                int newLoanID;

                using (SqlCommand command =
                    new SqlCommand(loanQuery, connection, transaction))
                {
                    command.Parameters.AddWithValue("@MemberID", memberID);
                    command.Parameters.AddWithValue("@BookCopyID", bookCopyID);
                    command.Parameters.AddWithValue("@StaffID", staffID);
                    command.Parameters.AddWithValue(
                        "@LoanDate",
                        dtpLoanDate.Value.Date
                    );
                    command.Parameters.AddWithValue(
                        "@DueDate",
                        dtpDueDate.Value.Date
                    );

                    newLoanID = Convert.ToInt32(command.ExecuteScalar());
                }


                // -------------------------------------------------
                // Change book copy status
                // -------------------------------------------------

                string copyQuery = @"
                    UPDATE BookCopy
                    SET Status = 'On Loan'
                    WHERE BookCopyID = @BookCopyID;
                ";

                using (SqlCommand command =
                    new SqlCommand(copyQuery, connection, transaction))
                {
                    command.Parameters.AddWithValue(
                        "@BookCopyID",
                        bookCopyID
                    );

                    command.ExecuteNonQuery();
                }


                transaction.Commit();

                txtLoanID.Text = newLoanID.ToString();

                MessageBox.Show(
                    "Loan added successfully.",
                    "Loan Management",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );

                ClearLoanFields();

                LoadBookCopies();
                LoadLoans();
            }
            catch (Exception ex)
            {
                try
                {
                    transaction.Rollback();
                }
                catch
                {
                    // Ignore rollback errors
                }

                MessageBox.Show(
                    "The loan could not be added.\n\n" + ex.Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }


        // =========================================================
        // RETURN BOOK
        // =========================================================

        private void btnReturnBook_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtReturnLoan.Text))
            {
                MessageBox.Show(
                    "Please select a loan from the loan records first.",
                    "Return Book",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                return;
            }

            if (!int.TryParse(txtReturnLoan.Text, out int loanID))
            {
                MessageBox.Show(
                    "Invalid loan selected.",
                    "Return Book",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                return;
            }

            DateTime returnDate = dtpReturnDate.Value.Date;

            using SqlConnection connection =
                new SqlConnection(connectionString);

            connection.Open();

            SqlTransaction transaction = connection.BeginTransaction();

            try
            {
                // -------------------------------------------------
                // Get the BookCopyID belonging to the loan
                // -------------------------------------------------

                string getLoanQuery = @"
                    SELECT BookCopyID, ReturnDate
                    FROM Loan
                    WHERE LoanID = @LoanID;
                ";

                int bookCopyID;
                object? existingReturnDate;

                using (SqlCommand command =
                    new SqlCommand(
                        getLoanQuery,
                        connection,
                        transaction))
                {
                    command.Parameters.AddWithValue("@LoanID", loanID);

                    using SqlDataReader reader =
                        command.ExecuteReader();

                    if (!reader.Read())
                    {
                        reader.Close();

                        transaction.Rollback();

                        MessageBox.Show(
                            "The selected loan could not be found.",
                            "Return Book",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning
                        );

                        return;
                    }

                    bookCopyID = reader.GetInt32(0);

                    existingReturnDate =
                        reader.IsDBNull(1)
                            ? null
                            : reader.GetDateTime(1);

                    reader.Close();
                }


                // -------------------------------------------------
                // Check if already returned
                // -------------------------------------------------

                if (existingReturnDate != null)
                {
                    transaction.Rollback();

                    MessageBox.Show(
                        "This book has already been returned.",
                        "Return Book",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    );

                    return;
                }


                // -------------------------------------------------
                // Update Loan
                // -------------------------------------------------

                string returnQuery = @"
                    UPDATE Loan
                    SET ReturnDate = @ReturnDate
                    WHERE LoanID = @LoanID;
                ";

                using (SqlCommand command =
                    new SqlCommand(
                        returnQuery,
                        connection,
                        transaction))
                {
                    command.Parameters.AddWithValue(
                        "@ReturnDate",
                        returnDate
                    );

                    command.Parameters.AddWithValue(
                        "@LoanID",
                        loanID
                    );

                    command.ExecuteNonQuery();
                }


                // -------------------------------------------------
                // Make BookCopy available again
                // -------------------------------------------------

                string copyQuery = @"
                    UPDATE BookCopy
                    SET Status = 'Available'
                    WHERE BookCopyID = @BookCopyID;
                ";

                using (SqlCommand command =
                    new SqlCommand(
                        copyQuery,
                        connection,
                        transaction))
                {
                    command.Parameters.AddWithValue(
                        "@BookCopyID",
                        bookCopyID
                    );

                    command.ExecuteNonQuery();
                }


                transaction.Commit();

                MessageBox.Show(
                    "Book returned successfully.",
                    "Return Book",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );

                ClearReturnFields();

                LoadBookCopies();
                LoadLoans();
            }
            catch (Exception ex)
            {
                try
                {
                    transaction.Rollback();
                }
                catch
                {
                    // Ignore rollback errors
                }

                MessageBox.Show(
                    "The book could not be returned.\n\n" + ex.Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }


        // =========================================================
        // LOAN GRID CLICK
        // =========================================================

        private void dgvLoans_CellClick(
            object? sender,
            DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            DataGridViewRow row =
                dgvLoans.Rows[e.RowIndex];

            // Loan ID
            if (row.Cells["LoanID"].Value != null)
            {
                txtLoanID.Text =
                    row.Cells["LoanID"].Value.ToString();

                txtReturnLoan.Text =
                    row.Cells["LoanID"].Value.ToString();
            }

            // Loan date
            if (row.Cells["LoanDate"].Value != null &&
                DateTime.TryParse(
                    row.Cells["LoanDate"].Value.ToString(),
                    out DateTime loanDate))
            {
                dtpLoanDate.Value = loanDate;
            }

            // Due date
            if (row.Cells["DueDate"].Value != null &&
                DateTime.TryParse(
                    row.Cells["DueDate"].Value.ToString(),
                    out DateTime dueDate))
            {
                dtpDueDate.Value = dueDate;
            }

            // Return date
            if (row.Cells["ReturnDate"].Value != null &&
                row.Cells["ReturnDate"].Value != DBNull.Value &&
                DateTime.TryParse(
                    row.Cells["ReturnDate"].Value.ToString(),
                    out DateTime returnDate))
            {
                dtpReturnDate.Value = returnDate;
            }
            else
            {
                dtpReturnDate.Value = DateTime.Today;
            }
        }


        // =========================================================
        // SEARCH
        // =========================================================

        private void btnSearch_Click(object? sender, EventArgs e)
        {
            string searchText = txtSearch.Text.Trim();

            if (string.IsNullOrWhiteSpace(searchText))
            {
                MessageBox.Show(
                    "Please enter something to search for.",
                    "Search",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                return;
            }

            SearchLoans(searchText);
        }


        private void SearchLoans(string searchText)
        {
            using SqlConnection connection =
                new SqlConnection(connectionString);

            string query = @"
                SELECT
                    l.LoanID,

                    l.MemberID,
                    m.FirstName + ' ' + m.LastName AS Member,

                    l.BookCopyID,
                    bt.Title + ' - Copy ' +
                        CAST(bc.CopyNumber AS VARCHAR(10)) AS BookCopy,

                    l.StaffID,
                    s.FirstName + ' ' + s.LastName AS Staff,

                    l.LoanDate,
                    l.DueDate,
                    l.ReturnDate,

                    CASE
                        WHEN l.ReturnDate IS NOT NULL
                            THEN 'Returned'

                        WHEN l.DueDate < CAST(GETDATE() AS DATE)
                            THEN 'Overdue'

                        ELSE 'On Loan'
                    END AS Status

                FROM Loan l

                INNER JOIN Member m
                    ON l.MemberID = m.MemberID

                INNER JOIN BookCopy bc
                    ON l.BookCopyID = bc.BookCopyID

                INNER JOIN BookTitle bt
                    ON bc.BookTitleID = bt.BookTitleID

                INNER JOIN Staff s
                    ON l.StaffID = s.StaffID

                WHERE
                    CAST(l.LoanID AS VARCHAR(20)) LIKE @Search
                    OR m.FirstName LIKE @Search
                    OR m.LastName LIKE @Search
                    OR m.FirstName + ' ' + m.LastName LIKE @Search
                    OR bt.Title LIKE @Search
                    OR s.FirstName LIKE @Search
                    OR s.LastName LIKE @Search
                    OR s.FirstName + ' ' + s.LastName LIKE @Search
                    OR CAST(bc.CopyNumber AS VARCHAR(20)) LIKE @Search
                    OR
                    CASE
                        WHEN l.ReturnDate IS NOT NULL
                            THEN 'Returned'

                        WHEN l.DueDate < CAST(GETDATE() AS DATE)
                            THEN 'Overdue'

                        ELSE 'On Loan'
                    END LIKE @Search

                ORDER BY l.LoanID DESC;
            ";

            using SqlDataAdapter adapter =
                new SqlDataAdapter(query, connection);

            adapter.SelectCommand.Parameters.AddWithValue(
                "@Search",
                "%" + searchText + "%"
            );

            DataTable table = new DataTable();
            adapter.Fill(table);

            dgvLoans.DataSource = table;

            ConfigureLoanGrid();

            if (table.Rows.Count == 0)
            {
                MessageBox.Show(
                    "No loan records were found.",
                    "Search",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
            }
        }


        // =========================================================
        // SHOW ALL
        // =========================================================

        private void btnShowAll_Click(object? sender, EventArgs e)
        {
            txtSearch.Clear();

            LoadLoans();
        }


        // =========================================================
        // CLEAR LOAN
        // =========================================================

        private void btnClearLoan_Click(object? sender, EventArgs e)
        {
            ClearLoanFields();
        }


        private void ClearLoanFields()
        {
            txtLoanID.Clear();

            cmbMember.SelectedIndex = -1;
            cmbBookCopy.SelectedIndex = -1;
            cmbStaff.SelectedIndex = -1;

            dtpLoanDate.Value = DateTime.Today;
            dtpDueDate.Value = DateTime.Today.AddDays(14);

            cmbMember.Focus();
        }


        // =========================================================
        // CLEAR RETURN
        // =========================================================

        private void btnClearReturn_Click(object? sender, EventArgs e)
        {
            ClearReturnFields();
        }


        private void ClearReturnFields()
        {
            txtReturnLoan.Clear();

            dtpReturnDate.Value = DateTime.Today;
        }
    }
}