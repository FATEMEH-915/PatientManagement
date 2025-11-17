namespace PatientManagement
{
    partial class Form1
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
            this.listBoxPatients = new System.Windows.Forms.ListBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.listBoxAppointments = new System.Windows.Forms.ListBox();
            this.txtDate = new System.Windows.Forms.Label();
            this.txtTime = new System.Windows.Forms.Label();
            this.panelAppointment = new System.Windows.Forms.Panel();
            this.txtAppointmentTime = new Guna.UI2.WinForms.Guna2TextBox();
            this.txtAppointmentDate = new Guna.UI2.WinForms.Guna2TextBox();
            this.btnSaveAppointment = new Guna.UI2.WinForms.Guna2GradientButton();
            this.panelPatient = new System.Windows.Forms.Panel();
            this.btnEditPatient = new Guna.UI2.WinForms.Guna2GradientButton();
            this.btnSaveChanges = new Guna.UI2.WinForms.Guna2GradientButton();
            this.btnCancel = new Guna.UI2.WinForms.Guna2GradientButton();
            this.btnAddPatient = new Guna.UI2.WinForms.Guna2GradientButton();
            this.btnDelete = new Guna.UI2.WinForms.Guna2GradientButton();
            this.txtPatientCode = new Guna.UI2.WinForms.Guna2TextBox();
            this.txtPhoneNumber = new Guna.UI2.WinForms.Guna2TextBox();
            this.txtPatientName = new Guna.UI2.WinForms.Guna2TextBox();
            this.btnCreateAppointment = new Guna.UI2.WinForms.Guna2GradientButton();
            this.btnShowPatientPanel = new Guna.UI2.WinForms.Guna2GradientButton();
            this.panel1 = new System.Windows.Forms.Panel();
            this.panelAppointment.SuspendLayout();
            this.panelPatient.SuspendLayout();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // listBoxPatients
            // 
            this.listBoxPatients.Font = new System.Drawing.Font("B Nazanin", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(178)));
            this.listBoxPatients.FormattingEnabled = true;
            this.listBoxPatients.ItemHeight = 29;
            this.listBoxPatients.Location = new System.Drawing.Point(20, 18);
            this.listBoxPatients.Name = "listBoxPatients";
            this.listBoxPatients.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.listBoxPatients.Size = new System.Drawing.Size(210, 526);
            this.listBoxPatients.TabIndex = 1;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.label1.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.label1.Location = new System.Drawing.Point(417, 18);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(79, 25);
            this.label1.TabIndex = 3;
            this.label1.Text = ":نام بیمار";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.label2.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.label2.Location = new System.Drawing.Point(396, 103);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(110, 25);
            this.label2.TabIndex = 6;
            this.label2.Text = ":شماره تماس";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.label3.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.label3.Location = new System.Drawing.Point(422, 189);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(75, 25);
            this.label3.TabIndex = 7;
            this.label3.Text = ":کد بیمار";
            // 
            // listBoxAppointments
            // 
            this.listBoxAppointments.FormattingEnabled = true;
            this.listBoxAppointments.ItemHeight = 20;
            this.listBoxAppointments.Location = new System.Drawing.Point(28, 168);
            this.listBoxAppointments.Name = "listBoxAppointments";
            this.listBoxAppointments.Size = new System.Drawing.Size(306, 384);
            this.listBoxAppointments.TabIndex = 13;
            // 
            // txtDate
            // 
            this.txtDate.AutoSize = true;
            this.txtDate.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtDate.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.txtDate.Location = new System.Drawing.Point(258, 18);
            this.txtDate.Name = "txtDate";
            this.txtDate.Size = new System.Drawing.Size(54, 25);
            this.txtDate.TabIndex = 16;
            this.txtDate.Text = ":تاریخ";
            // 
            // txtTime
            // 
            this.txtTime.AutoSize = true;
            this.txtTime.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtTime.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.txtTime.Location = new System.Drawing.Point(248, 65);
            this.txtTime.Name = "txtTime";
            this.txtTime.Size = new System.Drawing.Size(64, 25);
            this.txtTime.TabIndex = 17;
            this.txtTime.Text = ":ساعت";
            // 
            // panelAppointment
            // 
            this.panelAppointment.Controls.Add(this.txtAppointmentTime);
            this.panelAppointment.Controls.Add(this.txtAppointmentDate);
            this.panelAppointment.Controls.Add(this.btnSaveAppointment);
            this.panelAppointment.Controls.Add(this.listBoxAppointments);
            this.panelAppointment.Controls.Add(this.txtTime);
            this.panelAppointment.Controls.Add(this.txtDate);
            this.panelAppointment.Location = new System.Drawing.Point(15, 15);
            this.panelAppointment.Name = "panelAppointment";
            this.panelAppointment.Size = new System.Drawing.Size(525, 569);
            this.panelAppointment.TabIndex = 19;
            // 
            // txtAppointmentTime
            // 
            this.txtAppointmentTime.BorderColor = System.Drawing.Color.Black;
            this.txtAppointmentTime.BorderRadius = 7;
            this.txtAppointmentTime.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtAppointmentTime.DefaultText = "";
            this.txtAppointmentTime.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txtAppointmentTime.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txtAppointmentTime.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtAppointmentTime.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtAppointmentTime.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtAppointmentTime.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtAppointmentTime.ForeColor = System.Drawing.Color.Black;
            this.txtAppointmentTime.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtAppointmentTime.Location = new System.Drawing.Point(120, 69);
            this.txtAppointmentTime.Margin = new System.Windows.Forms.Padding(6, 8, 6, 8);
            this.txtAppointmentTime.Name = "txtAppointmentTime";
            this.txtAppointmentTime.PlaceholderText = "";
            this.txtAppointmentTime.SelectedText = "";
            this.txtAppointmentTime.Size = new System.Drawing.Size(120, 38);
            this.txtAppointmentTime.TabIndex = 30;
            this.txtAppointmentTime.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // txtAppointmentDate
            // 
            this.txtAppointmentDate.BorderColor = System.Drawing.Color.Black;
            this.txtAppointmentDate.BorderRadius = 7;
            this.txtAppointmentDate.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtAppointmentDate.DefaultText = "";
            this.txtAppointmentDate.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txtAppointmentDate.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txtAppointmentDate.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtAppointmentDate.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtAppointmentDate.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtAppointmentDate.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtAppointmentDate.ForeColor = System.Drawing.Color.Black;
            this.txtAppointmentDate.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtAppointmentDate.Location = new System.Drawing.Point(120, 18);
            this.txtAppointmentDate.Margin = new System.Windows.Forms.Padding(6, 8, 6, 8);
            this.txtAppointmentDate.Name = "txtAppointmentDate";
            this.txtAppointmentDate.PlaceholderText = "";
            this.txtAppointmentDate.SelectedText = "";
            this.txtAppointmentDate.Size = new System.Drawing.Size(120, 40);
            this.txtAppointmentDate.TabIndex = 29;
            this.txtAppointmentDate.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // btnSaveAppointment
            // 
            this.btnSaveAppointment.BorderRadius = 7;
            this.btnSaveAppointment.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnSaveAppointment.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnSaveAppointment.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnSaveAppointment.DisabledState.FillColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnSaveAppointment.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnSaveAppointment.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(137)))), ((int)(((byte)(26)))));
            this.btnSaveAppointment.FillColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(92)))), ((int)(((byte)(180)))), ((int)(((byte)(102)))));
            this.btnSaveAppointment.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSaveAppointment.ForeColor = System.Drawing.Color.White;
            this.btnSaveAppointment.Location = new System.Drawing.Point(120, 115);
            this.btnSaveAppointment.Name = "btnSaveAppointment";
            this.btnSaveAppointment.Size = new System.Drawing.Size(189, 34);
            this.btnSaveAppointment.TabIndex = 24;
            this.btnSaveAppointment.Text = "ثبت ";
            // 
            // panelPatient
            // 
            this.panelPatient.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.panelPatient.Controls.Add(this.btnEditPatient);
            this.panelPatient.Controls.Add(this.btnSaveChanges);
            this.panelPatient.Controls.Add(this.btnCancel);
            this.panelPatient.Controls.Add(this.btnAddPatient);
            this.panelPatient.Controls.Add(this.btnDelete);
            this.panelPatient.Controls.Add(this.txtPatientCode);
            this.panelPatient.Controls.Add(this.txtPhoneNumber);
            this.panelPatient.Controls.Add(this.txtPatientName);
            this.panelPatient.Controls.Add(this.label1);
            this.panelPatient.Controls.Add(this.label2);
            this.panelPatient.Controls.Add(this.listBoxPatients);
            this.panelPatient.Controls.Add(this.label3);
            this.panelPatient.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.panelPatient.Location = new System.Drawing.Point(15, 15);
            this.panelPatient.Name = "panelPatient";
            this.panelPatient.Size = new System.Drawing.Size(525, 569);
            this.panelPatient.TabIndex = 20;
            // 
            // btnEditPatient
            // 
            this.btnEditPatient.BorderRadius = 7;
            this.btnEditPatient.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnEditPatient.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnEditPatient.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnEditPatient.DisabledState.FillColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnEditPatient.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnEditPatient.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(58)))), ((int)(((byte)(138)))));
            this.btnEditPatient.FillColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(59)))), ((int)(((byte)(130)))), ((int)(((byte)(246)))));
            this.btnEditPatient.Font = new System.Drawing.Font("Segoe UI", 7F);
            this.btnEditPatient.ForeColor = System.Drawing.Color.White;
            this.btnEditPatient.Location = new System.Drawing.Point(262, 383);
            this.btnEditPatient.Name = "btnEditPatient";
            this.btnEditPatient.Size = new System.Drawing.Size(156, 46);
            this.btnEditPatient.TabIndex = 28;
            this.btnEditPatient.Text = "ویرایش اطلاعات";
            // 
            // btnSaveChanges
            // 
            this.btnSaveChanges.BorderRadius = 7;
            this.btnSaveChanges.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnSaveChanges.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnSaveChanges.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnSaveChanges.DisabledState.FillColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnSaveChanges.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnSaveChanges.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(137)))), ((int)(((byte)(26)))));
            this.btnSaveChanges.FillColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(92)))), ((int)(((byte)(180)))), ((int)(((byte)(102)))));
            this.btnSaveChanges.Font = new System.Drawing.Font("Segoe UI", 7F);
            this.btnSaveChanges.ForeColor = System.Drawing.Color.White;
            this.btnSaveChanges.Location = new System.Drawing.Point(262, 502);
            this.btnSaveChanges.Name = "btnSaveChanges";
            this.btnSaveChanges.Size = new System.Drawing.Size(156, 46);
            this.btnSaveChanges.TabIndex = 27;
            this.btnSaveChanges.Text = "ثبت تغییرات";
            // 
            // btnCancel
            // 
            this.btnCancel.BorderRadius = 7;
            this.btnCancel.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnCancel.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnCancel.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnCancel.DisabledState.FillColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnCancel.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnCancel.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(58)))), ((int)(((byte)(138)))));
            this.btnCancel.FillColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(59)))), ((int)(((byte)(130)))), ((int)(((byte)(246)))));
            this.btnCancel.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCancel.ForeColor = System.Drawing.Color.White;
            this.btnCancel.Location = new System.Drawing.Point(262, 438);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(156, 46);
            this.btnCancel.TabIndex = 26;
            this.btnCancel.Text = "لغو";
            // 
            // btnAddPatient
            // 
            this.btnAddPatient.BorderRadius = 7;
            this.btnAddPatient.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnAddPatient.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnAddPatient.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnAddPatient.DisabledState.FillColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnAddPatient.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnAddPatient.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(137)))), ((int)(((byte)(26)))));
            this.btnAddPatient.FillColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(92)))), ((int)(((byte)(180)))), ((int)(((byte)(102)))));
            this.btnAddPatient.Font = new System.Drawing.Font("Segoe UI", 7F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAddPatient.ForeColor = System.Drawing.Color.White;
            this.btnAddPatient.Location = new System.Drawing.Point(262, 269);
            this.btnAddPatient.Name = "btnAddPatient";
            this.btnAddPatient.Size = new System.Drawing.Size(156, 46);
            this.btnAddPatient.TabIndex = 25;
            this.btnAddPatient.Text = "افزودن بیمار";
            //this.btnAddPatient.Click += new System.EventHandler(this.btnAddPatient_Click);
            // 
            // btnDelete
            // 
            this.btnDelete.BorderRadius = 7;
            this.btnDelete.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnDelete.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnDelete.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnDelete.DisabledState.FillColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnDelete.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnDelete.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(227)))), ((int)(((byte)(11)))), ((int)(((byte)(11)))));
            this.btnDelete.FillColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(78)))), ((int)(((byte)(78)))));
            this.btnDelete.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDelete.ForeColor = System.Drawing.Color.White;
            this.btnDelete.Location = new System.Drawing.Point(262, 331);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(156, 46);
            this.btnDelete.TabIndex = 24;
            this.btnDelete.Text = "حذف بیمار";
            // 
            // txtPatientCode
            // 
            this.txtPatientCode.BorderColor = System.Drawing.Color.Black;
            this.txtPatientCode.BorderRadius = 7;
            this.txtPatientCode.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtPatientCode.DefaultText = "";
            this.txtPatientCode.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txtPatientCode.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txtPatientCode.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtPatientCode.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtPatientCode.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtPatientCode.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtPatientCode.ForeColor = System.Drawing.Color.Black;
            this.txtPatientCode.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtPatientCode.Location = new System.Drawing.Point(240, 218);
            this.txtPatientCode.Margin = new System.Windows.Forms.Padding(6, 8, 6, 8);
            this.txtPatientCode.Name = "txtPatientCode";
            this.txtPatientCode.PlaceholderText = "";
            this.txtPatientCode.SelectedText = "";
            this.txtPatientCode.Size = new System.Drawing.Size(252, 31);
            this.txtPatientCode.TabIndex = 14;
            this.txtPatientCode.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // txtPhoneNumber
            // 
            this.txtPhoneNumber.BorderColor = System.Drawing.Color.Black;
            this.txtPhoneNumber.BorderRadius = 7;
            this.txtPhoneNumber.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtPhoneNumber.DefaultText = "";
            this.txtPhoneNumber.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txtPhoneNumber.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txtPhoneNumber.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtPhoneNumber.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtPhoneNumber.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtPhoneNumber.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtPhoneNumber.ForeColor = System.Drawing.Color.Black;
            this.txtPhoneNumber.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtPhoneNumber.Location = new System.Drawing.Point(240, 134);
            this.txtPhoneNumber.Margin = new System.Windows.Forms.Padding(6, 8, 6, 8);
            this.txtPhoneNumber.Name = "txtPhoneNumber";
            this.txtPhoneNumber.PlaceholderText = "";
            this.txtPhoneNumber.SelectedText = "";
            this.txtPhoneNumber.Size = new System.Drawing.Size(252, 31);
            this.txtPhoneNumber.TabIndex = 13;
            this.txtPhoneNumber.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // txtPatientName
            // 
            this.txtPatientName.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtPatientName.BorderColor = System.Drawing.Color.Black;
            this.txtPatientName.BorderRadius = 7;
            this.txtPatientName.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtPatientName.DefaultText = "";
            this.txtPatientName.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txtPatientName.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txtPatientName.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtPatientName.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtPatientName.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtPatientName.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtPatientName.ForeColor = System.Drawing.Color.Black;
            this.txtPatientName.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtPatientName.Location = new System.Drawing.Point(240, 52);
            this.txtPatientName.Margin = new System.Windows.Forms.Padding(6, 8, 6, 8);
            this.txtPatientName.Name = "txtPatientName";
            this.txtPatientName.PlaceholderText = "";
            this.txtPatientName.SelectedText = "";
            this.txtPatientName.Size = new System.Drawing.Size(252, 31);
            this.txtPatientName.TabIndex = 12;
            this.txtPatientName.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // btnCreateAppointment
            // 
            this.btnCreateAppointment.BorderRadius = 7;
            this.btnCreateAppointment.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnCreateAppointment.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnCreateAppointment.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnCreateAppointment.DisabledState.FillColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnCreateAppointment.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnCreateAppointment.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(58)))), ((int)(((byte)(138)))));
            this.btnCreateAppointment.FillColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(59)))), ((int)(((byte)(130)))), ((int)(((byte)(246)))));
            this.btnCreateAppointment.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCreateAppointment.ForeColor = System.Drawing.Color.White;
            this.btnCreateAppointment.Location = new System.Drawing.Point(3, 231);
            this.btnCreateAppointment.Name = "btnCreateAppointment";
            this.btnCreateAppointment.Size = new System.Drawing.Size(144, 46);
            this.btnCreateAppointment.TabIndex = 22;
            this.btnCreateAppointment.Text = "نوبت";
            // 
            // btnShowPatientPanel
            // 
            this.btnShowPatientPanel.BorderRadius = 7;
            this.btnShowPatientPanel.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnShowPatientPanel.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnShowPatientPanel.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnShowPatientPanel.DisabledState.FillColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnShowPatientPanel.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnShowPatientPanel.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(58)))), ((int)(((byte)(138)))));
            this.btnShowPatientPanel.FillColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(59)))), ((int)(((byte)(130)))), ((int)(((byte)(246)))));
            this.btnShowPatientPanel.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnShowPatientPanel.ForeColor = System.Drawing.Color.White;
            this.btnShowPatientPanel.Location = new System.Drawing.Point(3, 294);
            this.btnShowPatientPanel.Name = "btnShowPatientPanel";
            this.btnShowPatientPanel.Size = new System.Drawing.Size(144, 46);
            this.btnShowPatientPanel.TabIndex = 23;
            this.btnShowPatientPanel.Text = "بیمار";
            // 
            // panel1
            // 
            this.panel1.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.panel1.Controls.Add(this.btnCreateAppointment);
            this.panel1.Controls.Add(this.btnShowPatientPanel);
            this.panel1.Location = new System.Drawing.Point(548, 15);
            this.panel1.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(150, 569);
            this.panel1.TabIndex = 24;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.AliceBlue;
            this.ClientSize = new System.Drawing.Size(717, 605);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.panelPatient);
            this.Controls.Add(this.panelAppointment);
            this.Name = "Form1";
            this.Text = "🏥سامانه نوبت دهی بیماران";
            this.panelAppointment.ResumeLayout(false);
            this.panelAppointment.PerformLayout();
            this.panelPatient.ResumeLayout(false);
            this.panelPatient.PerformLayout();
            this.panel1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.ListBox listBoxPatients;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.ListBox listBoxAppointments;
        private System.Windows.Forms.Label txtDate;
        private System.Windows.Forms.Label txtTime;
        private System.Windows.Forms.Panel panelAppointment;
        private System.Windows.Forms.Panel panelPatient;
        private Guna.UI2.WinForms.Guna2TextBox txtPatientName;
        private Guna.UI2.WinForms.Guna2GradientButton btnCreateAppointment;
        private Guna.UI2.WinForms.Guna2GradientButton btnShowPatientPanel;
        private Guna.UI2.WinForms.Guna2TextBox txtPhoneNumber;
        private Guna.UI2.WinForms.Guna2TextBox txtPatientCode;
        private Guna.UI2.WinForms.Guna2GradientButton btnDelete;
        private Guna.UI2.WinForms.Guna2GradientButton btnCancel;
        private Guna.UI2.WinForms.Guna2GradientButton btnAddPatient;
        private Guna.UI2.WinForms.Guna2GradientButton btnEditPatient;
        private Guna.UI2.WinForms.Guna2GradientButton btnSaveChanges;
        private Guna.UI2.WinForms.Guna2GradientButton btnSaveAppointment;
        private Guna.UI2.WinForms.Guna2TextBox txtAppointmentTime;
        private Guna.UI2.WinForms.Guna2TextBox txtAppointmentDate;
        private System.Windows.Forms.Panel panel1;
    }
}

