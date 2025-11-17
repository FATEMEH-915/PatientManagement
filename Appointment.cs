using PatientManagmant;
using System;

public class Appointment
{
    public DateTime AppointmentDateTime { get; set; }
    public Patient Patient { get; set; }
    public bool? Attended { get; set; } 

    public Appointment(DateTime appointmentDateTime, Patient patient)
    {
        AppointmentDateTime = appointmentDateTime;
        Patient = patient;
        Attended = null; 
    }

    public override string ToString()
    {
        string status = Attended.HasValue
            ? (Attended.Value ? "✓" : "✗")
            : "";

        return $"{AppointmentDateTime:yyyy/MM/dd HH:mm} - {Patient.FullName} - {status}";
    }
}
