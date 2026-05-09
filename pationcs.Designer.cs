namespace Hospital_Project
{
    partial class pationcsForm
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
            this.patientLabel = new System.Windows.Forms.Label();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.AddPatientButton = new Guna.UI2.WinForms.Guna2Button();
            this.EditPatientButton = new Guna.UI2.WinForms.Guna2Button();
            this.RemovePatientButton = new Guna.UI2.WinForms.Guna2Button();
            this.guna2Button3 = new Guna.UI2.WinForms.Guna2Button();
            this.patientdataGridView = new System.Windows.Forms.DataGridView();
            this.NamePatientTextBox = new Guna.UI2.WinForms.Guna2TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.patientAgeTextBox = new Guna.UI2.WinForms.Guna2TextBox();
            this.PhonePatientTextBox = new Guna.UI2.WinForms.Guna2TextBox();
            this.diseasesTextBox = new Guna.UI2.WinForms.Guna2TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.Agelabel = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.CostTextBox = new Guna.UI2.WinForms.Guna2TextBox();
            this.DateTextBox = new Guna.UI2.WinForms.Guna2TextBox();
            this.GenderPatientComboBox = new Guna.UI2.WinForms.Guna2ComboBox();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.patientdataGridView)).BeginInit();
            this.SuspendLayout();
            // 
            // patientLabel
            // 
            this.patientLabel.AutoSize = true;
            this.patientLabel.Font = new System.Drawing.Font("Yu Gothic UI", 48F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.patientLabel.ForeColor = System.Drawing.Color.DodgerBlue;
            this.patientLabel.Location = new System.Drawing.Point(21, 19);
            this.patientLabel.Name = "patientLabel";
            this.patientLabel.Size = new System.Drawing.Size(301, 106);
            this.patientLabel.TabIndex = 1;
            this.patientLabel.Text = "Patient";
            // 
            // pictureBox1
            // 
            this.pictureBox1.Location = new System.Drawing.Point(1110, 12);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(161, 140);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 7;
            this.pictureBox1.TabStop = false;
            // 
            // AddPatientButton
            // 
            this.AddPatientButton.BorderRadius = 20;
            this.AddPatientButton.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.AddPatientButton.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.AddPatientButton.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.AddPatientButton.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.AddPatientButton.Font = new System.Drawing.Font("Yu Gothic UI Semibold", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.AddPatientButton.ForeColor = System.Drawing.Color.White;
            this.AddPatientButton.Location = new System.Drawing.Point(39, 679);
            this.AddPatientButton.Name = "AddPatientButton";
            this.AddPatientButton.Size = new System.Drawing.Size(139, 69);
            this.AddPatientButton.TabIndex = 8;
            this.AddPatientButton.Text = "Add";
            this.AddPatientButton.Click += new System.EventHandler(this.AddPatientButton_Click);
            // 
            // EditPatientButton
            // 
            this.EditPatientButton.BorderRadius = 20;
            this.EditPatientButton.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.EditPatientButton.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.EditPatientButton.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.EditPatientButton.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.EditPatientButton.Font = new System.Drawing.Font("Yu Gothic UI Semibold", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.EditPatientButton.ForeColor = System.Drawing.Color.White;
            this.EditPatientButton.Location = new System.Drawing.Point(232, 679);
            this.EditPatientButton.Name = "EditPatientButton";
            this.EditPatientButton.Size = new System.Drawing.Size(153, 69);
            this.EditPatientButton.TabIndex = 9;
            this.EditPatientButton.Text = "Edit";
            this.EditPatientButton.Click += new System.EventHandler(this.EditPatientButton_Click);
            // 
            // RemovePatientButton
            // 
            this.RemovePatientButton.BorderRadius = 20;
            this.RemovePatientButton.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.RemovePatientButton.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.RemovePatientButton.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.RemovePatientButton.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.RemovePatientButton.Font = new System.Drawing.Font("Yu Gothic UI Semibold", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.RemovePatientButton.ForeColor = System.Drawing.Color.White;
            this.RemovePatientButton.Location = new System.Drawing.Point(457, 679);
            this.RemovePatientButton.Name = "RemovePatientButton";
            this.RemovePatientButton.Size = new System.Drawing.Size(159, 69);
            this.RemovePatientButton.TabIndex = 10;
            this.RemovePatientButton.Text = "Remove";
            this.RemovePatientButton.Click += new System.EventHandler(this.RemovePatientButton_Click);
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
            this.guna2Button3.Location = new System.Drawing.Point(1141, 718);
            this.guna2Button3.Name = "guna2Button3";
            this.guna2Button3.Size = new System.Drawing.Size(130, 58);
            this.guna2Button3.TabIndex = 11;
            this.guna2Button3.Text = "Close";
            this.guna2Button3.Click += new System.EventHandler(this.guna2Button3_Click);
            // 
            // patientdataGridView
            // 
            this.patientdataGridView.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.patientdataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.patientdataGridView.Location = new System.Drawing.Point(30, 298);
            this.patientdataGridView.Name = "patientdataGridView";
            this.patientdataGridView.RowHeadersWidth = 51;
            this.patientdataGridView.RowTemplate.Height = 24;
            this.patientdataGridView.Size = new System.Drawing.Size(1241, 294);
            this.patientdataGridView.TabIndex = 12;
            this.patientdataGridView.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.doctordataGridView_CellContentClick);
            // 
            // NamePatientTextBox
            // 
            this.NamePatientTextBox.BorderRadius = 18;
            this.NamePatientTextBox.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.NamePatientTextBox.DefaultText = "";
            this.NamePatientTextBox.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.NamePatientTextBox.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.NamePatientTextBox.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.NamePatientTextBox.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.NamePatientTextBox.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.NamePatientTextBox.Font = new System.Drawing.Font("Yu Gothic UI Semibold", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.NamePatientTextBox.ForeColor = System.Drawing.Color.Black;
            this.NamePatientTextBox.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.NamePatientTextBox.Location = new System.Drawing.Point(186, 149);
            this.NamePatientTextBox.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.NamePatientTextBox.Name = "NamePatientTextBox";
            this.NamePatientTextBox.PlaceholderText = "";
            this.NamePatientTextBox.SelectedText = "";
            this.NamePatientTextBox.Size = new System.Drawing.Size(136, 32);
            this.NamePatientTextBox.TabIndex = 13;
            this.NamePatientTextBox.TextChanged += new System.EventHandler(this.NamePatientTextBox_TextChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Yu Gothic UI", 13.8F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(65, 149);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(92, 31);
            this.label1.TabIndex = 14;
            this.label1.Text = "Name : ";
            // 
            // patientAgeTextBox
            // 
            this.patientAgeTextBox.BorderRadius = 18;
            this.patientAgeTextBox.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.patientAgeTextBox.DefaultText = "";
            this.patientAgeTextBox.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.patientAgeTextBox.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.patientAgeTextBox.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.patientAgeTextBox.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.patientAgeTextBox.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.patientAgeTextBox.Font = new System.Drawing.Font("Yu Gothic UI Semibold", 10.2F, System.Drawing.FontStyle.Bold);
            this.patientAgeTextBox.ForeColor = System.Drawing.Color.Black;
            this.patientAgeTextBox.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.patientAgeTextBox.Location = new System.Drawing.Point(476, 150);
            this.patientAgeTextBox.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.patientAgeTextBox.Name = "patientAgeTextBox";
            this.patientAgeTextBox.PlaceholderText = "";
            this.patientAgeTextBox.SelectedText = "";
            this.patientAgeTextBox.Size = new System.Drawing.Size(153, 32);
            this.patientAgeTextBox.TabIndex = 15;
            // 
            // PhonePatientTextBox
            // 
            this.PhonePatientTextBox.BorderRadius = 18;
            this.PhonePatientTextBox.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.PhonePatientTextBox.DefaultText = "";
            this.PhonePatientTextBox.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.PhonePatientTextBox.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.PhonePatientTextBox.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.PhonePatientTextBox.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.PhonePatientTextBox.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.PhonePatientTextBox.Font = new System.Drawing.Font("Yu Gothic UI Semibold", 10.2F, System.Drawing.FontStyle.Bold);
            this.PhonePatientTextBox.ForeColor = System.Drawing.Color.Black;
            this.PhonePatientTextBox.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.PhonePatientTextBox.Location = new System.Drawing.Point(747, 151);
            this.PhonePatientTextBox.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.PhonePatientTextBox.Name = "PhonePatientTextBox";
            this.PhonePatientTextBox.PlaceholderText = "";
            this.PhonePatientTextBox.SelectedText = "";
            this.PhonePatientTextBox.Size = new System.Drawing.Size(136, 32);
            this.PhonePatientTextBox.TabIndex = 16;
            // 
            // diseasesTextBox
            // 
            this.diseasesTextBox.BorderRadius = 18;
            this.diseasesTextBox.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.diseasesTextBox.DefaultText = "";
            this.diseasesTextBox.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.diseasesTextBox.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.diseasesTextBox.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.diseasesTextBox.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.diseasesTextBox.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.diseasesTextBox.Font = new System.Drawing.Font("Yu Gothic UI Semibold", 10.2F, System.Drawing.FontStyle.Bold);
            this.diseasesTextBox.ForeColor = System.Drawing.Color.Black;
            this.diseasesTextBox.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.diseasesTextBox.Location = new System.Drawing.Point(493, 223);
            this.diseasesTextBox.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.diseasesTextBox.Name = "diseasesTextBox";
            this.diseasesTextBox.PlaceholderText = "";
            this.diseasesTextBox.SelectedText = "";
            this.diseasesTextBox.Size = new System.Drawing.Size(136, 32);
            this.diseasesTextBox.TabIndex = 18;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Yu Gothic UI", 13.8F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(368, 223);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(119, 31);
            this.label2.TabIndex = 19;
            this.label2.Text = "Diseases : ";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Yu Gothic UI", 13.8F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(65, 222);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(106, 31);
            this.label3.TabIndex = 20;
            this.label3.Text = "Gender : ";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Yu Gothic UI", 13.8F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(646, 151);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(95, 31);
            this.label4.TabIndex = 21;
            this.label4.Text = "Phone : ";
            // 
            // Agelabel
            // 
            this.Agelabel.AutoSize = true;
            this.Agelabel.Font = new System.Drawing.Font("Yu Gothic UI", 13.8F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Agelabel.Location = new System.Drawing.Point(388, 150);
            this.Agelabel.Name = "Agelabel";
            this.Agelabel.Size = new System.Drawing.Size(72, 31);
            this.Agelabel.TabIndex = 22;
            this.Agelabel.Text = "Age : ";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Yu Gothic UI", 13.8F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(649, 224);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(76, 31);
            this.label5.TabIndex = 23;
            this.label5.Text = "Cost : ";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Yu Gothic UI", 13.8F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(899, 225);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(222, 31);
            this.label6.TabIndex = 24;
            this.label6.Text = "Date Of Admission : ";
            // 
            // CostTextBox
            // 
            this.CostTextBox.BorderRadius = 18;
            this.CostTextBox.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.CostTextBox.DefaultText = "";
            this.CostTextBox.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.CostTextBox.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.CostTextBox.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.CostTextBox.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.CostTextBox.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.CostTextBox.Font = new System.Drawing.Font("Yu Gothic UI Semibold", 10.2F, System.Drawing.FontStyle.Bold);
            this.CostTextBox.ForeColor = System.Drawing.Color.Black;
            this.CostTextBox.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.CostTextBox.Location = new System.Drawing.Point(731, 224);
            this.CostTextBox.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.CostTextBox.Name = "CostTextBox";
            this.CostTextBox.PlaceholderText = "";
            this.CostTextBox.SelectedText = "";
            this.CostTextBox.Size = new System.Drawing.Size(152, 32);
            this.CostTextBox.TabIndex = 25;
            // 
            // DateTextBox
            // 
            this.DateTextBox.BorderRadius = 18;
            this.DateTextBox.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.DateTextBox.DefaultText = "";
            this.DateTextBox.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.DateTextBox.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.DateTextBox.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.DateTextBox.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.DateTextBox.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.DateTextBox.Font = new System.Drawing.Font("Yu Gothic UI Semibold", 10.2F, System.Drawing.FontStyle.Bold);
            this.DateTextBox.ForeColor = System.Drawing.Color.Black;
            this.DateTextBox.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.DateTextBox.Location = new System.Drawing.Point(1127, 225);
            this.DateTextBox.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.DateTextBox.Name = "DateTextBox";
            this.DateTextBox.PlaceholderText = "";
            this.DateTextBox.SelectedText = "";
            this.DateTextBox.Size = new System.Drawing.Size(144, 32);
            this.DateTextBox.TabIndex = 26;
            // 
            // GenderPatientComboBox
            // 
            this.GenderPatientComboBox.BackColor = System.Drawing.Color.Transparent;
            this.GenderPatientComboBox.BorderRadius = 20;
            this.GenderPatientComboBox.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.GenderPatientComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.GenderPatientComboBox.FocusedColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.GenderPatientComboBox.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.GenderPatientComboBox.Font = new System.Drawing.Font("Yu Gothic UI Semibold", 10.2F, System.Drawing.FontStyle.Bold);
            this.GenderPatientComboBox.ForeColor = System.Drawing.Color.Black;
            this.GenderPatientComboBox.ItemHeight = 30;
            this.GenderPatientComboBox.Items.AddRange(new object[] {
            "Male",
            "Female"});
            this.GenderPatientComboBox.Location = new System.Drawing.Point(177, 223);
            this.GenderPatientComboBox.Name = "GenderPatientComboBox";
            this.GenderPatientComboBox.Size = new System.Drawing.Size(145, 36);
            this.GenderPatientComboBox.TabIndex = 27;
            // 
            // pationcsForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1283, 788);
            this.Controls.Add(this.GenderPatientComboBox);
            this.Controls.Add(this.DateTextBox);
            this.Controls.Add(this.CostTextBox);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.Agelabel);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.diseasesTextBox);
            this.Controls.Add(this.PhonePatientTextBox);
            this.Controls.Add(this.patientAgeTextBox);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.NamePatientTextBox);
            this.Controls.Add(this.patientdataGridView);
            this.Controls.Add(this.guna2Button3);
            this.Controls.Add(this.RemovePatientButton);
            this.Controls.Add(this.EditPatientButton);
            this.Controls.Add(this.AddPatientButton);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.patientLabel);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "pationcsForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Patient";
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.patientdataGridView)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label patientLabel;
        private System.Windows.Forms.PictureBox pictureBox1;
        private Guna.UI2.WinForms.Guna2Button AddPatientButton;
        private Guna.UI2.WinForms.Guna2Button EditPatientButton;
        private Guna.UI2.WinForms.Guna2Button RemovePatientButton;
        private Guna.UI2.WinForms.Guna2Button guna2Button3;
        private System.Windows.Forms.DataGridView patientdataGridView;
        private Guna.UI2.WinForms.Guna2TextBox NamePatientTextBox;
        private System.Windows.Forms.Label label1;
        private Guna.UI2.WinForms.Guna2TextBox patientAgeTextBox;
        private Guna.UI2.WinForms.Guna2TextBox PhonePatientTextBox;
        private Guna.UI2.WinForms.Guna2TextBox diseasesTextBox;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label Agelabel;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private Guna.UI2.WinForms.Guna2TextBox CostTextBox;
        private Guna.UI2.WinForms.Guna2TextBox DateTextBox;
        private Guna.UI2.WinForms.Guna2ComboBox GenderPatientComboBox;
    }
}