using System;

public class ListAllDoctorsPage : Pages
{
	private List<Member> allDoctors;
	private MemberDataHandler memberDataHandler = new MemberDataHandler();

    // Set up the table header
    string[] columns =
    {
        "Name", "Email Address", "Phone", "Address"
    };
    Table table;

    List<string[]> datas = new List<string[]>();
    public ListAllDoctorsPage(Member loginMember) : base (loginMember)
	{
        Title = "All Doctors";
        HintMessage = "Press any key to return to menu";

        // Get all doctors
		allDoctors = memberDataHandler.GetDoctors();
        table = new Table(columns);

        // put all doctors into table data
        foreach (Member doctor in allDoctors)
        {
            datas.Add(new string[] { doctor.name, doctor.email, doctor.phone, doctor.address });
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
