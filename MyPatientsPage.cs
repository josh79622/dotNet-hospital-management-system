using System;

public class MyPatientsPage : Pages
{
    // set up the table header
    string[] columns =
    {
        "Patient", "Doctor", "Email Address", "Phone", "Address"
    };
    Table table;

    List<string[]> datas = new List<string[]>();
    AppointmentDataHandler appointmentDataHandler = new AppointmentDataHandler();
    public MyPatientsPage(Member loginMember) : base (loginMember)
	{
        Title = "My Patient";
        table = new Table(columns);
        HintMessage = "Press any key to return to menu";

        // get all patients of this doctor, and put them into the table data
        List<Member> patients = appointmentDataHandler.GetAllPatientsByDoctor(loginMember);

        foreach (Member patient in patients)
        {
            datas.Add(new string[] { patient.name, loginMember.name, patient.email, patient.phone, patient.address });
        }
    }

    public override void Render()
    {
        AddThreadForBackToMenu();
        Console.CursorVisible = false;
        renderHeaderBox();

        table.SetData(datas, "You have no patient so far!");
        Console.WriteLine("Patients assigned to "+loginMember.name+" :");
        Console.WriteLine();
        table.MakeATable();
        table.renderTable();
    }
}
