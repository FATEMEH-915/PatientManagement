using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;
using PatientManagmant;

namespace PatientManagement
{
    public partial class Form1 : Form
    {
        private Patient _selectedPatientForEdit;
        private Appointment _selectedAppointment;
        private List<Appointment> _allAppointments = new List<Appointment>();

        public Form1()
        {
            InitializeComponent();
            InitializeComponents();
            InitializeEventHandlers();
            SetInitialStates();
        }

        private void InitializeComponents()
        {
            listBoxAppointments.DrawMode = DrawMode.OwnerDrawFixed;
            listBoxAppointments.DrawItem += ListBoxAppointments_DrawItem;

            txtAppointmentDate.Text = "yyyy/MM/dd";
            txtAppointmentTime.Text = "HH:mm";
         


            panelPatient.Visible = true;
            panelAppointment.Visible = false;
        }

        private void ListBoxAppointments_DrawItem(object sender, DrawItemEventArgs e)
        {
            if (e.Index < 0) return;

            e.DrawBackground();

            if (listBoxAppointments.Items[e.Index] is Appointment appointment)
            {
                Color textColor = Color.Black;

                if (appointment.Attended == true)
                    textColor = Color.Green;
                else if (appointment.Attended == false)
                    textColor = Color.Red;

                using (var brush = new SolidBrush(textColor))
                {
                    e.Graphics.DrawString(appointment.ToString(), e.Font, brush, e.Bounds);
                }
            }

            e.DrawFocusRectangle();
        }

        private void InitializeEventHandlers()
        {

            listBoxPatients.SelectedIndexChanged += ListBoxPatients_SelectedIndexChanged;
            btnAddPatient.Click += BtnAddPatient_Click;
            btnEditPatient.Click += BtnEditPatient_Click;
            btnSaveChanges.Click += BtnSaveChanges_Click;
            btnDelete.Click += BtnDelete_Click;
            btnCancel.Click += BtnCancel_Click;


            btnCreateAppointment.Click += BtnCreateAppointment_Click;
            btnSaveAppointment.Click += BtnSaveAppointment_Click;
            listBoxAppointments.DoubleClick += ListBoxAppointments_DoubleClick;


            txtAppointmentDate.Enter += TxtAppointmentDate_Enter;
            txtAppointmentDate.Leave += TxtAppointmentDate_Leave;
            txtAppointmentTime.Enter += TxtAppointmentTime_Enter;
            txtAppointmentTime.Leave += TxtAppointmentTime_Leave;


            btnShowPatientPanel.Click += BtnShowPatientPanel_Click;
            btnCreateAppointment.Click += BtnShowAppointmentPanel_Click;

            var x =DatabaseHelper.GetPatients();
            foreach (Patient pat in x) { 
                listBoxPatients.Items.Add(pat);
            }
        }

