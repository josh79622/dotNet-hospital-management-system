using System;
using System.Diagnostics;
using System.IO;
using System.Text.Json;

public class MemberDataHandler
{
	private readonly string filePath;
	//StreamWriter writer;
	List<Member> members = new List<Member> ();
	public MemberDataHandler()
	{
		filePath = "Members.txt";
		// Check if the file exists
		if (!File.Exists (filePath))
		{
			File.WriteAllText(filePath, "[]");
		}

		string content = File.ReadAllText(filePath);
        members = JsonSerializer.Deserialize<List<Member>>(content);
    }

	//public Member CheckIfValid (int id, string password)
	public Member GetMemberByID (string id)
	{
		try
		{
            int ID = int.Parse(id);
            return members.Find(member => member.id == ID);
        }
		catch (FormatException e)
        {
            return null;
        }
    }
    public Member GetMemberByID(int ID)
    {
        try
        {
            return members.Find(member => member.id == ID);
        }
        catch (FormatException e)
        {
            return null;
        }
    }

	public List<Member> GetAllMembers()
	{
		return members;
	}

    public bool isValid (string id, string password)
	{
		try
		{
			int ID = int.Parse(id);
			Member foundMember = members.Find(member => member.id == ID && member.password == password);
			if (foundMember != null)
			{
				return true;
			} else
			{
				return false;
			}
		} catch (FormatException e)
		{
			return false;
		}
    }

	public void ChangePassword (Member member, string newPassword)
	{
		//int index = members.FindIndex(member => member.id == member.id);
		Debug.WriteLine("memberID: " + member.id);
		
		members[member.id].password = newPassword;
		save();
    }

	public List<Member> GetDoctors ()
	{
		return members.Where(member => member.role == LoginRole.Doctor).ToList();
	}

	public Member GetDoctorById(string id)
	{
        try
        {
            int ID = int.Parse(id);
            return members.Find(member => member.id == ID && member.role == LoginRole.Doctor);
        }
        catch (FormatException e)
        {
            return null;
        }
    }

	public Member GetPatientByID (string id)
	{
		try
		{
            int ID = int.Parse(id);
            return members.Find(member => member.id == ID && member.role == LoginRole.Patient);
        } catch (FormatException e)
		{
			return null;
		}
	}

	public List<memberWithAppointment> GetAllPatientsWithAppointments ()
	{
		List<Member> allPatients = members.Where(member => member.role == LoginRole.Patient).ToList();
		
		AppointmentDataHandler appointmentDataHandler = new AppointmentDataHandler();
		List<Appointment> appointments = appointmentDataHandler.GetAllAppointments();

		return (
			from patient in allPatients
			join appointment in appointments
			on patient.id equals appointment.patientId into patientsJoinAppointments
			from appointment in patientsJoinAppointments.OrderBy(appointment => appointment.doctorId).Take(1).DefaultIfEmpty()
			select new memberWithAppointment()
			{
				id = patient.id,
				name = patient.name,
				email = patient.email,
				phone = patient.phone,
				address = patient.address,
				isActive = patient.isActive,
				doctorId = appointment?.doctorId ?? -1,
				description = appointment?.description ?? "",
				patientId = patient?.id ?? patient.id,
			}
		).ToList();
	}
	public Member AddMember (string name, string email, string phone, string address, string role, bool isActive)
	{
		int newID = members.Count;
		Member newMember = new Member
		{
			id = newID,
			name = name,
			email = email,
			phone = phone,
			address = address,
			role = role,
			isActive = isActive,
			password = "1234567890" // default paassword
		};
		members.Add(newMember);
        save();

        return newMember;
	}

	private void save ()
	{
		string json = JsonSerializer.Serialize(members/*, new JsonSerializerOptions { WriteIndented = true }*/);
        File.WriteAllText(filePath, json);
    }
}

public class memberWithAppointment {
	public int id { get; set; }
	public string name { get; set; }
	public string phone { get; set; }
	public string email { get; set; }
	public string address { get; set; }
	public string role { get; set; }
	public bool isActive { get; set; }
	public int patientId { get; set; }
	public int doctorId	{ get; set; }
	public string description { get; set; }

}