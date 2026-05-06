namespace BooksIoWf2026.Windows
{
    partial class frmPrincipal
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
            btnAuthors = new Button();
            btnPublishers = new Button();
            btnBooks = new Button();
            btnLogout = new Button();
            SuspendLayout();
            // 
            // btnAuthors
            // 
            btnAuthors.Location = new Point(43, 39);
            btnAuthors.Name = "btnAuthors";
            btnAuthors.Size = new Size(101, 67);
            btnAuthors.TabIndex = 0;
            btnAuthors.Text = "Authors";
            btnAuthors.UseVisualStyleBackColor = true;
            // 
            // btnPublishers
            // 
            btnPublishers.Location = new Point(160, 39);
            btnPublishers.Name = "btnPublishers";
            btnPublishers.Size = new Size(101, 67);
            btnPublishers.TabIndex = 0;
            btnPublishers.Text = "Publishers";
            btnPublishers.UseVisualStyleBackColor = true;
            // 
            // btnBooks
            // 
            btnBooks.Location = new Point(43, 124);
            btnBooks.Name = "btnBooks";
            btnBooks.Size = new Size(218, 67);
            btnBooks.TabIndex = 0;
            btnBooks.Text = "Books";
            btnBooks.UseVisualStyleBackColor = true;
            // 
            // btnLogout
            // 
            btnLogout.Location = new Point(532, 265);
            btnLogout.Name = "btnLogout";
            btnLogout.Size = new Size(75, 56);
            btnLogout.TabIndex = 1;
            btnLogout.Text = "Logout";
            btnLogout.UseVisualStyleBackColor = true;
            // 
            // frmPrincipal
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(633, 348);
            Controls.Add(btnLogout);
            Controls.Add(btnBooks);
            Controls.Add(btnPublishers);
            Controls.Add(btnAuthors);
            Name = "frmPrincipal";
            Text = "frmPrincipal";
            ResumeLayout(false);
        }

        #endregion

        private Button btnAuthors;
        private Button btnPublishers;
        private Button btnBooks;
        private Button btnLogout;
    }
}