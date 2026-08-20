namespace KhayelitshalLibrary
{
    partial class BookForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(BookForm));
            pnlHeader = new Panel();
            lblBookForm = new Label();
            pnlBookDetails = new Panel();
            lblBookDetails = new Label();
            btnClearBook = new Button();
            btnDeleteBook = new Button();
            btnUpdateBook = new Button();
            btnAddBook = new Button();
            txtPublication = new TextBox();
            txtGenre = new TextBox();
            txtISBN = new TextBox();
            txtAuthor = new TextBox();
            txtTitle = new TextBox();
            txtBookID = new TextBox();
            lblPublication = new Label();
            lblGenre = new Label();
            lblISBN = new Label();
            lblAuthor = new Label();
            lblTitle = new Label();
            lblBookID = new Label();
            pnlBookCopies = new Panel();
            btnClearCopy = new Button();
            btnDeleteCopy = new Button();
            btnUpdateCopy = new Button();
            btnAddCopy = new Button();
            cmbStatus = new ComboBox();
            txtCopyNumber = new TextBox();
            txtBookCopyID = new TextBox();
            lblStatus = new Label();
            lblCopyNumber = new Label();
            lblCopyID = new Label();
            lblBookCopies = new Label();
            panel2 = new Panel();
            btnShowAll = new Button();
            btnSearch = new Button();
            txtSearch = new TextBox();
            lblSearch = new Label();
            panel3 = new Panel();
            dvgBookCopies = new DataGridView();
            lblBookCopiesRecord = new Label();
            dgvBooks = new DataGridView();
            lblBookRecord = new Label();
            pictureBox1 = new PictureBox();
            pnlHeader.SuspendLayout();
            pnlBookDetails.SuspendLayout();
            pnlBookCopies.SuspendLayout();
            panel2.SuspendLayout();
            panel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dvgBookCopies).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvBooks).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // pnlHeader
            // 
            pnlHeader.BackColor = Color.FromArgb(4, 20, 28);
            pnlHeader.BorderStyle = BorderStyle.FixedSingle;
            pnlHeader.Controls.Add(lblBookForm);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.ForeColor = SystemColors.Control;
            pnlHeader.Location = new Point(0, 0);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(800, 55);
            pnlHeader.TabIndex = 0;
            // 
            // lblBookForm
            // 
            lblBookForm.AutoSize = true;
            lblBookForm.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblBookForm.ForeColor = SystemColors.Control;
            lblBookForm.Location = new Point(225, 5);
            lblBookForm.Name = "lblBookForm";
            lblBookForm.Size = new Size(337, 41);
            lblBookForm.TabIndex = 0;
            lblBookForm.Text = "BOOK  MANAGEMENT";
            // 
            // pnlBookDetails
            // 
            pnlBookDetails.AutoSize = true;
            pnlBookDetails.BackColor = Color.FromArgb(22, 89, 129);
            pnlBookDetails.BorderStyle = BorderStyle.FixedSingle;
            pnlBookDetails.Controls.Add(lblBookDetails);
            pnlBookDetails.Controls.Add(btnClearBook);
            pnlBookDetails.Controls.Add(btnDeleteBook);
            pnlBookDetails.Controls.Add(btnUpdateBook);
            pnlBookDetails.Controls.Add(btnAddBook);
            pnlBookDetails.Controls.Add(txtPublication);
            pnlBookDetails.Controls.Add(txtGenre);
            pnlBookDetails.Controls.Add(txtISBN);
            pnlBookDetails.Controls.Add(txtAuthor);
            pnlBookDetails.Controls.Add(txtTitle);
            pnlBookDetails.Controls.Add(txtBookID);
            pnlBookDetails.Controls.Add(lblPublication);
            pnlBookDetails.Controls.Add(lblGenre);
            pnlBookDetails.Controls.Add(lblISBN);
            pnlBookDetails.Controls.Add(lblAuthor);
            pnlBookDetails.Controls.Add(lblTitle);
            pnlBookDetails.Controls.Add(lblBookID);
            pnlBookDetails.ForeColor = SystemColors.ActiveCaptionText;
            pnlBookDetails.Location = new Point(12, 61);
            pnlBookDetails.Name = "pnlBookDetails";
            pnlBookDetails.Size = new Size(386, 407);
            pnlBookDetails.TabIndex = 1;
            // 
            // lblBookDetails
            // 
            lblBookDetails.AutoSize = true;
            lblBookDetails.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblBookDetails.ForeColor = SystemColors.ControlLightLight;
            lblBookDetails.Location = new Point(123, 18);
            lblBookDetails.Name = "lblBookDetails";
            lblBookDetails.Size = new Size(114, 20);
            lblBookDetails.TabIndex = 18;
            lblBookDetails.Text = "BOOK DETAILS";
            // 
            // btnClearBook
            // 
            btnClearBook.BackColor = Color.White;
            btnClearBook.FlatAppearance.BorderColor = Color.Black;
            btnClearBook.FlatAppearance.BorderSize = 2;
            btnClearBook.FlatStyle = FlatStyle.Flat;
            btnClearBook.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnClearBook.Location = new Point(213, 354);
            btnClearBook.Name = "btnClearBook";
            btnClearBook.Size = new Size(128, 29);
            btnClearBook.TabIndex = 17;
            btnClearBook.Text = "Clear";
            btnClearBook.UseVisualStyleBackColor = false;
            btnClearBook.Click += btnClearBook_Click;
            // 
            // btnDeleteBook
            // 
            btnDeleteBook.BackColor = Color.White;
            btnDeleteBook.FlatAppearance.BorderColor = Color.Black;
            btnDeleteBook.FlatAppearance.BorderSize = 2;
            btnDeleteBook.FlatStyle = FlatStyle.Flat;
            btnDeleteBook.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnDeleteBook.Location = new Point(24, 354);
            btnDeleteBook.Name = "btnDeleteBook";
            btnDeleteBook.Size = new Size(128, 29);
            btnDeleteBook.TabIndex = 16;
            btnDeleteBook.Text = "Delete";
            btnDeleteBook.UseVisualStyleBackColor = false;
            btnDeleteBook.Click += btnDeleteBook_Click;
            // 
            // btnUpdateBook
            // 
            btnUpdateBook.BackColor = Color.White;
            btnUpdateBook.FlatAppearance.BorderColor = Color.Black;
            btnUpdateBook.FlatAppearance.BorderSize = 2;
            btnUpdateBook.FlatStyle = FlatStyle.Flat;
            btnUpdateBook.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnUpdateBook.Location = new Point(213, 319);
            btnUpdateBook.Name = "btnUpdateBook";
            btnUpdateBook.Size = new Size(128, 29);
            btnUpdateBook.TabIndex = 15;
            btnUpdateBook.Text = "Update";
            btnUpdateBook.UseVisualStyleBackColor = false;
            btnUpdateBook.Click += btnUpdateBook_Click;
            // 
            // btnAddBook
            // 
            btnAddBook.BackColor = Color.White;
            btnAddBook.FlatAppearance.BorderColor = Color.Black;
            btnAddBook.FlatAppearance.BorderSize = 2;
            btnAddBook.FlatStyle = FlatStyle.Flat;
            btnAddBook.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnAddBook.Location = new Point(24, 319);
            btnAddBook.Name = "btnAddBook";
            btnAddBook.Size = new Size(128, 29);
            btnAddBook.TabIndex = 14;
            btnAddBook.Text = "Add";
            btnAddBook.UseVisualStyleBackColor = false;
            btnAddBook.Click += btnAddBook_Click;
            // 
            // txtPublication
            // 
            txtPublication.Location = new Point(123, 250);
            txtPublication.Name = "txtPublication";
            txtPublication.Size = new Size(125, 27);
            txtPublication.TabIndex = 13;
            // 
            // txtGenre
            // 
            txtGenre.Location = new Point(123, 212);
            txtGenre.Name = "txtGenre";
            txtGenre.Size = new Size(236, 27);
            txtGenre.TabIndex = 12;
            // 
            // txtISBN
            // 
            txtISBN.Location = new Point(123, 174);
            txtISBN.Name = "txtISBN";
            txtISBN.Size = new Size(236, 27);
            txtISBN.TabIndex = 11;
            // 
            // txtAuthor
            // 
            txtAuthor.Location = new Point(123, 138);
            txtAuthor.Name = "txtAuthor";
            txtAuthor.Size = new Size(236, 27);
            txtAuthor.TabIndex = 10;
            // 
            // txtTitle
            // 
            txtTitle.Location = new Point(123, 96);
            txtTitle.Name = "txtTitle";
            txtTitle.Size = new Size(236, 27);
            txtTitle.TabIndex = 9;
            // 
            // txtBookID
            // 
            txtBookID.Location = new Point(123, 59);
            txtBookID.Name = "txtBookID";
            txtBookID.ReadOnly = true;
            txtBookID.Size = new Size(68, 27);
            txtBookID.TabIndex = 8;
            // 
            // lblPublication
            // 
            lblPublication.AutoSize = true;
            lblPublication.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblPublication.ForeColor = SystemColors.Control;
            lblPublication.Location = new Point(24, 253);
            lblPublication.Name = "lblPublication";
            lblPublication.Size = new Size(91, 20);
            lblPublication.TabIndex = 7;
            lblPublication.Text = "Publication:";
            // 
            // lblGenre
            // 
            lblGenre.AutoSize = true;
            lblGenre.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblGenre.ForeColor = SystemColors.Control;
            lblGenre.Location = new Point(24, 215);
            lblGenre.Name = "lblGenre";
            lblGenre.Size = new Size(55, 20);
            lblGenre.TabIndex = 6;
            lblGenre.Text = "Genre:";
            // 
            // lblISBN
            // 
            lblISBN.AutoSize = true;
            lblISBN.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblISBN.ForeColor = SystemColors.Control;
            lblISBN.Location = new Point(24, 177);
            lblISBN.Name = "lblISBN";
            lblISBN.Size = new Size(48, 20);
            lblISBN.TabIndex = 5;
            lblISBN.Text = "ISBN:";
            // 
            // lblAuthor
            // 
            lblAuthor.AutoSize = true;
            lblAuthor.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblAuthor.ForeColor = SystemColors.Control;
            lblAuthor.Location = new Point(24, 141);
            lblAuthor.Name = "lblAuthor";
            lblAuthor.Size = new Size(64, 20);
            lblAuthor.TabIndex = 4;
            lblAuthor.Text = "Author:";
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblTitle.ForeColor = SystemColors.Control;
            lblTitle.Location = new Point(24, 99);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(44, 20);
            lblTitle.TabIndex = 3;
            lblTitle.Text = "Title:";
            // 
            // lblBookID
            // 
            lblBookID.AutoSize = true;
            lblBookID.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblBookID.ForeColor = SystemColors.Control;
            lblBookID.Location = new Point(24, 62);
            lblBookID.Name = "lblBookID";
            lblBookID.Size = new Size(69, 20);
            lblBookID.TabIndex = 2;
            lblBookID.Text = "Book ID:";
            // 
            // pnlBookCopies
            // 
            pnlBookCopies.AutoSize = true;
            pnlBookCopies.BackColor = Color.FromArgb(22, 89, 129);
            pnlBookCopies.BorderStyle = BorderStyle.FixedSingle;
            pnlBookCopies.Controls.Add(btnClearCopy);
            pnlBookCopies.Controls.Add(btnDeleteCopy);
            pnlBookCopies.Controls.Add(btnUpdateCopy);
            pnlBookCopies.Controls.Add(btnAddCopy);
            pnlBookCopies.Controls.Add(cmbStatus);
            pnlBookCopies.Controls.Add(txtCopyNumber);
            pnlBookCopies.Controls.Add(txtBookCopyID);
            pnlBookCopies.Controls.Add(lblStatus);
            pnlBookCopies.Controls.Add(lblCopyNumber);
            pnlBookCopies.Controls.Add(lblCopyID);
            pnlBookCopies.Controls.Add(lblBookCopies);
            pnlBookCopies.ForeColor = SystemColors.ActiveCaptionText;
            pnlBookCopies.Location = new Point(404, 61);
            pnlBookCopies.Name = "pnlBookCopies";
            pnlBookCopies.Size = new Size(384, 407);
            pnlBookCopies.TabIndex = 2;
            // 
            // btnClearCopy
            // 
            btnClearCopy.BackColor = Color.White;
            btnClearCopy.FlatAppearance.BorderColor = Color.Black;
            btnClearCopy.FlatAppearance.BorderSize = 2;
            btnClearCopy.FlatStyle = FlatStyle.Flat;
            btnClearCopy.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnClearCopy.Location = new Point(228, 354);
            btnClearCopy.Name = "btnClearCopy";
            btnClearCopy.Size = new Size(128, 29);
            btnClearCopy.TabIndex = 29;
            btnClearCopy.Text = "Clear";
            btnClearCopy.UseVisualStyleBackColor = false;
            btnClearCopy.Click += btnClearCopy_Click;
            // 
            // btnDeleteCopy
            // 
            btnDeleteCopy.BackColor = Color.White;
            btnDeleteCopy.FlatAppearance.BorderColor = Color.Black;
            btnDeleteCopy.FlatAppearance.BorderSize = 2;
            btnDeleteCopy.FlatStyle = FlatStyle.Flat;
            btnDeleteCopy.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnDeleteCopy.Location = new Point(52, 354);
            btnDeleteCopy.Name = "btnDeleteCopy";
            btnDeleteCopy.Size = new Size(128, 29);
            btnDeleteCopy.TabIndex = 28;
            btnDeleteCopy.Text = "Delete";
            btnDeleteCopy.UseVisualStyleBackColor = false;
            btnDeleteCopy.Click += btnDeleteCopy_Click;
            // 
            // btnUpdateCopy
            // 
            btnUpdateCopy.BackColor = Color.White;
            btnUpdateCopy.FlatAppearance.BorderColor = Color.Black;
            btnUpdateCopy.FlatAppearance.BorderSize = 2;
            btnUpdateCopy.FlatStyle = FlatStyle.Flat;
            btnUpdateCopy.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnUpdateCopy.Location = new Point(228, 319);
            btnUpdateCopy.Name = "btnUpdateCopy";
            btnUpdateCopy.Size = new Size(128, 29);
            btnUpdateCopy.TabIndex = 27;
            btnUpdateCopy.Text = "Update";
            btnUpdateCopy.UseVisualStyleBackColor = false;
            btnUpdateCopy.Click += btnUpdateCopy_Click;
            // 
            // btnAddCopy
            // 
            btnAddCopy.BackColor = Color.White;
            btnAddCopy.FlatAppearance.BorderColor = Color.Black;
            btnAddCopy.FlatAppearance.BorderSize = 2;
            btnAddCopy.FlatStyle = FlatStyle.Flat;
            btnAddCopy.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnAddCopy.Location = new Point(52, 319);
            btnAddCopy.Name = "btnAddCopy";
            btnAddCopy.Size = new Size(128, 29);
            btnAddCopy.TabIndex = 26;
            btnAddCopy.Text = "Add Copy";
            btnAddCopy.UseVisualStyleBackColor = false;
            btnAddCopy.Click += btnAddCopy_Click;
            // 
            // cmbStatus
            // 
            cmbStatus.FormattingEnabled = true;
            cmbStatus.Items.AddRange(new object[] { "Available", "On Loan", "Lost", "Damaged" });
            cmbStatus.Location = new Point(187, 177);
            cmbStatus.Name = "cmbStatus";
            cmbStatus.Size = new Size(188, 28);
            cmbStatus.TabIndex = 25;
            // 
            // txtCopyNumber
            // 
            txtCopyNumber.Location = new Point(187, 141);
            txtCopyNumber.Name = "txtCopyNumber";
            txtCopyNumber.Size = new Size(52, 27);
            txtCopyNumber.TabIndex = 24;
            // 
            // txtBookCopyID
            // 
            txtBookCopyID.Location = new Point(187, 96);
            txtBookCopyID.Name = "txtBookCopyID";
            txtBookCopyID.ReadOnly = true;
            txtBookCopyID.Size = new Size(84, 27);
            txtBookCopyID.TabIndex = 23;
            // 
            // lblStatus
            // 
            lblStatus.AutoSize = true;
            lblStatus.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblStatus.ForeColor = SystemColors.Control;
            lblStatus.Location = new Point(52, 177);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(57, 20);
            lblStatus.TabIndex = 22;
            lblStatus.Text = "Status:";
            // 
            // lblCopyNumber
            // 
            lblCopyNumber.AutoSize = true;
            lblCopyNumber.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblCopyNumber.ForeColor = SystemColors.Control;
            lblCopyNumber.Location = new Point(52, 141);
            lblCopyNumber.Name = "lblCopyNumber";
            lblCopyNumber.Size = new Size(111, 20);
            lblCopyNumber.TabIndex = 21;
            lblCopyNumber.Text = "Copy Number:";
            // 
            // lblCopyID
            // 
            lblCopyID.AutoSize = true;
            lblCopyID.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblCopyID.ForeColor = SystemColors.Control;
            lblCopyID.Location = new Point(52, 99);
            lblCopyID.Name = "lblCopyID";
            lblCopyID.Size = new Size(68, 20);
            lblCopyID.TabIndex = 20;
            lblCopyID.Text = "Copy ID:";
            // 
            // lblBookCopies
            // 
            lblBookCopies.AutoSize = true;
            lblBookCopies.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblBookCopies.ForeColor = SystemColors.ControlLightLight;
            lblBookCopies.Location = new Point(147, 18);
            lblBookCopies.Name = "lblBookCopies";
            lblBookCopies.Size = new Size(105, 20);
            lblBookCopies.TabIndex = 19;
            lblBookCopies.Text = "BOOK COPIES";
            // 
            // panel2
            // 
            panel2.BackColor = Color.FromArgb(22, 89, 129);
            panel2.BorderStyle = BorderStyle.FixedSingle;
            panel2.Controls.Add(btnShowAll);
            panel2.Controls.Add(btnSearch);
            panel2.Controls.Add(txtSearch);
            panel2.Controls.Add(lblSearch);
            panel2.Location = new Point(12, 474);
            panel2.Name = "panel2";
            panel2.Size = new Size(776, 55);
            panel2.TabIndex = 3;
            // 
            // btnShowAll
            // 
            btnShowAll.BackColor = Color.White;
            btnShowAll.FlatAppearance.BorderColor = Color.Black;
            btnShowAll.FlatAppearance.BorderSize = 2;
            btnShowAll.FlatStyle = FlatStyle.Flat;
            btnShowAll.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnShowAll.Location = new Point(620, 13);
            btnShowAll.Name = "btnShowAll";
            btnShowAll.Size = new Size(128, 29);
            btnShowAll.TabIndex = 3;
            btnShowAll.Text = "Show All";
            btnShowAll.UseVisualStyleBackColor = false;
            btnShowAll.Click += btnShowAll_Click;
            // 
            // btnSearch
            // 
            btnSearch.BackColor = Color.White;
            btnSearch.FlatAppearance.BorderColor = Color.Black;
            btnSearch.FlatAppearance.BorderSize = 2;
            btnSearch.FlatStyle = FlatStyle.Flat;
            btnSearch.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnSearch.Location = new Point(468, 13);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(128, 29);
            btnSearch.TabIndex = 2;
            btnSearch.Text = "Search";
            btnSearch.UseVisualStyleBackColor = false;
            btnSearch.Click += btnSearch_Click;
            // 
            // txtSearch
            // 
            txtSearch.Location = new Point(99, 14);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(335, 27);
            txtSearch.TabIndex = 1;
            // 
            // lblSearch
            // 
            lblSearch.AutoSize = true;
            lblSearch.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblSearch.ForeColor = SystemColors.Control;
            lblSearch.Location = new Point(24, 17);
            lblSearch.Name = "lblSearch";
            lblSearch.Size = new Size(59, 20);
            lblSearch.TabIndex = 0;
            lblSearch.Text = "Search:";
            // 
            // panel3
            // 
            panel3.BackColor = Color.FromArgb(22, 89, 129);
            panel3.BorderStyle = BorderStyle.FixedSingle;
            panel3.Controls.Add(dvgBookCopies);
            panel3.Controls.Add(lblBookCopiesRecord);
            panel3.Controls.Add(dgvBooks);
            panel3.Controls.Add(lblBookRecord);
            panel3.Location = new Point(12, 535);
            panel3.Name = "panel3";
            panel3.Size = new Size(776, 454);
            panel3.TabIndex = 4;
            // 
            // dvgBookCopies
            // 
            dvgBookCopies.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dvgBookCopies.Location = new Point(13, 267);
            dvgBookCopies.Name = "dvgBookCopies";
            dvgBookCopies.RowHeadersWidth = 51;
            dvgBookCopies.Size = new Size(747, 176);
            dvgBookCopies.TabIndex = 3;
            dvgBookCopies.CellClick += dvgBookCopies_CellClick;
            // 
            // lblBookCopiesRecord
            // 
            lblBookCopiesRecord.AutoSize = true;
            lblBookCopiesRecord.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblBookCopiesRecord.ForeColor = SystemColors.ControlLightLight;
            lblBookCopiesRecord.Location = new Point(13, 244);
            lblBookCopiesRecord.Name = "lblBookCopiesRecord";
            lblBookCopiesRecord.Size = new Size(95, 20);
            lblBookCopiesRecord.TabIndex = 2;
            lblBookCopiesRecord.Text = "Book Copies";
            // 
            // dgvBooks
            // 
            dgvBooks.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvBooks.Location = new Point(13, 41);
            dgvBooks.Name = "dgvBooks";
            dgvBooks.RowHeadersWidth = 51;
            dgvBooks.Size = new Size(747, 188);
            dgvBooks.TabIndex = 1;
            dgvBooks.CellClick += dgvBooks_CellClick;
            // 
            // lblBookRecord
            // 
            lblBookRecord.AutoSize = true;
            lblBookRecord.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblBookRecord.ForeColor = SystemColors.ControlLightLight;
            lblBookRecord.Location = new Point(13, 15);
            lblBookRecord.Name = "lblBookRecord";
            lblBookRecord.Size = new Size(98, 20);
            lblBookRecord.TabIndex = 0;
            lblBookRecord.Text = "Book Record";
            // 
            // pictureBox1
            // 
            pictureBox1.Dock = DockStyle.Fill;
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(0, 0);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(800, 994);
            pictureBox1.SizeMode = PictureBoxSizeMode.CenterImage;
            pictureBox1.TabIndex = 19;
            pictureBox1.TabStop = false;
            // 
            // BookForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 994);
            Controls.Add(panel3);
            Controls.Add(panel2);
            Controls.Add(pnlBookCopies);
            Controls.Add(pnlBookDetails);
            Controls.Add(pnlHeader);
            Controls.Add(pictureBox1);
            Name = "BookForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "BookForm";
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            pnlBookDetails.ResumeLayout(false);
            pnlBookDetails.PerformLayout();
            pnlBookCopies.ResumeLayout(false);
            pnlBookCopies.PerformLayout();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dvgBookCopies).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvBooks).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel pnlHeader;
        private Label lblBookForm;
        private Panel pnlBookDetails;
        private Label lblPublication;
        private Label lblGenre;
        private Label lblISBN;
        private Label lblAuthor;
        private Label lblTitle;
        private Label lblBookID;
        private TextBox txtPublication;
        private TextBox txtGenre;
        private TextBox txtISBN;
        private TextBox txtAuthor;
        private TextBox txtTitle;
        private TextBox txtBookID;
        private Button btnClearBook;
        private Button btnDeleteBook;
        private Button btnUpdateBook;
        private Button btnAddBook;
        private Panel pnlBookCopies;
        private Label lblBookDetails;
        private Label lblBookCopies;
        private Label lblStatus;
        private Label lblCopyNumber;
        private Label lblCopyID;
        private TextBox txtCopyNumber;
        private TextBox txtBookCopyID;
        private ComboBox cmbStatus;
        private Button btnClearCopy;
        private Button btnDeleteCopy;
        private Button btnUpdateCopy;
        private Button btnAddCopy;
        private Panel panel2;
        private Button btnShowAll;
        private Button btnSearch;
        private TextBox txtSearch;
        private Label lblSearch;
        private Panel panel3;
        private Label lblBookRecord;
        private DataGridView dgvBooks;
        private Label lblBookCopiesRecord;
        private DataGridView dvgBookCopies;
        private PictureBox pictureBox1;
    }
}