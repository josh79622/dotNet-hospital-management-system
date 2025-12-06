using System;
using System.Diagnostics;

public class MyAppointmentsPage : Pages
{
	AppointmentDataHandler appointmentDataHandler = new AppointmentDataHandler();
	List<PatientAppointment> patientAppointments;

    // set up the table header
    string[] columns =
    {
        "Doctor", "Patient", "Description"
    };
    Table table;

    List<string[]> datas = new List<string[]>();
    public MyAppointmentsPage(Member loginMember) : base(loginMember)
	{
        Title = "My appointments";
        HintMessage = "Press any key to return to menu";
        table = new Table(columns);
        // Get all appointments of this patient and put them into the table data
        patientAppointments = appointmentDataHandler.GetAllAppointmentsByPatient(loginMember);

        foreach (PatientAppointment appointment in patientAppointments)
        {
            datas.Add(new string[]{ appointment.DoctorName, loginMember.name, appointment.Description });
        }
    }

	public override void Render ()
	{

        AddThreadForBackToMenu();
        Console.CursorVisible = false;
        renderHeaderBox();

        table.SetData(datas, "You have no appointment so far!");
        Console.WriteLine("Appointments for "+loginMember.name+" :");
        Console.WriteLine();
        table.MakeATable();
        table.renderTable();
    }
}