        private void BtnCreateAppointment_Click(object sender, EventArgs e)
        {
            if (_selectedPatientForEdit == null)
            {
                MessageBox.Show("لطفاً ابتدا یک بیمار را انتخاب کنید", "هشدار",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            SetAppointmentControls(true);
            txtAppointmentDate.Text = DateTime.Now.ToString("yyyy/MM/dd");
            txtAppointmentTime.Text = DateTime.Now.ToString("HH:mm");
            txtAppointmentDate.ForeColor = SystemColors.WindowText;
            txtAppointmentTime.ForeColor = SystemColors.WindowText;
            txtAppointmentDate.Focus();
        }

        private void BtnShowPatientPanel_Click(object sender, EventArgs e)
        {
            panelPatient.Visible = true;
            panelAppointment.Visible = false;
            btnShowPatientPanel.Enabled = false;
            btnCreateAppointment.Enabled = true;
        }

        private void BtnShowAppointmentPanel_Click(object sender, EventArgs e)
        {
            if (_selectedPatientForEdit == null)
            {
                MessageBox.Show("لطفاً ابتدا یک بیمار را انتخاب کنید", "هشدار",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            panelPatient.Visible = false;
            panelAppointment.Visible = true;
            btnShowPatientPanel.Enabled = true;
            btnCreateAppointment.Enabled = false;
            RefreshAppointmentsList();
        }

        private void SetInitialStates()
        {
            SetEditingMode(true);
            SetAppointmentControls(false);
            UpdatePatientButtons(false);
            btnCreateAppointment.Enabled = false;
            ClearPatientFields();
            listBoxPatients.ClearSelected();
            _selectedPatientForEdit = null;
        }

        private void ListBoxPatients_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (listBoxPatients.SelectedItem is Patient selectedPatient)
            {
                LoadPatientData(selectedPatient);
                _selectedPatientForEdit = selectedPatient;
                UpdatePatientButtons(true);
                btnCreateAppointment.Enabled = true;
                SetEditingMode(false);
            }
            else
            {
                ClearPatientFields();
                UpdatePatientButtons(false);
                btnCreateAppointment.Enabled = false;
                SetEditingMode(true);
            }
        }

        private void LoadPatientData(Patient patient)
        {
            txtPatientName.Text = patient.FullName;
            txtPhoneNumber.Text = patient.PhoneNumber;
            txtPatientCode.Text = patient.PatientCode;
        }

        private void ClearPatientFields()
        {
            txtPatientName.Clear();
            txtPhoneNumber.Clear();
            txtPatientCode.Clear();
        }

        private void UpdatePatientButtons(bool patientSelected)
        {
            btnEditPatient.Enabled = patientSelected;
            btnDelete.Enabled = patientSelected;
            btnCancel.Enabled = false;
            btnSaveChanges.Enabled = false;
            btnAddPatient.Enabled = !patientSelected;
        }

        private void BtnAddPatient_Click(object sender, EventArgs e)
        {
            if (!ValidatePatientInputs()) return;

            var newPatient = new Patient(
                txtPatientName.Text.Trim(),
                txtPhoneNumber.Text.Trim(),
                txtPatientCode.Text.Trim());

            listBoxPatients.Items.Add(newPatient);
            DatabaseHelper.AddPatient(newPatient);
            MessageBox.Show("بیمار جدید با موفقیت اضافه شد", "موفقیت",
                MessageBoxButtons.OK, MessageBoxIcon.Information);

            ClearPatientFields();
        }

        private void BtnEditPatient_Click(object sender, EventArgs e)
        {
            if (_selectedPatientForEdit == null) return;

            SetEditingMode(true);
            btnSaveChanges.Enabled = true;
            btnCancel.Enabled = true;
            btnEditPatient.Enabled = false;
            btnAddPatient.Enabled = false;
        }

        private void BtnSaveChanges_Click(object sender, EventArgs e)
        {
            if (_selectedPatientForEdit == null || !ValidatePatientInputs()) return;

            _selectedPatientForEdit.FullName = txtPatientName.Text.Trim();
            _selectedPatientForEdit.PhoneNumber = txtPhoneNumber.Text.Trim();
            _selectedPatientForEdit.PatientCode = txtPatientCode.Text.Trim();

            int selectedIndex = listBoxPatients.SelectedIndex;
            listBoxPatients.Items[selectedIndex] = _selectedPatientForEdit;

            MessageBox.Show("اطلاعات بیمار با موفقیت ویرایش شد", "موفقیت",
                MessageBoxButtons.OK, MessageBoxIcon.Information);

            ClearPatientFields();
            listBoxPatients.ClearSelected();
            _selectedPatientForEdit = null;
            SetEditingMode(true);
            UpdatePatientButtons(false);
            btnCreateAppointment.Enabled = false;
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (_selectedPatientForEdit == null) return;

            var result = MessageBox.Show(
                "آیا از حذف بیمار مطمئن هستید؟",
                "تأیید حذف",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question,
                MessageBoxDefaultButton.Button2);

            if (result == DialogResult.Yes)
            {
                _allAppointments.RemoveAll(a => a.Patient == _selectedPatientForEdit);
                listBoxPatients.Items.Remove(_selectedPatientForEdit);                
                DatabaseHelper.DeletePatient(_selectedPatientForEdit.PatientCode);

                ClearPatientFields();
                RefreshAppointmentsList();
                _selectedPatientForEdit = null;
                UpdatePatientButtons(false);
                btnCreateAppointment.Enabled = false;
                SetEditingMode(true);

                MessageBox.Show("بیمار با موفقیت حذف شد", "موفقیت",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void BtnCancel_Click(object sender, EventArgs e)
        {
            if (_selectedPatientForEdit != null)
            {
                LoadPatientData(_selectedPatientForEdit);
            }
            else
            {
                ClearPatientFields();
            }

            SetEditingMode(false);
            btnSaveChanges.Enabled = false;
            btnCancel.Enabled = false;
            btnEditPatient.Enabled = true;
            btnAddPatient.Enabled = true;
        }

        private bool ValidatePatientInputs()
        {
            if (string.IsNullOrWhiteSpace(txtPatientName.Text))
            {
                ShowError("لطفاً نام بیمار را وارد کنید");
                txtPatientName.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtPhoneNumber.Text))
            {
                ShowError("لطفاً شماره تماس را وارد کنید");
                txtPhoneNumber.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtPatientCode.Text))
            {
                ShowError("لطفاً کد بیمار را وارد کنید");
                txtPatientCode.Focus();
                return false;
            }

            return true;
        }

        private void SetEditingMode(bool enable)
        {
            txtPatientName.ReadOnly = !enable;
            txtPhoneNumber.ReadOnly = !enable;
            txtPatientCode.ReadOnly = !enable;

            Color backColor = enable ? SystemColors.Window : Color.LightGray;
            txtPatientName.BackColor = backColor;
            txtPhoneNumber.BackColor = backColor;
            txtPatientCode.BackColor = backColor;
        }

        private void BtnSaveAppointment_Click(object sender, EventArgs e)
        {
            if (_selectedPatientForEdit == null || !ValidateAppointmentInputs()) return;

            var result = MessageBox.Show(
                "آیا از ثبت نوبت مطمئن هستید؟",
                "تأیید نوبت",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question,
                MessageBoxDefaultButton.Button2);

            if (result == DialogResult.Yes)
            {
                try
                {
                    DateTime appointmentDate = DateTime.ParseExact(
                        txtAppointmentDate.Text, "yyyy/MM/dd", CultureInfo.InvariantCulture);

                    DateTime appointmentTime = DateTime.ParseExact(
                        txtAppointmentTime.Text, "HH:mm", CultureInfo.InvariantCulture);

                    DateTime appointmentDateTime = appointmentDate.Date + appointmentTime.TimeOfDay;

                    var newAppointment = new Appointment(appointmentDateTime, _selectedPatientForEdit);
                    _allAppointments.Add(newAppointment);
                    _selectedPatientForEdit.Appointments.Add(newAppointment);

                    RefreshAllAppointments();
                    SetAppointmentControls(false);
                    MessageBox.Show("نوبت با موفقیت ثبت شد", "موفقیت",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (FormatException)
                {
                    ShowError("فرمت تاریخ یا زمان نامعتبر است. لطفاً از فرمت صحیح استفاده کنید.");
                }
            }
        }

        private void ListBoxAppointments_DoubleClick(object sender, EventArgs e)
        {
            if (listBoxAppointments.SelectedItem is Appointment selectedAppointment)
            {
                _selectedAppointment = selectedAppointment;

                var result = MessageBox.Show(
                    "آیا بیمار در این نوبت حضور داشته است؟\n\nبله: حضور داشته\nخیر: غایب بوده\nانصراف: بدون تغییر",
                    "وضعیت حضور",
                    MessageBoxButtons.YesNoCancel,
                    MessageBoxIcon.Question,
                    MessageBoxDefaultButton.Button1);

                if (result == DialogResult.Yes)
                {
                    selectedAppointment.Attended = true;
                }
                else if (result == DialogResult.No)
                {
                    selectedAppointment.Attended = false;
                }

                RefreshAllAppointments();
            }
        }

        private void RefreshAppointmentsList()
        {
            listBoxAppointments.Items.Clear();
            if (_selectedPatientForEdit != null)
            {
                foreach (var appointment in _selectedPatientForEdit.Appointments)
                {
                    listBoxAppointments.Items.Add(appointment);
                }
            }
        }

        private void RefreshAllAppointments()
        {
            listBoxAppointments.Items.Clear();
            _allAppointments.Sort((a, b) => a.AppointmentDateTime.CompareTo(b.AppointmentDateTime));

            foreach (var appointment in _allAppointments)
            {
                listBoxAppointments.Items.Add(appointment);
            }
        }

        private bool ValidateAppointmentInputs()
        {
            if (string.IsNullOrWhiteSpace(txtAppointmentDate.Text) ||
                txtAppointmentDate.Text == "yyyy/MM/dd")
            {
                ShowError("لطفاً تاریخ نوبت را وارد کنید");
                txtAppointmentDate.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtAppointmentTime.Text) ||
                txtAppointmentTime.Text == "HH:mm")
            {
                ShowError("لطفاً زمان نوبت را وارد کنید");
                txtAppointmentTime.Focus();
                return false;
            }

            return true;
        }

        private void SetAppointmentControls(bool enabled)
        {
            txtAppointmentDate.Enabled = enabled;
            txtAppointmentTime.Enabled = enabled;
            btnSaveAppointment.Enabled = enabled;
        }

        private void TxtAppointmentDate_Enter(object sender, EventArgs e)
        {
            if (txtAppointmentDate.Text == "yyyy/MM/dd")
            {
                txtAppointmentDate.Text = "";
                txtAppointmentDate.ForeColor = SystemColors.WindowText;
            }
        }

        private void TxtAppointmentDate_Leave(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtAppointmentDate.Text))
            {
                txtAppointmentDate.Text = "yyyy/MM/dd";
                txtAppointmentDate.ForeColor = Color.Gray;
            }
        }

        private void TxtAppointmentTime_Enter(object sender, EventArgs e)
        {
            if (txtAppointmentTime.Text == "HH:mm")
            {
                txtAppointmentTime.Text = "";
                txtAppointmentTime.ForeColor = SystemColors.WindowText;
            }
        }

        private void TxtAppointmentTime_Leave(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtAppointmentTime.Text))
            {
                txtAppointmentTime.Text = "HH:mm";
                txtAppointmentTime.ForeColor = Color.Gray;
            }
        }

        private void ShowError(string message)
        {
            MessageBox.Show(message, "خطا", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}