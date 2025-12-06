using System;

public class DoctorAppointmentsPage : Pages
{
    AppointmentDataHandler appointmentDataHandler = new AppointmentDataHandler();
    List<DoctorAppointment> doctorAppointments;

    /* Table header*/
    string[] columns =
    {
        "Doctor", "Patient", "Description"
    };
    Table table;

    List<string[]> datas = new List<string[]>();
    public DoctorAppointmentsPage(Member loginMember) : base(loginMember)
	{
        Title = "All appointments";
        HintMessage = "Press any key to return to menu";
        table = new Table(columns);
        
        /* Get all appointments of the doctor, and put it into datas which later will be used in table */
        doctorAppointments = appointmentDataHandler.GetAllAppointmentsByDoctor(loginMember);

        foreach (DoctorAppointment appointment in doctorAppointments)
        {

            datas.Add(new string[] { loginMember.name, appointment.PatientName, appointment.Description });
        }
    }

    public override void Render()
    {

        AddThreadForBackToMenu(); // So the user can go back to menu.
        Console.CursorVisible = false;
        renderHeaderBox();

        // set data to the table and render it.
        table.SetData(datas, "You have no appointment so far!");
        Console.WriteLine();
        table.MakeATable();
        table.renderTable();
    }
}
