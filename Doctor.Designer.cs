using System.Drawing;

namespace Hospital_Project
{
    partial class Doctor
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
            this.doctorlabel = new System.Windows.Forms.Label();
            this.doctordataGridView = new System.Windows.Forms.DataGridView();
            this.AddDoctroButton = new Guna.UI2.WinForms.Guna2Button();
            this.guna2Button1 = new Guna.UI2.WinForms.Guna2Button();
            this.guna2Button2 = new Guna.UI2.WinForms.Guna2Button();
            this.guna2Button3 = new Guna.UI2.WinForms.Guna2Button();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.DoctorNameTextBox = new Guna.UI2.WinForms.Guna2TextBox();
            this.DoctorPhoneTextBox = new Guna.UI2.WinForms.Guna2TextBox();
            this.DoctorAgeTextBox = new Guna.UI2.WinForms.Guna2TextBox();
            this.SectionComboBox = new Guna.UI2.WinForms.Guna2ComboBox();
            ((System.ComponentModel.ISupportInitialize)(this.doctordataGridView)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // doctorlabel
            // 
            this.doctorlabel.AutoSize = true;
            this.doctorlabel.Font = new System.Drawing.Font("Yu Gothic UI", 48F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.doctorlabel.ForeColor = System.Drawing.Color.DodgerBlue;
            this.doctorlabel.Location = new System.Drawing.Point(14, -2);
            this.doctorlabel.Name = "doctorlabel";
            this.doctorlabel.Size = new System.Drawing.Size(330, 106);
            this.doctorlabel.TabIndex = 0;
            this.doctorlabel.Text = "Doctors";
            // 
            // doctordataGridView
            // 
            this.doctordataGridView.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.doctordataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.doctordataGridView.Location = new System.Drawing.Point(12, 283);
            this.doctordataGridView.Name = "doctordataGridView";
            this.doctordataGridView.RowHeadersWidth = 51;
            this.doctordataGridView.RowTemplate.Height = 24;
            this.doctordataGridView.Size = new System.Drawing.Size(1125, 289);
            this.doctordataGridView.TabIndex = 1;
            this.doctordataGridView.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.doctordataGridView_CellContentClick);
            // 
            // AddDoctroButton
            // 
            this.AddDoctroButton.BorderRadius = 20;
            this.AddDoctroButton.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.AddDoctroButton.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.AddDoctroButton.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.AddDoctroButton.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.AddDoctroButton.Font = new System.Drawing.Font("Yu Gothic UI Semibold", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.AddDoctroButton.ForeColor = System.Drawing.Color.White;
            this.AddDoctroButton.Location = new System.Drawing.Point(32, 607);
            this.AddDoctroButton.Name = "AddDoctroButton";
            this.AddDoctroButton.Size = new System.Drawing.Size(139, 69);
            this.AddDoctroButton.TabIndex = 2;
            this.AddDoctroButton.Text = "Add";
            this.AddDoctroButton.Click += new System.EventHandler(this.AddDoctroButton_Click);
            // 
            // guna2Button1
            // 
            this.guna2Button1.BorderRadius = 20;
            this.guna2Button1.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.guna2Button1.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.guna2Button1.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.guna2Button1.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.guna2Button1.Font = new System.Drawing.Font("Yu Gothic UI Semibold", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.guna2Button1.ForeColor = System.Drawing.Color.White;
            this.guna2Button1.Location = new System.Drawing.Point(398, 607);
            this.guna2Button1.Name = "guna2Button1";
            this.guna2Button1.Size = new System.Drawing.Size(159, 69);
            this.guna2Button1.TabIndex = 3;
            this.guna2Button1.Text = "Remove";
            this.guna2Button1.Click += new System.EventHandler(this.guna2Button1_Click);
            // 
            // guna2Button2
            // 
            this.guna2Button2.BorderRadius = 20;
            this.guna2Button2.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.guna2Button2.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.guna2Button2.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.guna2Button2.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.guna2Button2.Font = new System.Drawing.Font("Yu Gothic UI Semibold", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.guna2Button2.ForeColor = System.Drawing.Color.White;
            this.guna2Button2.Location = new System.Drawing.Point(207, 607);
            this.guna2Button2.Name = "guna2Button2";
            this.guna2Button2.Size = new System.Drawing.Size(153, 69);
            this.guna2Button2.TabIndex = 4;
            this.guna2Button2.Text = "Edit";
            this.guna2Button2.Click += new System.EventHandler(this.guna2Button2_Click);
            // 
            // guna2Button3
            // 
            this.guna2Button3.BorderRadius = 20;
            this.guna2Button3.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.guna2Button3.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.guna2Button3.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.guna2Button3.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.guna2Button3.FillColor = System.Drawing.Color.Red;
            this.guna2Button3.Font = new System.Drawing.Font("Yu Gothic UI Semibold", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.guna2Button3.ForeColor = System.Drawing.Color.White;
            this.guna2Button3.Location = new System.Drawing.Point(1000, 618);
            this.guna2Button3.Name = "guna2Button3";
            this.guna2Button3.Size = new System.Drawing.Size(130, 58);
            this.guna2Button3.TabIndex = 5;
            this.guna2Button3.Text = "Close";
            this.guna2Button3.Click += new System.EventHandler(this.guna2Button3_Click);
            // 
            // pictureBox1\\\\\\\\\\\
            // 
            this.pictureBox1.Image = global::Hospital_Project.Resources.doctor1;
            this.pictureBox1.Location = new System.Drawing.Point(976, 12);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(161, 140);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 6;
            this.pictureBox1.TabStop = false;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Yu Gothic UI", 13.8F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(26, 181);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(92, 31);
            this.label1.TabIndex = 7;
            this.label1.Text = "Name : ";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Yu Gothic", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(294, 190);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(75, 30);
            this.label2.TabIndex = 8;
            this.label2.Text = "Age : ";
            this.label2.Click += new System.EventHandler(this.label2_Click);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Yu Gothic UI", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(563, 187);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(104, 35);
            this.label3.TabIndex = 9;
            this.label3.Text = "Phone : ";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Yu Gothic UI", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(843, 191);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(106, 31);
            this.label4.TabIndex = 10;
            this.label4.Text = "Section : ";
            // 
            // DoctorNameTextBox
            // 
            this.DoctorNameTextBox.BorderRadius = 18;
            this.DoctorNameTextBox.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.DoctorNameTextBox.DefaultText = "";
            this.DoctorNameTextBox.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.DoctorNameTextBox.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.DoctorNameTextBox.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.DoctorNameTextBox.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.DoctorNameTextBox.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.DoctorNameTextBox.Font = new System.Drawing.Font("Yu Gothic UI Semibold", 10.2F, System.Drawing.FontStyle.Bold);
            this.DoctorNameTextBox.ForeColor = System.Drawing.Color.Black;
            this.DoctorNameTextBox.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.DoctorNameTextBox.Location = new System.Drawing.Point(124, 187);
            this.DoctorNameTextBox.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.DoctorNameTextBox.Name = "DoctorNameTextBox";
            this.DoctorNameTextBox.PlaceholderText = "";
            this.DoctorNameTextBox.SelectedText = "";
            this.DoctorNameTextBox.Size = new System.Drawing.Size(136, 32);
            this.DoctorNameTextBox.TabIndex = 11;
            // 
            // DoctorPhoneTextBox
            // 
            this.DoctorPhoneTextBox.BorderRadius = 18;
            this.DoctorPhoneTextBox.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.DoctorPhoneTextBox.DefaultText = "";
            this.DoctorPhoneTextBox.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.DoctorPhoneTextBox.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.DoctorPhoneTextBox.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.DoctorPhoneTextBox.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.DoctorPhoneTextBox.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.DoctorPhoneTextBox.Font = new System.Drawing.Font("Yu Gothic UI Semibold", 10.2F, System.Drawing.FontStyle.Bold);
            this.DoctorPhoneTextBox.ForeColor = System.Drawing.Color.Black;
            this.DoctorPhoneTextBox.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.DoctorPhoneTextBox.Location = new System.Drawing.Point(661, 190);
            this.DoctorPhoneTextBox.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.DoctorPhoneTextBox.Name = "DoctorPhoneTextBox";
            this.DoctorPhoneTextBox.PlaceholderText = "";
            this.DoctorPhoneTextBox.SelectedText = "";
            this.DoctorPhoneTextBox.Size = new System.Drawing.Size(154, 32);
            this.DoctorPhoneTextBox.TabIndex = 13;
            // 
            // DoctorAgeTextBox
            // 
            this.DoctorAgeTextBox.BorderRadius = 18;
            this.DoctorAgeTextBox.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.DoctorAgeTextBox.DefaultText = "";
            this.DoctorAgeTextBox.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.DoctorAgeTextBox.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.DoctorAgeTextBox.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.DoctorAgeTextBox.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.DoctorAgeTextBox.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.DoctorAgeTextBox.Font = new System.Drawing.Font("Yu Gothic UI Semibold", 10.2F, System.Drawing.FontStyle.Bold);
            this.DoctorAgeTextBox.ForeColor = System.Drawing.Color.Black;
            this.DoctorAgeTextBox.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.DoctorAgeTextBox.Location = new System.Drawing.Point(375, 190);
            this.DoctorAgeTextBox.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.DoctorAgeTextBox.Name = "DoctorAgeTextBox";
            this.DoctorAgeTextBox.PlaceholderText = "";
            this.DoctorAgeTextBox.SelectedText = "";
            this.DoctorAgeTextBox.Size = new System.Drawing.Size(154, 32);
            this.DoctorAgeTextBox.TabIndex = 14;
            // 
            // SectionComboBox
            // 
            this.SectionComboBox.BackColor = System.Drawing.Color.Transparent;
            this.SectionComboBox.BorderRadius = 18;
            this.SectionComboBox.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.SectionComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.SectionComboBox.FocusedColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.SectionComboBox.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.SectionComboBox.Font = new System.Drawing.Font("Yu Gothic UI Semibold", 10.2F, System.Drawing.FontStyle.Bold);
            this.SectionComboBox.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.SectionComboBox.ItemHeight = 30;
            this.SectionComboBox.Items.AddRange(new object[] {
            "Heart",
            "Neurosurgery",
            "Psychiatry",
            "ENT ",
            "Orthopedic",
            " Pediatrician"});
            this.SectionComboBox.Location = new System.Drawing.Point(945, 191);
            this.SectionComboBox.Name = "SectionComboBox";
            this.SectionComboBox.Size = new System.Drawing.Size(192, 36);
            this.SectionComboBox.TabIndex = 15;
            // 
            // Doctor
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1149, 705);
            this.Controls.Add(this.SectionComboBox);
            this.Controls.Add(this.DoctorAgeTextBox);
            this.Controls.Add(this.DoctorPhoneTextBox);
            this.Controls.Add(this.DoctorNameTextBox);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.guna2Button3);
            this.Controls.Add(this.guna2Button2);
            this.Controls.Add(this.guna2Button1);
            this.Controls.Add(this.AddDoctroButton);
            this.Controls.Add(this.doctordataGridView);
            this.Controls.Add(this.doctorlabel);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "Doctor";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Doctor";
            this.Load += new System.EventHandler(this.Doctor_Load);
            ((System.ComponentModel.ISupportInitialize)(this.doctordataGridView)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label doctorlabel;
        private System.Windows.Forms.DataGridView doctordataGridView;
        private Guna.UI2.WinForms.Guna2Button AddDoctroButton;
        private Guna.UI2.WinForms.Guna2Button guna2Button1;
        private Guna.UI2.WinForms.Guna2Button guna2Button2;
        private Guna.UI2.WinForms.Guna2Button guna2Button3;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private Guna.UI2.WinForms.Guna2TextBox DoctorNameTextBox;
        private Guna.UI2.WinForms.Guna2TextBox DoctorPhoneTextBox;
        private Guna.UI2.WinForms.Guna2TextBox DoctorAgeTextBox;
        private Guna.UI2.WinForms.Guna2ComboBox SectionComboBox;
    }

    internal class Resources
    {
        internal static Image doctor1;
    }
}