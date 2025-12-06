using System;

public class ListAllPatientsPage : Pages
{
    private List<memberWithAppointment> allPatients;
    private MemberDataHandler memberDataHandler = new MemberDataHandler();

    string[] columns =
    {
        "Patient", "Doctor", "Email Address", "Phone", "Address"
    };
    Table table;

    List<string[]> datas = new List<string[]>();
    public ListAllPatientsPage(Member loginMember) : base(loginMember)
    {
        Title = "All Doctors";
        HintMessage = "Press any key to return to menu";
        List<Member> members = memberDataHandler.GetAllMembers();
        
        // Get all patients
        allPatients = memberDataHandler.GetAllPatientsWithAppointments();
        table = new Table(columns);

        // put patients into table data
        foreach (memberWithAppointment patient in allPatients)
        {
            datas.Add(new string[] { patient.name, patient.doctorId != -1 ?members[patient.doctorId].name : "", patient.email, patient.phone, patient.address });
        }
    }

    public override void Render()
    {
        AddThreadForBackToMenu();
        Console.CursorVisible = false;
        renderHeaderBox();

        table.SetData(datas, "There is no doctors so far!");
        Console.WriteLine();
        table.MakeATable();
        table.renderTable();
    }
}
