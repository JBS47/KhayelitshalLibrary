using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace KhayelitshalLibrary
{
    public partial class MemberForm : Form
    {
        // Constructor
        public MemberForm()
        {
            InitializeComponent();
        }

        // Keeps the old button event that may still be connected
        // in the Designer file.
        private void button1_Click(object sender, EventArgs e)
        {
            // No action required.
        }

        // Runs when the Member form opens
        private void MemberForm_Load(object sender, EventArgs e)
        {
            // Set the Join Date picker to today's date
            dtpJoinDate.Value = DateTime.Today;

            // Load all members into the DataGridView
            LoadMembers();
        }

        // =========================================================
        // LOAD MEMBERS
        // Retrieves all members from the database
        // =========================================================
        private void LoadMembers()
        {
            try
            {
                // Create a connection using DatabaseHelper
                using (SqlConnection connection =
                       DatabaseHelper.GetConnection())
                {
                    // Open the database connection
                    connection.Open();

                    // SQL query to retrieve all members
                    string query = @"
                        SELECT
                            MemberID,
                            FirstName,
                            LastName,
                            Address,
                            Phone,
                            Email,
                            JoinDate
                        FROM Member
                        ORDER BY MemberID";

                    // Execute the query and place the results into a DataTable
                    using (SqlDataAdapter adapter =
                           new SqlDataAdapter(query, connection))
                    {
                        DataTable table = new DataTable();

                        adapter.Fill(table);

                        // Display the results in the DataGridView
                        dgvMembers.DataSource = table;
                    }
                }
            }
            catch (Exception ex)
            {
                // Display an error if the database cannot be accessed
                MessageBox.Show(
                    "Unable to load member records.\n\n" +
                    ex.Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // =========================================================
        // ADD MEMBER
        // Adds a new member to the Member table
        // =========================================================
        private void btnAdd_Click(object sender, EventArgs e)
        {
            // Make sure all required fields contain information
            if (!ValidateMemberFields())
            {
                return;
            }

            try
            {
                // Create a database connection
                using (SqlConnection connection =
                       DatabaseHelper.GetConnection())
                {
                    // Open the connection
                    connection.Open();

                    // SQL INSERT statement
                    string query = @"
                        INSERT INTO Member
                        (
                            FirstName,
                            LastName,
                            Address,
                            Phone,
                            Email,
                            JoinDate
                        )
                        VALUES
                        (
                            @FirstName,
                            @LastName,
                            @Address,
                            @Phone,
                            @Email,
                            @JoinDate
                        )";

                    // Create SQL command
                    using (SqlCommand command =
                           new SqlCommand(query, connection))
                    {
                        // Supply the values for the SQL parameters
                        command.Parameters.AddWithValue(
                            "@FirstName",
                            txtFirstName.Text.Trim());

                        command.Parameters.AddWithValue(
                            "@LastName",
                            txtLastName.Text.Trim());

                        command.Parameters.AddWithValue(
                            "@Address",
                            txtAddress.Text.Trim());

                        command.Parameters.AddWithValue(
                            "@Phone",
                            txtPhone.Text.Trim());

                        command.Parameters.AddWithValue(
                            "@Email",
                            txtEmail.Text.Trim());

                        command.Parameters.AddWithValue(
                            "@JoinDate",
                            dtpJoinDate.Value.Date);

                        // Execute the INSERT statement
                        command.ExecuteNonQuery();
                    }
                }

                // Tell the user the member was added
                MessageBox.Show(
                    "Member added successfully.",
                    "Success",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                // Refresh the DataGridView
                LoadMembers();

                // Clear the input fields
                ClearFields();
            }
            catch (Exception ex)
            {
                // Display any database error
                MessageBox.Show(
                    "Unable to add the member.\n\n" +
                    ex.Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // =========================================================
        // UPDATE MEMBER
        // Updates the selected member
        // =========================================================
        private void btnUpdate_Click(object sender, EventArgs e)
        {
            // Make sure a MemberID has been selected
            if (string.IsNullOrWhiteSpace(txtMemberID.Text))
            {
                MessageBox.Show(
                    "Please select a member to update.",
                    "Validation",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            // Make sure the member information is valid
            if (!ValidateMemberFields())
            {
                return;
            }

            try
            {
                // Create database connection
                using (SqlConnection connection =
                       DatabaseHelper.GetConnection())
                {
                    // Open database connection
                    connection.Open();

                    // SQL UPDATE statement
                    string query = @"
                        UPDATE Member
                        SET
                            FirstName = @FirstName,
                            LastName = @LastName,
                            Address = @Address,
                            Phone = @Phone,
                            Email = @Email,
                            JoinDate = @JoinDate
                        WHERE MemberID = @MemberID";

                    // Create SQL command
                    using (SqlCommand command =
                           new SqlCommand(query, connection))
                    {
                        // Identify which member must be updated
                        command.Parameters.AddWithValue(
                            "@MemberID",
                            Convert.ToInt32(txtMemberID.Text));

                        // Supply the updated values
                        command.Parameters.AddWithValue(
                            "@FirstName",
                            txtFirstName.Text.Trim());

                        command.Parameters.AddWithValue(
                            "@LastName",
                            txtLastName.Text.Trim());

                        command.Parameters.AddWithValue(
                            "@Address",
                            txtAddress.Text.Trim());

                        command.Parameters.AddWithValue(
                            "@Phone",
                            txtPhone.Text.Trim());

                        command.Parameters.AddWithValue(
                            "@Email",
                            txtEmail.Text.Trim());

                        command.Parameters.AddWithValue(
                            "@JoinDate",
                            dtpJoinDate.Value.Date);

                        // Execute the UPDATE statement
                        command.ExecuteNonQuery();
                    }
                }

                // Tell the user the update was successful
                MessageBox.Show(
                    "Member updated successfully.",
                    "Success",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                // Refresh the member list
                LoadMembers();

                // Clear the input fields
                ClearFields();
            }
            catch (Exception ex)
            {
                // Display any database error
                MessageBox.Show(
                    "Unable to update the member.\n\n" +
                    ex.Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // =========================================================
        // DELETE MEMBER
        // Deletes the selected member
        // =========================================================
        private void btnDelete_Click(object sender, EventArgs e)
        {
            // Make sure a MemberID has been selected
            if (string.IsNullOrWhiteSpace(txtMemberID.Text))
            {
                MessageBox.Show(
                    "Please select a member to delete.",
                    "Validation",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            // Ask the user to confirm the deletion
            DialogResult result = MessageBox.Show(
                "Are you sure you want to delete this member?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            // Stop if the user selected No
            if (result != DialogResult.Yes)
            {
                return;
            }

            try
            {
                // Create database connection
                using (SqlConnection connection =
                       DatabaseHelper.GetConnection())
                {
                    // Open connection
                    connection.Open();

                    // SQL DELETE statement
                    string query = @"
                        DELETE FROM Member
                        WHERE MemberID = @MemberID";

                    // Create SQL command
                    using (SqlCommand command =
                           new SqlCommand(query, connection))
                    {
                        // Tell SQL which member to delete
                        command.Parameters.AddWithValue(
                            "@MemberID",
                            Convert.ToInt32(txtMemberID.Text));

                        // Execute the DELETE statement
                        command.ExecuteNonQuery();
                    }
                }

                // Tell the user the deletion was successful
                MessageBox.Show(
                    "Member deleted successfully.",
                    "Success",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                // Refresh the member list
                LoadMembers();

                // Clear the input fields
                ClearFields();
            }
            catch (SqlException ex)
            {
                // This commonly happens when another table,
                // such as Loan, references this member.
                MessageBox.Show(
                    "The member could not be deleted.\n\n" +
                    "The member may have existing loan records.\n\n" +
                    ex.Message,
                    "Delete Failed",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                // Display any other database error
                MessageBox.Show(
                    "Unable to delete the member.\n\n" +
                    ex.Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // =========================================================
        // CLEAR BUTTON
        // Clears the input fields
        // =========================================================
        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearFields();
        }

        // =========================================================
        // SEARCH MEMBERS
        // Searches by MemberID, first name, last name,
        // phone number, or email address
        // =========================================================
        private void btnSearch_Click(object sender, EventArgs e)
        {
            // Get the text entered into the search box
            string searchText = txtSearch.Text.Trim();

            // If the search box is empty, show all members
            if (string.IsNullOrWhiteSpace(searchText))
            {
                LoadMembers();
                return;
            }

            try
            {
                // Create database connection
                using (SqlConnection connection =
                       DatabaseHelper.GetConnection())
                {
                    // Open connection
                    connection.Open();

                    // Search several member fields
                    string query = @"
                        SELECT
                            MemberID,
                            FirstName,
                            LastName,
                            Address,
                            Phone,
                            Email,
                            JoinDate
                        FROM Member
                        WHERE
                            CAST(MemberID AS VARCHAR(20)) LIKE @Search
                            OR FirstName LIKE @Search
                            OR LastName LIKE @Search
                            OR Phone LIKE @Search
                            OR Email LIKE @Search
                        ORDER BY MemberID";

                    // Create SQL command
                    using (SqlCommand command =
                           new SqlCommand(query, connection))
                    {
                        // Add % before and after the search text.
                        // This allows partial searches.
                        command.Parameters.AddWithValue(
                            "@Search",
                            "%" + searchText + "%");

                        // Execute the search
                        using (SqlDataAdapter adapter =
                               new SqlDataAdapter(command))
                        {
                            DataTable table = new DataTable();

                            adapter.Fill(table);

                            // Display search results
                            dgvMembers.DataSource = table;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                // Display search error
                MessageBox.Show(
                    "Unable to search for members.\n\n" +
                    ex.Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // =========================================================
        // DATAGRIDVIEW ROW SELECTION
        // Loads the selected member into the input fields
        // =========================================================
        private void SelectMemberFromGrid(
            DataGridViewCellEventArgs e)
        {
            // Ignore the header row
            if (e.RowIndex < 0)
            {
                return;
            }

            // Get the selected row
            DataGridViewRow row = dgvMembers.Rows[e.RowIndex];

            // Put the selected MemberID into the MemberID textbox
            txtMemberID.Text =
                row.Cells["MemberID"].Value?.ToString();

            // Put the first name into the textbox
            txtFirstName.Text =
                row.Cells["FirstName"].Value?.ToString();

            // Put the last name into the textbox
            txtLastName.Text =
                row.Cells["LastName"].Value?.ToString();

            // Put the address into the textbox
            txtAddress.Text =
                row.Cells["Address"].Value?.ToString();

            // Put the phone number into the textbox
            txtPhone.Text =
                row.Cells["Phone"].Value?.ToString();

            // Put the email into the textbox
            txtEmail.Text =
                row.Cells["Email"].Value?.ToString();

            // Put the Join Date into the DateTimePicker
            if (row.Cells["JoinDate"].Value != null &&
                row.Cells["JoinDate"].Value != DBNull.Value)
            {
                dtpJoinDate.Value =
                    Convert.ToDateTime(
                        row.Cells["JoinDate"].Value);
            }
        }

        // =========================================================
        // DATAGRIDVIEW CELL CLICK
        // This is the normal CellClick event handler
        // =========================================================
        private void dgvMembers_CellClick(
            object sender,
            DataGridViewCellEventArgs e)
        {
            SelectMemberFromGrid(e);
        }

        // =========================================================
        // DATAGRIDVIEW CELL CLICK - SECOND HANDLER
        // Your Designer may currently be connected to this one.
        // It calls the same selection code so both work.
        // =========================================================
        private void dgvMembers_CellClick_1(
            object sender,
            DataGridViewCellEventArgs e)
        {
            SelectMemberFromGrid(e);
        }

        // =========================================================
        // VALIDATE MEMBER FIELDS
        // Makes sure required fields have been entered
        // =========================================================
        private bool ValidateMemberFields()
        {
            // Check first name
            if (string.IsNullOrWhiteSpace(txtFirstName.Text))
            {
                MessageBox.Show(
                    "Please enter the member's first name.",
                    "Validation",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                txtFirstName.Focus();

                return false;
            }

            // Check last name
            if (string.IsNullOrWhiteSpace(txtLastName.Text))
            {
                MessageBox.Show(
                    "Please enter the member's last name.",
                    "Validation",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                txtLastName.Focus();

                return false;
            }

            // Check address
            if (string.IsNullOrWhiteSpace(txtAddress.Text))
            {
                MessageBox.Show(
                    "Please enter the member's address.",
                    "Validation",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                txtAddress.Focus();

                return false;
            }

            // Check phone number
            if (string.IsNullOrWhiteSpace(txtPhone.Text))
            {
                MessageBox.Show(
                    "Please enter the member's phone number.",
                    "Validation",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                txtPhone.Focus();

                return false;
            }

            // Check email address
            if (string.IsNullOrWhiteSpace(txtEmail.Text))
            {
                MessageBox.Show(
                    "Please enter the member's email address.",
                    "Validation",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                txtEmail.Focus();

                return false;
            }

            // All required fields are valid
            return true;
        }

        // =========================================================
        // CLEAR FIELDS
        // Resets the member input controls
        // =========================================================
        private void ClearFields()
        {
            // Clear MemberID
            txtMemberID.Clear();

            // Clear first name
            txtFirstName.Clear();

            // Clear last name
            txtLastName.Clear();

            // Clear address
            txtAddress.Clear();

            // Clear phone
            txtPhone.Clear();

            // Clear email
            txtEmail.Clear();

            // Reset Join Date
            dtpJoinDate.Value = DateTime.Today;

            // Put cursor back into First Name
            txtFirstName.Focus();
        }
    }
}