using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace KhayelitshalLibrary
{
    public partial class BookForm : Form
    {

        public BookForm()
        {
            InitializeComponent();

            // =====================================================
            // BOOK BUTTONS
            // =====================================================

            btnAddBook.Click += btnAddBook_Click;
            btnUpdateBook.Click += btnUpdateBook_Click;
            btnDeleteBook.Click += btnDeleteBook_Click;
            btnClearBook.Click += btnClearBook_Click;

            // =====================================================
            // BOOK COPY BUTTONS
            // =====================================================

            btnAddCopy.Click += btnAddCopy_Click;
            btnUpdateCopy.Click += btnUpdateCopy_Click;
            btnDeleteCopy.Click += btnDeleteCopy_Click;
            btnClearCopy.Click += btnClearCopy_Click;

            // =====================================================
            // SEARCH BUTTONS
            // =====================================================

            btnSearch.Click += btnSearch_Click;
            btnShowAll.Click += btnShowAll_Click;

            // =====================================================
            // DATAGRIDVIEW EVENTS
            // =====================================================

            dgvBooks.CellClick += dgvBooks_CellClick;
            dvgBookCopies.CellClick += dvgBookCopies_CellClick;

            // =====================================================
            // FORM LOAD
            // =====================================================

            Load += BookForm_Load;
        }

        // =========================================================
        // FORM LOAD
        // =========================================================

        private void BookForm_Load(object sender, EventArgs e)
        {
            LoadBooks();
            LoadBookCopies();

            ClearBookFields();
            ClearCopyFields();
        }

        // =========================================================
        // BOOK METHODS
        // =========================================================

        private void btnAddBook_Click(object sender, EventArgs e)
        {
            if (!ValidateBookFields())
                return;

            try
            {
                using (SqlConnection connection = DatabaseHelper.GetConnection())
                {
                    connection.Open();

                    string query = @"
                        INSERT INTO BookTitle
                        (
                            Title,
                            Author,
                            ISBN,
                            Genre,
                            PublicationYear
                        )
                        VALUES
                        (
                            @Title,
                            @Author,
                            @ISBN,
                            @Genre,
                            @PublicationYear
                        );";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@Title", txtTitle.Text.Trim());
                        command.Parameters.AddWithValue("@Author", txtAuthor.Text.Trim());
                        command.Parameters.AddWithValue("@ISBN", txtISBN.Text.Trim());
                        command.Parameters.AddWithValue("@Genre", txtGenre.Text.Trim());
                        command.Parameters.AddWithValue(
                            "@PublicationYear",
                            int.Parse(txtPublication.Text.Trim())
                        );

                        command.ExecuteNonQuery();
                    }
                }

                MessageBox.Show(
                    "Book added successfully.",
                    "Book Management",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );

                LoadBooks();
                ClearBookFields();
            }
            catch (SqlException ex)
            {
                if (ex.Number == 2627 || ex.Number == 2601)
                {
                    MessageBox.Show(
                        "A book with this ISBN already exists.",
                        "Duplicate ISBN",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );
                }
                else
                {
                    MessageBox.Show(
                        "A database error occurred while adding the book.\n\n" +
                        ex.Message,
                        "Database Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error
                    );
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "An error occurred while adding the book.\n\n" +
                    ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private void btnUpdateBook_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtBookID.Text))
            {
                MessageBox.Show(
                    "Please select a book to update.",
                    "Update Book",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                return;
            }

            if (!ValidateBookFields())
                return;

            try
            {
                using (SqlConnection connection = DatabaseHelper.GetConnection())
                {
                    connection.Open();

                    string query = @"
                        UPDATE BookTitle
                        SET
                            Title = @Title,
                            Author = @Author,
                            ISBN = @ISBN,
                            Genre = @Genre,
                            PublicationYear = @PublicationYear
                        WHERE BookTitleID = @BookTitleID;";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue(
                            "@BookTitleID",
                            int.Parse(txtBookID.Text)
                        );

                        command.Parameters.AddWithValue(
                            "@Title",
                            txtTitle.Text.Trim()
                        );

                        command.Parameters.AddWithValue(
                            "@Author",
                            txtAuthor.Text.Trim()
                        );

                        command.Parameters.AddWithValue(
                            "@ISBN",
                            txtISBN.Text.Trim()
                        );

                        command.Parameters.AddWithValue(
                            "@Genre",
                            txtGenre.Text.Trim()
                        );

                        command.Parameters.AddWithValue(
                            "@PublicationYear",
                            int.Parse(txtPublication.Text.Trim())
                        );

                        int rowsAffected = command.ExecuteNonQuery();

                        if (rowsAffected == 0)
                        {
                            MessageBox.Show(
                                "The selected book could not be found.",
                                "Update Book",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning
                            );

                            return;
                        }
                    }
                }

                MessageBox.Show(
                    "Book updated successfully.",
                    "Book Management",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );

                LoadBooks();
                LoadBookCopies();
            }
            catch (SqlException ex)
            {
                if (ex.Number == 2627 || ex.Number == 2601)
                {
                    MessageBox.Show(
                        "Another book already uses this ISBN.",
                        "Duplicate ISBN",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );
                }
                else
                {
                    MessageBox.Show(
                        "A database error occurred while updating the book.\n\n" +
                        ex.Message,
                        "Database Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error
                    );
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "An error occurred while updating the book.\n\n" +
                    ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private void btnDeleteBook_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtBookID.Text))
            {
                MessageBox.Show(
                    "Please select a book to delete.",
                    "Delete Book",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                return;
            }

            DialogResult result = MessageBox.Show(
                "Are you sure you want to delete this book?\n\n" +
                "Any book copies belonging to this book must be removed first.",
                "Delete Book",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning
            );

            if (result != DialogResult.Yes)
                return;

            try
            {
                using (SqlConnection connection = DatabaseHelper.GetConnection())
                {
                    connection.Open();

                    // Check whether the book has copies first.
                    string checkQuery = @"
                        SELECT COUNT(*)
                        FROM BookCopy
                        WHERE BookTitleID = @BookTitleID;";

                    using (SqlCommand checkCommand =
                           new SqlCommand(checkQuery, connection))
                    {
                        checkCommand.Parameters.AddWithValue(
                            "@BookTitleID",
                            int.Parse(txtBookID.Text)
                        );

                        int copyCount =
                            Convert.ToInt32(checkCommand.ExecuteScalar());

                        if (copyCount > 0)
                        {
                            MessageBox.Show(
                                "This book cannot be deleted because it has " +
                                copyCount +
                                " book copy/copies associated with it.\n\n" +
                                "Delete the copies first.",
                                "Delete Book",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning
                            );

                            return;
                        }
                    }

                    string deleteQuery = @"
                        DELETE FROM BookTitle
                        WHERE BookTitleID = @BookTitleID;";

                    using (SqlCommand deleteCommand =
                           new SqlCommand(deleteQuery, connection))
                    {
                        deleteCommand.Parameters.AddWithValue(
                            "@BookTitleID",
                            int.Parse(txtBookID.Text)
                        );

                        deleteCommand.ExecuteNonQuery();
                    }
                }

                MessageBox.Show(
                    "Book deleted successfully.",
                    "Book Management",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );

                LoadBooks();
                LoadBookCopies();

                ClearBookFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "An error occurred while deleting the book.\n\n" +
                    ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private void btnClearBook_Click(object sender, EventArgs e)
        {
            ClearBookFields();
        }

        // =========================================================
        // BOOK COPY METHODS
        // =========================================================

        private void btnAddCopy_Click(object sender, EventArgs e)
        {
            if (!ValidateCopyFields())
                return;

            try
            {
                using (SqlConnection connection = DatabaseHelper.GetConnection())
                {
                    connection.Open();

                    string query = @"
                        INSERT INTO BookCopy
                        (
                            BookTitleID,
                            CopyNumber,
                            Status
                        )
                        VALUES
                        (
                            @BookTitleID,
                            @CopyNumber,
                            @Status
                        );";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue(
                            "@BookTitleID",
                            int.Parse(txtBookID.Text)
                        );

                        command.Parameters.AddWithValue(
                            "@CopyNumber",
                            int.Parse(txtCopyNumber.Text)
                        );

                        command.Parameters.AddWithValue(
                            "@Status",
                            cmbStatus.Text.Trim()
                        );

                        command.ExecuteNonQuery();
                    }
                }

                MessageBox.Show(
                    "Book copy added successfully.",
                    "Book Copy Management",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );

                LoadBookCopies();
                ClearCopyFields();
            }
            catch (SqlException ex)
            {
                if (ex.Number == 2627 || ex.Number == 2601)
                {
                    MessageBox.Show(
                        "This copy number already exists for the selected book.",
                        "Duplicate Copy",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );
                }
                else
                {
                    MessageBox.Show(
                        "A database error occurred while adding the book copy.\n\n" +
                        ex.Message,
                        "Database Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error
                    );
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "An error occurred while adding the book copy.\n\n" +
                    ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private void btnUpdateCopy_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtBookCopyID.Text))
            {
                MessageBox.Show(
                    "Please select a book copy to update.",
                    "Update Copy",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                return;
            }

            if (!ValidateCopyFields())
                return;

            try
            {
                using (SqlConnection connection = DatabaseHelper.GetConnection())
                {
                    connection.Open();

                    string query = @"
                        UPDATE BookCopy
                        SET
                            BookTitleID = @BookTitleID,
                            CopyNumber = @CopyNumber,
                            Status = @Status
                        WHERE BookCopyID = @BookCopyID;";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue(
                            "@BookCopyID",
                            int.Parse(txtBookCopyID.Text)
                        );

                        command.Parameters.AddWithValue(
                            "@BookTitleID",
                            int.Parse(txtBookID.Text)
                        );

                        command.Parameters.AddWithValue(
                            "@CopyNumber",
                            int.Parse(txtCopyNumber.Text)
                        );

                        command.Parameters.AddWithValue(
                            "@Status",
                            cmbStatus.Text.Trim()
                        );

                        command.ExecuteNonQuery();
                    }
                }

                MessageBox.Show(
                    "Book copy updated successfully.",
                    "Book Copy Management",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );

                LoadBookCopies();
                ClearCopyFields();
            }
            catch (SqlException ex)
            {
                if (ex.Number == 2627 || ex.Number == 2601)
                {
                    MessageBox.Show(
                        "This copy number already exists for the selected book.",
                        "Duplicate Copy",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );
                }
                else
                {
                    MessageBox.Show(
                        "A database error occurred while updating the copy.\n\n" +
                        ex.Message,
                        "Database Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error
                    );
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "An error occurred while updating the book copy.\n\n" +
                    ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private void btnDeleteCopy_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtBookCopyID.Text))
            {
                MessageBox.Show(
                    "Please select a book copy to delete.",
                    "Delete Copy",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                return;
            }

            DialogResult result = MessageBox.Show(
                "Are you sure you want to delete this book copy?",
                "Delete Copy",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning
            );

            if (result != DialogResult.Yes)
                return;

            try
            {
                using (SqlConnection connection = DatabaseHelper.GetConnection())
                {
                    connection.Open();

                    string query = @"
                        DELETE FROM BookCopy
                        WHERE BookCopyID = @BookCopyID;";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue(
                            "@BookCopyID",
                            int.Parse(txtBookCopyID.Text)
                        );

                        command.ExecuteNonQuery();
                    }
                }

                MessageBox.Show(
                    "Book copy deleted successfully.",
                    "Book Copy Management",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );

                LoadBookCopies();
                ClearCopyFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "An error occurred while deleting the book copy.\n\n" +
                    ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private void btnClearCopy_Click(object sender, EventArgs e)
        {
            ClearCopyFields();
        }

        // =========================================================
        // LOAD BOOKS
        // =========================================================

        private void LoadBooks()
        {
            try
            {
                using (SqlConnection connection = DatabaseHelper.GetConnection())
                {
                    connection.Open();

                    string query = @"
                        SELECT
                            BookTitleID,
                            Title,
                            Author,
                            ISBN,
                            Genre,
                            PublicationYear
                        FROM BookTitle
                        ORDER BY BookTitleID;";

                    using (SqlDataAdapter adapter =
                           new SqlDataAdapter(query, connection))
                    {
                        DataTable table = new DataTable();

                        adapter.Fill(table);

                        dgvBooks.DataSource = table;
                    }
                }

                ConfigureBooksGrid();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to load book records.\n\n" +
                    ex.Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        // =========================================================
        // LOAD BOOK COPIES
        // =========================================================

        private void LoadBookCopies()
        {
            try
            {
                using (SqlConnection connection = DatabaseHelper.GetConnection())
                {
                    connection.Open();

                    string query = @"
                        SELECT
                            bc.BookCopyID,
                            bc.BookTitleID,
                            bt.Title,
                            bc.CopyNumber,
                            bc.Status
                        FROM BookCopy bc
                        INNER JOIN BookTitle bt
                            ON bc.BookTitleID = bt.BookTitleID
                        ORDER BY bc.BookCopyID;";

                    using (SqlDataAdapter adapter =
                           new SqlDataAdapter(query, connection))
                    {
                        DataTable table = new DataTable();

                        adapter.Fill(table);

                        dvgBookCopies.DataSource = table;
                    }
                }

                ConfigureBookCopiesGrid();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to load book copy records.\n\n" +
                    ex.Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        // =========================================================
        // SEARCH
        // =========================================================

        private void btnSearch_Click(object sender, EventArgs e)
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

            try
            {
                using (SqlConnection connection = DatabaseHelper.GetConnection())
                {
                    connection.Open();

                    string bookQuery = @"
                        SELECT
                            BookTitleID,
                            Title,
                            Author,
                            ISBN,
                            Genre,
                            PublicationYear
                        FROM BookTitle
                        WHERE
                            Title LIKE @Search
                            OR Author LIKE @Search
                            OR ISBN LIKE @Search
                            OR Genre LIKE @Search
                        ORDER BY BookTitleID;";

                    using (SqlDataAdapter adapter =
                           new SqlDataAdapter(bookQuery, connection))
                    {
                        adapter.SelectCommand.Parameters.AddWithValue(
                            "@Search",
                            "%" + searchText + "%"
                        );

                        DataTable bookTable = new DataTable();

                        adapter.Fill(bookTable);

                        dgvBooks.DataSource = bookTable;
                    }

                    string copyQuery = @"
                        SELECT
                            bc.BookCopyID,
                            bc.BookTitleID,
                            bt.Title,
                            bc.CopyNumber,
                            bc.Status
                        FROM BookCopy bc
                        INNER JOIN BookTitle bt
                            ON bc.BookTitleID = bt.BookTitleID
                        WHERE
                            bt.Title LIKE @Search
                            OR bt.Author LIKE @Search
                            OR bt.ISBN LIKE @Search
                            OR bt.Genre LIKE @Search
                            OR bc.Status LIKE @Search
                        ORDER BY bc.BookCopyID;";

                    using (SqlDataAdapter adapter =
                           new SqlDataAdapter(copyQuery, connection))
                    {
                        adapter.SelectCommand.Parameters.AddWithValue(
                            "@Search",
                            "%" + searchText + "%"
                        );

                        DataTable copyTable = new DataTable();

                        adapter.Fill(copyTable);

                        dvgBookCopies.DataSource = copyTable;
                    }
                }

                ConfigureBooksGrid();
                ConfigureBookCopiesGrid();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "An error occurred while searching.\n\n" +
                    ex.Message,
                    "Search Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        // =========================================================
        // SHOW ALL
        // =========================================================

        private void btnShowAll_Click(object sender, EventArgs e)
        {
            txtSearch.Clear();

            LoadBooks();
            LoadBookCopies();
        }

        // =========================================================
        // BOOK GRID CLICK
        // =========================================================

        private void dgvBooks_CellClick(
            object sender,
            DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            DataGridViewRow row = dgvBooks.Rows[e.RowIndex];

            if (row.Cells["BookTitleID"].Value != null)
            {
                txtBookID.Text =
                    row.Cells["BookTitleID"].Value.ToString();
            }

            if (row.Cells["Title"].Value != null)
            {
                txtTitle.Text =
                    row.Cells["Title"].Value.ToString();
            }

            if (row.Cells["Author"].Value != null)
            {
                txtAuthor.Text =
                    row.Cells["Author"].Value.ToString();
            }

            if (row.Cells["ISBN"].Value != null)
            {
                txtISBN.Text =
                    row.Cells["ISBN"].Value.ToString();
            }

            if (row.Cells["Genre"].Value != null)
            {
                txtGenre.Text =
                    row.Cells["Genre"].Value.ToString();
            }

            if (row.Cells["PublicationYear"].Value != null)
            {
                txtPublication.Text =
                    row.Cells["PublicationYear"].Value.ToString();
            }

            // Selecting a book also makes it the current book
            // for adding/updating a copy.
            LoadCopiesForSelectedBook();
        }

        // =========================================================
        // BOOK COPY GRID CLICK
        // =========================================================

        private void dvgBookCopies_CellClick(
            object sender,
            DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            DataGridViewRow row =
                dvgBookCopies.Rows[e.RowIndex];

            if (row.Cells["BookCopyID"].Value != null)
            {
                txtBookCopyID.Text =
                    row.Cells["BookCopyID"].Value.ToString();
            }

            if (row.Cells["BookTitleID"].Value != null)
            {
                txtBookID.Text =
                    row.Cells["BookTitleID"].Value.ToString();
            }

            if (row.Cells["CopyNumber"].Value != null)
            {
                txtCopyNumber.Text =
                    row.Cells["CopyNumber"].Value.ToString();
            }

            if (row.Cells["Status"].Value != null)
            {
                string status =
                    row.Cells["Status"].Value.ToString();

                if (cmbStatus.Items.Contains(status))
                {
                    cmbStatus.SelectedItem = status;
                }
                else
                {
                    cmbStatus.Text = status;
                }
            }

            // Load the associated book information.
            LoadBookFromID();
        }

        // =========================================================
        // LOAD BOOK FROM ID
        // =========================================================

        private void LoadBookFromID()
        {
            if (string.IsNullOrWhiteSpace(txtBookID.Text))
                return;

            try
            {
                using (SqlConnection connection =
                       DatabaseHelper.GetConnection())
                {
                    connection.Open();

                    string query = @"
                        SELECT
                            BookTitleID,
                            Title,
                            Author,
                            ISBN,
                            Genre,
                            PublicationYear
                        FROM BookTitle
                        WHERE BookTitleID = @BookTitleID;";

                    using (SqlCommand command =
                           new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue(
                            "@BookTitleID",
                            int.Parse(txtBookID.Text)
                        );

                        using (SqlDataReader reader =
                               command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                txtBookID.Text =
                                    reader["BookTitleID"].ToString();

                                txtTitle.Text =
                                    reader["Title"].ToString();

                                txtAuthor.Text =
                                    reader["Author"].ToString();

                                txtISBN.Text =
                                    reader["ISBN"].ToString();

                                txtGenre.Text =
                                    reader["Genre"].ToString();

                                txtPublication.Text =
                                    reader["PublicationYear"].ToString();
                            }
                        }
                    }
                }
            }
            catch
            {
                // The copy grid already contains the BookTitleID.
                // No need to interrupt the user if the book lookup fails.
            }
        }

        // =========================================================
        // LOAD COPIES FOR SELECTED BOOK
        // =========================================================

        private void LoadCopiesForSelectedBook()
        {
            if (string.IsNullOrWhiteSpace(txtBookID.Text))
                return;

            try
            {
                using (SqlConnection connection =
                       DatabaseHelper.GetConnection())
                {
                    connection.Open();

                    string query = @"
                        SELECT
                            bc.BookCopyID,
                            bc.BookTitleID,
                            bt.Title,
                            bc.CopyNumber,
                            bc.Status
                        FROM BookCopy bc
                        INNER JOIN BookTitle bt
                            ON bc.BookTitleID = bt.BookTitleID
                        WHERE bc.BookTitleID = @BookTitleID
                        ORDER BY bc.CopyNumber;";

                    using (SqlDataAdapter adapter =
                           new SqlDataAdapter(query, connection))
                    {
                        adapter.SelectCommand.Parameters.AddWithValue(
                            "@BookTitleID",
                            int.Parse(txtBookID.Text)
                        );

                        DataTable table = new DataTable();

                        adapter.Fill(table);

                        dvgBookCopies.DataSource = table;
                    }
                }

                ConfigureBookCopiesGrid();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to load copies for this book.\n\n" +
                    ex.Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        // =========================================================
        // GRID FORMATTING
        // =========================================================

        private void ConfigureBooksGrid()
        {
            if (dgvBooks.Columns.Count == 0)
                return;

            if (dgvBooks.Columns.Contains("BookTitleID"))
                dgvBooks.Columns["BookTitleID"].HeaderText = "Book ID";

            if (dgvBooks.Columns.Contains("PublicationYear"))
                dgvBooks.Columns["PublicationYear"].HeaderText =
                    "Publication Year";

            dgvBooks.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            dgvBooks.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            dgvBooks.MultiSelect = false;

            dgvBooks.ReadOnly = true;

            dgvBooks.AllowUserToAddRows = false;
        }

        private void ConfigureBookCopiesGrid()
        {
            if (dvgBookCopies.Columns.Count == 0)
                return;

            if (dvgBookCopies.Columns.Contains("BookCopyID"))
                dvgBookCopies.Columns["BookCopyID"].HeaderText =
                    "Copy ID";

            if (dvgBookCopies.Columns.Contains("BookTitleID"))
                dvgBookCopies.Columns["BookTitleID"].HeaderText =
                    "Book ID";

            if (dvgBookCopies.Columns.Contains("CopyNumber"))
                dvgBookCopies.Columns["CopyNumber"].HeaderText =
                    "Copy Number";

            dvgBookCopies.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            dvgBookCopies.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            dvgBookCopies.MultiSelect = false;

            dvgBookCopies.ReadOnly = true;

            dvgBookCopies.AllowUserToAddRows = false;
        }

        // =========================================================
        // VALIDATION
        // =========================================================

        private bool ValidateBookFields()
        {
            if (string.IsNullOrWhiteSpace(txtTitle.Text))
            {
                MessageBox.Show(
                    "Please enter the book title.",
                    "Validation",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                txtTitle.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtAuthor.Text))
            {
                MessageBox.Show(
                    "Please enter the author.",
                    "Validation",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                txtAuthor.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtISBN.Text))
            {
                MessageBox.Show(
                    "Please enter the ISBN.",
                    "Validation",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                txtISBN.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtGenre.Text))
            {
                MessageBox.Show(
                    "Please enter the genre.",
                    "Validation",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                txtGenre.Focus();
                return false;
            }

            if (!int.TryParse(
                    txtPublication.Text.Trim(),
                    out int publicationYear))
            {
                MessageBox.Show(
                    "Publication Year must be a valid number.",
                    "Validation",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                txtPublication.Focus();
                return false;
            }

            int currentYear = DateTime.Now.Year;

            if (publicationYear < 1000 ||
                publicationYear > currentYear)
            {
                MessageBox.Show(
                    "Publication Year must be between 1000 and " +
                    currentYear + ".",
                    "Validation",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                txtPublication.Focus();
                return false;
            }

            return true;
        }

        private bool ValidateCopyFields()
        {
            if (string.IsNullOrWhiteSpace(txtBookID.Text))
            {
                MessageBox.Show(
                    "Please select a book first.",
                    "Validation",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                return false;
            }

            if (!int.TryParse(
                    txtBookID.Text.Trim(),
                    out _))
            {
                MessageBox.Show(
                    "The selected Book ID is invalid.",
                    "Validation",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                return false;
            }

            if (!int.TryParse(
                    txtCopyNumber.Text.Trim(),
                    out int copyNumber))
            {
                MessageBox.Show(
                    "Copy Number must be a valid number.",
                    "Validation",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                txtCopyNumber.Focus();
                return false;
            }

            if (copyNumber <= 0)
            {
                MessageBox.Show(
                    "Copy Number must be greater than zero.",
                    "Validation",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                txtCopyNumber.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(cmbStatus.Text))
            {
                MessageBox.Show(
                    "Please select a status.",
                    "Validation",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                cmbStatus.Focus();
                return false;
            }

            return true;
        }

        // =========================================================
        // CLEAR BOOK FIELDS
        // =========================================================

        private void ClearBookFields()
        {
            txtBookID.Clear();
            txtTitle.Clear();
            txtAuthor.Clear();
            txtISBN.Clear();
            txtGenre.Clear();
            txtPublication.Clear();

            txtTitle.Focus();
        }

        // =========================================================
        // CLEAR COPY FIELDS
        // =========================================================

        private void ClearCopyFields()
        {
            txtBookCopyID.Clear();
            txtCopyNumber.Clear();

            cmbStatus.SelectedIndex = -1;
            cmbStatus.Text = "";

            txtCopyNumber.Focus();
        }


    }
}