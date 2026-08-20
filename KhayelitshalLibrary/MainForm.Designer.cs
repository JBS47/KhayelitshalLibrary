namespace KhayelitshalLibrary
{
    partial class MainForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainForm));
            pnlHeader = new Panel();
            lblTitle = new Label();
            lblSubtitle = new Label();
            btnMembers = new Button();
            btnBooks = new Button();
            btnLoans = new Button();
            btnReports = new Button();
            btnExit = new Button();
            pictureBox1 = new PictureBox();
            lblDetails = new Label();
            pnlHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // pnlHeader
            // 
            pnlHeader.BackColor = Color.FromArgb(8, 22, 74);
            pnlHeader.BorderStyle = BorderStyle.FixedSingle;
            pnlHeader.Controls.Add(lblDetails);
            pnlHeader.Controls.Add(lblTitle);
            pnlHeader.Controls.Add(lblSubtitle);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.ForeColor = SystemColors.ControlLightLight;
            pnlHeader.Location = new Point(0, 0);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(800, 90);
            pnlHeader.TabIndex = 0;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblTitle.Location = new Point(181, 8);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(438, 32);
            lblTitle.TabIndex = 1;
            lblTitle.Text = "KHAYELITSHA COMMUNITY LIBRARY";
            // 
            // lblSubtitle
            // 
            lblSubtitle.AutoSize = true;
            lblSubtitle.Location = new Point(12, 49);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Size = new Size(197, 20);
            lblSubtitle.TabIndex = 2;
            lblSubtitle.Text = "Library Management System";
            // 
            // btnMembers
            // 
            btnMembers.BackColor = Color.FromArgb(85, 90, 145);
            btnMembers.FlatAppearance.BorderColor = Color.Black;
            btnMembers.FlatAppearance.BorderSize = 2;
            btnMembers.FlatStyle = FlatStyle.Flat;
            btnMembers.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnMembers.ForeColor = SystemColors.Control;
            btnMembers.Location = new Point(135, 130);
            btnMembers.Name = "btnMembers";
            btnMembers.Size = new Size(206, 75);
            btnMembers.TabIndex = 4;
            btnMembers.Text = "Members";
            btnMembers.UseVisualStyleBackColor = false;
            btnMembers.Click += btnMembers_Click;
            // 
            // btnBooks
            // 
            btnBooks.BackColor = Color.FromArgb(85, 90, 145);
            btnBooks.FlatAppearance.BorderColor = Color.Black;
            btnBooks.FlatAppearance.BorderSize = 2;
            btnBooks.FlatStyle = FlatStyle.Flat;
            btnBooks.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnBooks.ForeColor = SystemColors.Control;
            btnBooks.Location = new Point(417, 130);
            btnBooks.Name = "btnBooks";
            btnBooks.Size = new Size(206, 75);
            btnBooks.TabIndex = 5;
            btnBooks.Text = "Books";
            btnBooks.UseVisualStyleBackColor = false;
            btnBooks.Click += btnBooks_Click;
            // 
            // btnLoans
            // 
            btnLoans.BackColor = Color.FromArgb(85, 90, 145);
            btnLoans.FlatAppearance.BorderColor = Color.Black;
            btnLoans.FlatAppearance.BorderSize = 2;
            btnLoans.FlatStyle = FlatStyle.Flat;
            btnLoans.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnLoans.ForeColor = SystemColors.Control;
            btnLoans.Location = new Point(135, 266);
            btnLoans.Name = "btnLoans";
            btnLoans.Size = new Size(206, 75);
            btnLoans.TabIndex = 6;
            btnLoans.Text = "Loans  / Returns";
            btnLoans.UseVisualStyleBackColor = false;
            btnLoans.Click += btnLoans_Click;
            // 
            // btnReports
            // 
            btnReports.BackColor = Color.FromArgb(85, 90, 145);
            btnReports.FlatAppearance.BorderColor = Color.Black;
            btnReports.FlatAppearance.BorderSize = 2;
            btnReports.FlatStyle = FlatStyle.Flat;
            btnReports.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnReports.ForeColor = SystemColors.Control;
            btnReports.Location = new Point(417, 266);
            btnReports.Name = "btnReports";
            btnReports.Size = new Size(206, 75);
            btnReports.TabIndex = 7;
            btnReports.Text = "Reports";
            btnReports.UseVisualStyleBackColor = false;
            btnReports.Click += btnReports_Click;
            // 
            // btnExit
            // 
            btnExit.BackColor = Color.FromArgb(11, 38, 138);
            btnExit.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnExit.ForeColor = SystemColors.Control;
            btnExit.Location = new Point(287, 379);
            btnExit.Name = "btnExit";
            btnExit.Size = new Size(180, 29);
            btnExit.TabIndex = 8;
            btnExit.Text = "Exit";
            btnExit.UseVisualStyleBackColor = false;
            btnExit.Click += btnExit_Click;
            // 
            // pictureBox1
            // 
            pictureBox1.Dock = DockStyle.Fill;
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(0, 0);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(800, 450);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 9;
            pictureBox1.TabStop = false;
            // 
            // lblDetails
            // 
            lblDetails.AutoSize = true;
            lblDetails.Location = new Point(593, 49);
            lblDetails.Name = "lblDetails";
            lblDetails.Size = new Size(194, 20);
            lblDetails.TabIndex = 10;
            lblDetails.Text = "Sebastian van Zyl - 2023031";
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnExit);
            Controls.Add(btnReports);
            Controls.Add(btnLoans);
            Controls.Add(btnBooks);
            Controls.Add(btnMembers);
            Controls.Add(pnlHeader);
            Controls.Add(pictureBox1);
            Name = "MainForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "MainForm";
            Load += MainForm_Load;
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlHeader;
        private Label lblTitle;
        private Label lblSubtitle;
        private Button btnMembers;
        private Button btnBooks;
        private Button btnLoans;
        private Button btnReports;
        private Button btnExit;
        private PictureBox pictureBox1;
        private Label lblDetails;
    }
}
