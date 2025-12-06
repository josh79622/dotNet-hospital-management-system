using System;
using System.Numerics;
using System.Text.Json;

public class AppointmentDataHandler
{
    private readonly string filePath;
    List<Appointment> appointments = new List<Appointment>();

    MemberDataHandler memberDataHandler = new MemberDataHandler();
    public AppointmentDataHandler()
	{
        filePath = "Appointments.txt";
        // Check if the file exists. If not, create one with empty array.
        if (!File.Exists(filePath))
        {
            File.WriteAllText(filePath, "[]");
        }

        // Read the file, and turn the json into List
        string content = File.ReadAllText(filePath);
        appointments = JsonSerializer.Deserialize<List<Appointment>>(content);
    }

    public List<Appointment> GetAllAppointments ()
    {
        return appointments;
    }
    public Member GetAppointmentDoctorByPatientId (int id)
    {
        // find the patient's appointment
        Appointment appointment = appointments.Find(appointment => appointment.patientId == id);
        if (appointment != null)
        {
            // if found it, return the doctor
            return memberDataHandler.GetMemberByID(appointment.doctorId);
        } else
        {
            // if not, return null
            return null;
        }
    }

    public Appointment AddAppointment(Member patient, Member doctor, string description)
    {
        // create a new ID
        int newID = appointments.Count;
        Appointment newAppointment = new Appointment
        {
            id = newID,
            patientId = patient.id,
            doctorId = doctor.id,
            description = description

        };
        appointments.Add(newAppointment);
        save();

        return newAppointment;
    }

    /* Get the patient's all appointments */
    public List<PatientAppointment> GetAllAppointmentsByPatient(Member patient)
    {
        List<Member> members = memberDataHandler.GetAllMembers();
        return members.
        Join(appointments,
            member => member.id,
            appointment => appointment.doctorId,
            (member, appointment) => new PatientAppointment()
            {
                DoctorName = member.name,
                Description = appointment.description,
                PatientId = appointment.patientId
            })
        .Where(appointment => appointment.PatientId == patient.id)
        .ToList();
    }

    public List<PatientAppointment> GetAllAppointmentsByPatient(string id)
    {
        int patientID = int.Parse(id);
        List<Member> members = memberDataHandler.GetAllMembers();
        return members.
        Join(appointments,
            member => member.id,
            appointment => appointment.doctorId,
            (member, appointment) => new PatientAppointment()
            {
                DoctorName = member.name,
                Description = appointment.description,
                PatientId = appointment.patientId
            })
        .Where(appointment => appointment.PatientId == patientID)
        .ToList();
    }

    /* Get the doctor's all appointment */
    public List<DoctorAppointment> GetAllAppointmentsByDoctor(Member doctor)
    {
        List<Member> members = memberDataHandler.GetAllMembers();
        return members.
        Join(appointments,
            member => member.id,
            appointment => appointment.patientId,
            (member, appointment) => new DoctorAppointment()
            {
                PatientName = member.name,
                Description = appointment.description,
                DoctorId = appointment.doctorId
            })
        .Where(appointment => appointment.DoctorId == doctor.id)
        .ToList();
    }

    /* Get the patient's all doctors */
    public List<Member> GetAllDoctorsByPatient(Member patient)
    {
        /* First, find out all the appointments belonging to the patient */
        List<Appointment> appointmentsByPatient =
        appointments
                .Where(appointment => appointment.patientId == patient.id)
                .ToList();
        List<Member> members = memberDataHandler.GetAllMembers();

        /* Then return its join with members to get the dorctors' info */
        return members
        .Join(appointmentsByPatient,
            member => member.id,
            appointment => appointment.doctorId,
            (member, appointment) => new Member()
            {
                id = member.id,
                name = member.name,
                email = member.email,
                phone = member.phone,
                address = member.address,
                role = member.role,
                isActive = member.isActive
            })
        .Distinct()
        .ToList();
    }

    public List<Member> GetAllPatientsByDoctor(Member doctor) 
    {
        /* First, find out all the appointments belonging to the doctor */
        List<Appointment> appointmentsByDoctor = 
            appointments
                .Where(appointment => appointment.doctorId == doctor.id)
                .ToList();
        List<Member> members = memberDataHandler.GetAllMembers();

        /* Then return its join with members to get the patients' info */
        return members
        .Join(appointmentsByDoctor,
            member => member.id,
            appointment => appointment.patientId,
            (member, appointment) => new Member()
            {
                id = member.id,
                name = member.name,
                email = member.email,
                phone = member.phone,
                address = member.address,
                role = member.role,
                isActive = member.isActive
            })
        .Distinct()
        .ToList();
    }

    /* Save new version of appointments into the file */
    private void save()
    {
        string json = JsonSerializer.Serialize(appointments/*, new JsonSerializerOptions { WriteIndented = true }*/);
        //Console.WriteLine(json);
        File.WriteAllText(filePath, json);
    }
}

public class PatientAppointment
{
    public string DoctorName { get; set; }
    public string Description { get; set; }
    public int PatientId { get; set; }
}

public class DoctorAppointment
{
    public string PatientName { get; set; }
    public string Description { get; set; }
    public int DoctorId { get; set; }
}