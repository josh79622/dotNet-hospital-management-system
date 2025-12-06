using System;

public class MyDoctorDetailsPage : Pages
{
	// set up the table header
	string[] columns =
	{
		"Name", "Email Address", "Phone", "Address"
	};
	Table table;

	List<string[]> datas = new List<string[]>();
	AppointmentDataHandler appointmentDataHandler = new AppointmentDataHandler();

	public MyDoctorDetailsPage(Member loginMember) : base(loginMember)
	{
		Title = "My Doctor";
		table = new Table(columns);
        HintMessage = "Press any key to return to menu";

		// Get all appointments of this doctor and put them into the table data
		List<Member> doctors = appointmentDataHandler.GetAllDoctorsByPatient(loginMember);

		foreach (Member doctor in doctors)
		{
            datas.Add(new string[] { doctor.name, doctor.email, doctor.phone, doctor.address });
        }
    }

    public override void Render()
	{
        AddThreadForBackToMenu();
        Console.CursorVisible = false;
        renderHeaderBox();

		table.SetData(datas, "You have not registerred with any doctor yet.");
        Console.WriteLine("Your Doctor:");
        Console.WriteLine();
        table.MakeATable();
        table.renderTable();
	}
}
