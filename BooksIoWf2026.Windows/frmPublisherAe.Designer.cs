namespace BooksIoWf2026.Windows
{
    partial class frmPublisherAe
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
            btnCancelar = new Button();
            btnOK = new Button();
            txtCountry = new TextBox();
            label2 = new Label();
            txtPublisherName = new TextBox();
            label1 = new Label();
            label3 = new Label();
            label4 = new Label();
            txtEmail = new TextBox();
            dtpFounded = new DateTimePicker();
            chkIsActive = new CheckBox();
            SuspendLayout();
            // 
            // btnCancelar
            // 
            btnCancelar.Image = Properties.Resources.cancel_24px;
            btnCancelar.Location = new Point(447, 211);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(75, 58);
            btnCancelar.TabIndex = 7;
            btnCancelar.Text = "Cancel";
            btnCancelar.TextImageRelation = TextImageRelation.ImageAboveText;
            btnCancelar.UseVisualStyleBackColor = true;
            // 
            // btnOK
            // 
            btnOK.Image = Properties.Resources.ok_24px;
            btnOK.Location = new Point(52, 211);
            btnOK.Name = "btnOK";
            btnOK.Size = new Size(75, 58);
            btnOK.TabIndex = 8;
            btnOK.Text = "OK";
            btnOK.TextImageRelation = TextImageRelation.ImageAboveText;
            btnOK.UseVisualStyleBackColor = true;
            // 
            // txtCountry
            // 
            txtCountry.Location = new Point(147, 67);
            txtCountry.Name = "txtCountry";
            txtCountry.Size = new Size(254, 23);
            txtCountry.TabIndex = 5;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(47, 70);
            label2.Name = "label2";
            label2.Size = new Size(53, 15);
            label2.TabIndex = 3;
            label2.Text = "Country:";
            // 
            // txtPublisherName
            // 
            txtPublisherName.Location = new Point(147, 38);
            txtPublisherName.Name = "txtPublisherName";
            txtPublisherName.Size = new Size(254, 23);
            txtPublisherName.TabIndex = 6;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(47, 41);
            label1.Name = "label1";
            label1.Size = new Size(94, 15);
            label1.TabIndex = 4;
            label1.Text = "Publisher Name:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(47, 99);
            label3.Name = "label3";
            label3.Size = new Size(57, 15);
            label3.TabIndex = 3;
            label3.Text = "Founded:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(47, 128);
            label4.Name = "label4";
            label4.Size = new Size(39, 15);
            label4.TabIndex = 3;
            label4.Text = "Email:";
            // 
            // txtEmail
            // 
            txtEmail.Location = new Point(147, 125);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(375, 23);
            txtEmail.TabIndex = 5;
            // 
            // dtpFounded
            // 
            dtpFounded.Format = DateTimePickerFormat.Short;
            dtpFounded.Location = new Point(147, 96);
            dtpFounded.Name = "dtpFounded";
            dtpFounded.Size = new Size(113, 23);
            dtpFounded.TabIndex = 9;
            // 
            // chkIsActive
            // 
            chkIsActive.AutoSize = true;
            chkIsActive.Location = new Point(49, 163);
            chkIsActive.Name = "chkIsActive";
            chkIsActive.Size = new Size(75, 19);
            chkIsActive.TabIndex = 10;
            chkIsActive.Text = "Is Active?";
            chkIsActive.UseVisualStyleBackColor = true;
            // 
            // frmPublisherAe
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(564, 291);
            Controls.Add(chkIsActive);
            Controls.Add(dtpFounded);
            Controls.Add(btnCancelar);
            Controls.Add(btnOK);
            Controls.Add(txtEmail);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(txtCountry);
            Controls.Add(label2);
            Controls.Add(txtPublisherName);
            Controls.Add(label1);
            MaximumSize = new Size(580, 330);
            MinimumSize = new Size(580, 330);
            Name = "frmPublisherAe";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "frmPublisherAe";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnCancelar;
        private Button btnOK;
        private TextBox txtCountry;
        private Label label2;
        private TextBox txtPublisherName;
        private Label label1;
        private Label label3;
        private Label label4;
        private TextBox txtEmail;
        private DateTimePicker dtpFounded;
        private CheckBox chkIsActive;
    }
}